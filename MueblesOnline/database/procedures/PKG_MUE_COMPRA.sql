CREATE OR REPLACE PACKAGE PKG_MUE_COMPRA AS
  PROCEDURE PR_COMPRA_CONFIRMAR (
    P_USU_USUARIO       IN NUMBER,
    P_MPA_METODO_PAGO   IN NUMBER,
    P_MOV_DESCRIPCION   IN VARCHAR2,
    P_ITEMS_SERIALIZADO IN CLOB,
    O_MOV_ORDEN         OUT NUMBER,
    O_COD_RET           OUT NUMBER,
    O_MSG               OUT VARCHAR2
  );
END PKG_MUE_COMPRA;
/

CREATE OR REPLACE PACKAGE BODY PKG_MUE_COMPRA AS
  C_OK  CONSTANT NUMBER := 0;
  C_ERR CONSTANT NUMBER := 1;

  PROCEDURE PR_COMPRA_CONFIRMAR (
    P_USU_USUARIO       IN NUMBER,
    P_MPA_METODO_PAGO   IN NUMBER,
    P_MOV_DESCRIPCION   IN VARCHAR2,
    P_ITEMS_SERIALIZADO IN CLOB,
    O_MOV_ORDEN         OUT NUMBER,
    O_COD_RET           OUT NUMBER,
    O_MSG               OUT VARCHAR2
  ) IS
    V_ORDER_NUMBER VARCHAR2(30);
    V_ORDER_DESC   VARCHAR2(300);
    V_FAC_NO       VARCHAR2(30);
    V_TOTAL        NUMBER(14,2) := 0;
    V_LINE         VARCHAR2(4000);
    V_IDX          NUMBER := 1;
    V_PRODUCTO     NUMBER;
    V_CANTIDAD     NUMBER;
    V_PRECIO       NUMBER(12,2);
    V_STOCK        NUMBER;
    V_FAC_FACTURA  NUMBER;
    V_TMP          VARCHAR2(200);
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG := NULL;
    O_MOV_ORDEN := NULL;

    IF P_USU_USUARIO IS NULL OR P_MPA_METODO_PAGO IS NULL THEN
      O_MSG := 'Usuario y método de pago son obligatorios.';
      RETURN;
    END IF;

    IF P_ITEMS_SERIALIZADO IS NULL OR DBMS_LOB.GETLENGTH(P_ITEMS_SERIALIZADO) = 0 THEN
      O_MSG := 'No hay productos para comprar.';
      RETURN;
    END IF;

    V_ORDER_NUMBER := 'ORD-' || TO_CHAR(SYSTIMESTAMP, 'YYYYMMDDHH24MISSFF3');
    V_ORDER_DESC := NVL(TRIM(P_MOV_DESCRIPCION), 'Compra desde portal web');

    INSERT INTO MUE_ORDEN_VENTA (
      MOV_Numero, MOV_Fecha, MOV_Total, MOV_Descripcion, EOV_Estado, USU_Usuario, ENV_Envio, MOV_Created_At
    ) VALUES (
      V_ORDER_NUMBER, SYSDATE, 0, V_ORDER_DESC, 1, P_USU_USUARIO, NULL, SYSTIMESTAMP
    )
    RETURNING MOV_Orden_Venta INTO O_MOV_ORDEN;

    LOOP
      V_LINE := REGEXP_SUBSTR(P_ITEMS_SERIALIZADO, '[^|]+', 1, V_IDX);
      EXIT WHEN V_LINE IS NULL;

      V_PRODUCTO := TO_NUMBER(REGEXP_SUBSTR(V_LINE, '^[^:]+'));
      V_CANTIDAD := TO_NUMBER(REGEXP_SUBSTR(V_LINE, '[^:]+', 1, 2));
      V_PRECIO := TO_NUMBER(
        REGEXP_SUBSTR(V_LINE, '[^:]+', 1, 3),
        '999999999999D99',
        'NLS_NUMERIC_CHARACTERS=.,'
      );

      IF V_CANTIDAD IS NULL OR V_CANTIDAD <= 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Cantidad inválida para producto ' || V_PRODUCTO);
      END IF;

      SELECT PRO_Cant_Existente
        INTO V_STOCK
        FROM MUE_PRODUCTO
       WHERE PRO_Producto = V_PRODUCTO
       FOR UPDATE;

      IF V_STOCK < V_CANTIDAD THEN
        RAISE_APPLICATION_ERROR(-20002, 'Stock insuficiente para producto ' || V_PRODUCTO || '. Disponible: ' || V_STOCK);
      END IF;

      INSERT INTO MUE_ORDEN_DETALLE (
        MOV_Orden_Venta, PRO_Producto, MOD_Cantidad, MOD_Precio_Unitario, MOD_Total_Linea, MOD_Created_At
      ) VALUES (
        O_MOV_ORDEN, V_PRODUCTO, V_CANTIDAD, V_PRECIO, V_CANTIDAD * V_PRECIO, SYSTIMESTAMP
      );

      UPDATE MUE_PRODUCTO
         SET PRO_Cant_Existente = PRO_Cant_Existente - V_CANTIDAD
       WHERE PRO_Producto = V_PRODUCTO;

      V_TOTAL := V_TOTAL + (V_CANTIDAD * V_PRECIO);
      V_IDX := V_IDX + 1;
    END LOOP;

    UPDATE MUE_ORDEN_VENTA
       SET MOV_Total = V_TOTAL
     WHERE MOV_Orden_Venta = O_MOV_ORDEN;

    V_TMP := SUBSTR(V_ORDER_NUMBER, 5);
    V_FAC_NO := 'FAC-' || V_TMP;

    INSERT INTO MUE_FACTURA (
      FAC_No_Factura, FAC_Fecha, MOV_Orden_Venta, EMP_Empleado, FAC_Subtotal, FAC_Descuento,
      FAC_Total, MPA_Metodo_Pago, FAC_Created_At, EST_Establecimiento
    ) VALUES (
      V_FAC_NO, SYSDATE, O_MOV_ORDEN, NULL, V_TOTAL, 0, V_TOTAL, P_MPA_METODO_PAGO, SYSTIMESTAMP, NULL
    )
    RETURNING FAC_Factura INTO V_FAC_FACTURA;

    O_COD_RET := C_OK;
    O_MSG := 'Compra registrada correctamente.';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG := 'Error en compra transaccional: ' || SQLERRM;
  END PR_COMPRA_CONFIRMAR;
END PKG_MUE_COMPRA;
/
