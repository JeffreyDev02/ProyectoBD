CREATE OR REPLACE PACKAGE PKG_MUE_REPORTE AS
  PROCEDURE PR_VENTAS_DIARIAS_TIPO (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    P_CIUDAD       IN VARCHAR2 DEFAULT NULL,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );

  PROCEDURE PR_PRODUCTO_MAS_VENDIDO (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    P_CIUDAD       IN VARCHAR2 DEFAULT NULL,
    P_TIPO_MUEBLE  IN VARCHAR2 DEFAULT NULL,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );

  PROCEDURE PR_COMPRAS_POR_CLIENTE (
    P_USU_USUARIO IN NUMBER,
    O_CURSOR      OUT SYS_REFCURSOR,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  );

  PROCEDURE PR_CIERRE_CAJAS (
    O_CURSOR  OUT SYS_REFCURSOR,
    O_COD_RET OUT NUMBER,
    O_MSG     OUT VARCHAR2
  );

  PROCEDURE PR_MARKETING_BASE (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );

  PROCEDURE PR_MARKETING_LTV (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );

  PROCEDURE PR_MARKETING_ACTIVIDAD (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );

  PROCEDURE PR_MARKETING_RETENCION (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );

  PROCEDURE PR_MARKETING_COHORTE (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );

  PROCEDURE PR_MARKETING_REMARKETING (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  );
END PKG_MUE_REPORTE;
/

CREATE OR REPLACE PACKAGE BODY PKG_MUE_REPORTE AS
  C_OK    CONSTANT NUMBER := 0;
  C_ERR   CONSTANT NUMBER := 1;

  PROCEDURE PR_VENTAS_DIARIAS_TIPO (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    P_CIUDAD       IN VARCHAR2 DEFAULT NULL,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT NVL(C.CAT_Tipo, 'SIN TIPO') AS TIPO_MUEBLE,
             P.PRO_Nombre AS NOMBRE_PRODUCTO,
             SUM(OD.MOD_Cantidad) AS CANTIDAD_VENDIDA,
             ROUND(AVG(OD.MOD_Precio_Unitario), 2) AS COSTO_UNITARIO,
             SUM(OD.MOD_Total_Linea) AS COSTO_TOTAL
        FROM MUE_ORDEN_VENTA OV
        JOIN MUE_ORDEN_DETALLE OD ON OD.MOV_Orden_Venta = OV.MOV_Orden_Venta
        JOIN MUE_PRODUCTO P ON P.PRO_Producto = OD.PRO_Producto
        LEFT JOIN MUE_CATEGORIA C ON C.CAT_Categoria = P.CAT_Categoria
        LEFT JOIN MUE_USUARIO U ON U.USU_Usuario = OV.USU_Usuario
       WHERE OV.MOV_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
         AND (P_CIUDAD IS NULL OR UPPER(U.USU_Ciudad) = UPPER(TRIM(P_CIUDAD)))
       GROUP BY NVL(C.CAT_Tipo, 'SIN TIPO'), P.PRO_Nombre
       ORDER BY TIPO_MUEBLE, NOMBRE_PRODUCTO;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en ventas diarias: ' || SQLERRM;
  END PR_VENTAS_DIARIAS_TIPO;

  PROCEDURE PR_PRODUCTO_MAS_VENDIDO (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    P_CIUDAD       IN VARCHAR2 DEFAULT NULL,
    P_TIPO_MUEBLE  IN VARCHAR2 DEFAULT NULL,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT *
        FROM (
          SELECT NVL(U.USU_Ciudad, 'SIN CIUDAD') AS CIUDAD,
                 NVL(C.CAT_Tipo, 'SIN TIPO') AS TIPO_MUEBLE,
                 P.PRO_Nombre AS NOMBRE_PRODUCTO,
                 SUM(OD.MOD_Cantidad) AS CANTIDAD_VENDIDA
            FROM MUE_ORDEN_VENTA OV
            JOIN MUE_ORDEN_DETALLE OD ON OD.MOV_Orden_Venta = OV.MOV_Orden_Venta
            JOIN MUE_PRODUCTO P ON P.PRO_Producto = OD.PRO_Producto
            LEFT JOIN MUE_CATEGORIA C ON C.CAT_Categoria = P.CAT_Categoria
            LEFT JOIN MUE_USUARIO U ON U.USU_Usuario = OV.USU_Usuario
           WHERE OV.MOV_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
             AND (P_CIUDAD IS NULL OR UPPER(U.USU_Ciudad) = UPPER(TRIM(P_CIUDAD)))
            AND (P_TIPO_MUEBLE IS NULL OR UPPER(NVL(C.CAT_Tipo, 'SIN TIPO')) = UPPER(TRIM(P_TIPO_MUEBLE)))
           GROUP BY NVL(U.USU_Ciudad, 'SIN CIUDAD'), NVL(C.CAT_Tipo, 'SIN TIPO'), P.PRO_Nombre
           ORDER BY CANTIDAD_VENDIDA DESC
        )
       WHERE ROWNUM <= 1;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en producto más vendido: ' || SQLERRM;
  END PR_PRODUCTO_MAS_VENDIDO;

  PROCEDURE PR_COMPRAS_POR_CLIENTE (
    P_USU_USUARIO IN NUMBER,
    O_CURSOR      OUT SYS_REFCURSOR,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT OV.MOV_Orden_Venta,
             TRIM(
               U.USU_Primer_Nombre || ' ' ||
               NVL(U.USU_Segundo_Nombre || ' ', '') ||
               U.USU_Primer_Apellido || ' ' ||
               NVL(U.USU_Segundo_Apellido, '')
             ) AS NOMBRE_CLIENTE,
             CASE
               WHEN U.USU_Nit IS NOT NULL THEN 'NIT: ' || TO_CHAR(U.USU_Nit)
               ELSE 'DPI: ' || TO_CHAR(U.USU_Numero_Documento)
             END AS DOCUMENTO_CLIENTE,
             OV.MOV_Fecha AS FECHA_COMPRA,
             OV.MOV_Total AS VALOR_COMPRA,
             NVL(MP.MPA_Metodo, 'NO DEFINIDO') AS FORMA_PAGO,
             LISTAGG(P.PRO_Nombre, ', ') WITHIN GROUP (ORDER BY P.PRO_Nombre) AS MUEBLES
        FROM MUE_ORDEN_VENTA OV
        JOIN MUE_USUARIO U ON U.USU_Usuario = OV.USU_Usuario
        LEFT JOIN MUE_FACTURA F ON F.MOV_Orden_Venta = OV.MOV_Orden_Venta
        LEFT JOIN MUE_METODO_PAGO MP ON MP.MPA_Metodo_Pago = F.MPA_Metodo_Pago
        LEFT JOIN MUE_ORDEN_DETALLE OD ON OD.MOV_Orden_Venta = OV.MOV_Orden_Venta
        LEFT JOIN MUE_PRODUCTO P ON P.PRO_Producto = OD.PRO_Producto
       WHERE OV.USU_Usuario = P_USU_USUARIO
       GROUP BY OV.MOV_Orden_Venta,
                U.USU_Primer_Nombre,
                U.USU_Segundo_Nombre,
                U.USU_Primer_Apellido,
                U.USU_Segundo_Apellido,
                U.USU_Nit,
                U.USU_Numero_Documento,
                OV.MOV_Fecha,
                OV.MOV_Total,
                NVL(MP.MPA_Metodo, 'NO DEFINIDO')
       ORDER BY OV.MOV_Fecha DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en compras por cliente: ' || SQLERRM;
  END PR_COMPRAS_POR_CLIENTE;

  PROCEDURE PR_CIERRE_CAJAS (
    O_CURSOR  OUT SYS_REFCURSOR,
    O_COD_RET OUT NUMBER,
    O_MSG     OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT CCA_Cierre_Caja,
             SED_Sede,
             CCA_Fecha_Inicio,
             CCA_Fecha_Fin,
             CCA_Monto_Inicial,
             CCA_Monto_Final
        FROM MUE_CIERRE_CAJA
       ORDER BY CCA_Cierre_Caja DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en cierre de cajas: ' || SQLERRM;
  END PR_CIERRE_CAJAS;

  PROCEDURE PR_MARKETING_BASE (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT E.EVT_Fecha AS FECHA_EVENTO,
             E.USU_Usuario,
             T.TEV_Tipo AS TIPO_EVENTO,
             E.EVT_Detalle AS DETALLE
        FROM MUE_EVENTO_APLICACION E
        LEFT JOIN MUE_TIPO_EVENTO T ON T.TEV_Tipo_Evento = E.TEV_Tipo
       WHERE E.EVT_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
       ORDER BY E.EVT_Fecha DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en marketing base: ' || SQLERRM;
  END PR_MARKETING_BASE;

  PROCEDURE PR_MARKETING_LTV (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT U.USU_Usuario,
             TRIM(
               U.USU_Primer_Nombre || ' ' ||
               NVL(U.USU_Segundo_Nombre || ' ', '') ||
               U.USU_Primer_Apellido || ' ' ||
               NVL(U.USU_Segundo_Apellido, '')
             ) AS NOMBRE_CLIENTE,
             COUNT(OV.MOV_Orden_Venta) AS CANTIDAD_COMPRAS,
             SUM(OV.MOV_Total) AS INGRESO_TOTAL,
             ROUND(AVG(OV.MOV_Total), 2) AS TICKET_PROMEDIO,
             MIN(OV.MOV_Fecha) AS PRIMERA_COMPRA,
             MAX(OV.MOV_Fecha) AS ULTIMA_COMPRA,
             SUM(OV.MOV_Total) AS LTV_ESTIMADO
        FROM MUE_ORDEN_VENTA OV
        JOIN MUE_USUARIO U ON U.USU_Usuario = OV.USU_Usuario
       WHERE OV.MOV_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
       GROUP BY U.USU_Usuario,
                U.USU_Primer_Nombre,
                U.USU_Segundo_Nombre,
                U.USU_Primer_Apellido,
                U.USU_Segundo_Apellido
       ORDER BY LTV_ESTIMADO DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en marketing LTV: ' || SQLERRM;
  END PR_MARKETING_LTV;

  PROCEDURE PR_MARKETING_ACTIVIDAD (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT NVL(T.TEV_Tipo, 'SIN TIPO') AS FUENTE_ACTIVIDAD,
             COUNT(E.EVT_Evento) AS EVENTOS,
             COUNT(DISTINCT E.USU_Usuario) AS USUARIOS_ACTIVOS,
             COUNT(DISTINCT TO_CHAR(E.EVT_Fecha, 'YYYYMMDD') || '-' || E.USU_Usuario) AS SESIONES_ACTIVAS,
             ROUND(
               (COUNT(E.EVT_Evento) / NULLIF(SUM(COUNT(E.EVT_Evento)) OVER (), 0)) * 100,
               2
             ) AS TASA_PARTICIPACION,
             ROUND(COUNT(E.EVT_Evento) / NULLIF(COUNT(DISTINCT E.USU_Usuario), 0), 2) AS PROM_EVENTOS_POR_USUARIO,
             MAX(E.EVT_Fecha) AS ULTIMO_EVENTO
        FROM MUE_EVENTO_APLICACION E
        LEFT JOIN MUE_TIPO_EVENTO T ON T.TEV_Tipo_Evento = E.TEV_Tipo
       WHERE E.EVT_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
       GROUP BY NVL(T.TEV_Tipo, 'SIN TIPO')
       ORDER BY EVENTOS DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en marketing actividad: ' || SQLERRM;
  END PR_MARKETING_ACTIVIDAD;

  PROCEDURE PR_MARKETING_RETENCION (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      WITH BASE_USUARIO AS (
        SELECT E.USU_Usuario,
               MIN(TRUNC(E.EVT_Fecha)) AS INSTALL_DAY,
               MIN(E.TEV_Tipo) KEEP (DENSE_RANK FIRST ORDER BY E.EVT_Fecha, E.EVT_Evento) AS PRIMER_TIPO
          FROM MUE_EVENTO_APLICACION E
         WHERE E.EVT_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
         GROUP BY E.USU_Usuario
      )
      SELECT NVL(T.TEV_Tipo, 'SIN FUENTE') AS MEDIA_SOURCE,
             COUNT(B.USU_Usuario) AS INSTALL_USUARIOS,
             COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 1 THEN B.USU_Usuario END) AS DAY1_USUARIOS,
             ROUND(
               (COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 1 THEN B.USU_Usuario END) / NULLIF(COUNT(B.USU_Usuario), 0)) * 100,
               2
             ) AS DAY1_PCT,
             COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 2 THEN B.USU_Usuario END) AS DAY2_USUARIOS,
             ROUND(
               (COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 2 THEN B.USU_Usuario END) / NULLIF(COUNT(B.USU_Usuario), 0)) * 100,
               2
             ) AS DAY2_PCT,
             COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 3 THEN B.USU_Usuario END) AS DAY3_USUARIOS,
             ROUND(
               (COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 3 THEN B.USU_Usuario END) / NULLIF(COUNT(B.USU_Usuario), 0)) * 100,
               2
             ) AS DAY3_PCT,
             COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 10 THEN B.USU_Usuario END) AS DAY10_USUARIOS,
             ROUND(
               (COUNT(DISTINCT CASE WHEN TRUNC(E2.EVT_Fecha) = B.INSTALL_DAY + 10 THEN B.USU_Usuario END) / NULLIF(COUNT(B.USU_Usuario), 0)) * 100,
               2
             ) AS DAY10_PCT
        FROM BASE_USUARIO B
        LEFT JOIN MUE_TIPO_EVENTO T ON T.TEV_Tipo_Evento = B.PRIMER_TIPO
        LEFT JOIN MUE_EVENTO_APLICACION E2 ON E2.USU_Usuario = B.USU_Usuario
       GROUP BY NVL(T.TEV_Tipo, 'SIN FUENTE')
       ORDER BY INSTALL_USUARIOS DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en marketing retención: ' || SQLERRM;
  END PR_MARKETING_RETENCION;

  PROCEDURE PR_MARKETING_COHORTE (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      WITH BASE_USUARIO AS (
        SELECT E.USU_Usuario,
               MIN(TRUNC(E.EVT_Fecha)) AS INSTALL_DAY,
               MIN(E.TEV_Tipo) KEEP (DENSE_RANK FIRST ORDER BY E.EVT_Fecha, E.EVT_Evento) AS PRIMER_TIPO
          FROM MUE_EVENTO_APLICACION E
         WHERE E.EVT_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
         GROUP BY E.USU_Usuario
      )
      SELECT NVL(T.TEV_Tipo, 'SIN FUENTE') AS MEDIA_SOURCE,
             COUNT(B.USU_Usuario) AS COHORTE_USUARIOS,
             SUM(NVL(CASE WHEN TRUNC(OV.MOV_Fecha) <= B.INSTALL_DAY THEN OV.MOV_Total END, 0)) AS REV_D0,
             SUM(NVL(CASE WHEN TRUNC(OV.MOV_Fecha) <= B.INSTALL_DAY + 1 THEN OV.MOV_Total END, 0)) AS REV_D1,
             SUM(NVL(CASE WHEN TRUNC(OV.MOV_Fecha) <= B.INSTALL_DAY + 3 THEN OV.MOV_Total END, 0)) AS REV_D3,
             SUM(NVL(CASE WHEN TRUNC(OV.MOV_Fecha) <= B.INSTALL_DAY + 7 THEN OV.MOV_Total END, 0)) AS REV_D7,
             SUM(NVL(CASE WHEN TRUNC(OV.MOV_Fecha) <= B.INSTALL_DAY + 15 THEN OV.MOV_Total END, 0)) AS REV_D15,
             SUM(NVL(CASE WHEN TRUNC(OV.MOV_Fecha) <= B.INSTALL_DAY + 30 THEN OV.MOV_Total END, 0)) AS REV_D30
        FROM BASE_USUARIO B
        LEFT JOIN MUE_TIPO_EVENTO T ON T.TEV_Tipo_Evento = B.PRIMER_TIPO
        LEFT JOIN MUE_ORDEN_VENTA OV ON OV.USU_Usuario = B.USU_Usuario
                                   AND TRUNC(OV.MOV_Fecha) BETWEEN B.INSTALL_DAY AND B.INSTALL_DAY + 30
       GROUP BY NVL(T.TEV_Tipo, 'SIN FUENTE')
       ORDER BY REV_D30 DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en marketing cohorte: ' || SQLERRM;
  END PR_MARKETING_COHORTE;

  PROCEDURE PR_MARKETING_REMARKETING (
    P_FECHA_INICIO IN DATE,
    P_FECHA_FIN    IN DATE,
    O_CURSOR       OUT SYS_REFCURSOR,
    O_COD_RET      OUT NUMBER,
    O_MSG          OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      WITH EV AS (
        SELECT E.EVT_Evento,
               E.USU_Usuario,
               E.EVT_Fecha,
               NVL(T.TEV_Tipo, 'SIN FUENTE') AS MEDIA_SOURCE
          FROM MUE_EVENTO_APLICACION E
          LEFT JOIN MUE_TIPO_EVENTO T ON T.TEV_Tipo_Evento = E.TEV_Tipo
         WHERE E.EVT_Fecha BETWEEN P_FECHA_INICIO AND P_FECHA_FIN
      ),
      USU_FUENTE AS (
        SELECT DISTINCT EV.USU_Usuario,
               EV.MEDIA_SOURCE
          FROM EV
      ),
      ORD_FUENTE AS (
        SELECT U.MEDIA_SOURCE,
               OV.MOV_Orden_Venta,
               MAX(OV.MOV_Total) AS MOV_Total,
               OV.USU_Usuario
          FROM USU_FUENTE U
          JOIN MUE_ORDEN_VENTA OV ON OV.USU_Usuario = U.USU_Usuario
         WHERE TRUNC(OV.MOV_Fecha) BETWEEN TRUNC(P_FECHA_INICIO) AND TRUNC(P_FECHA_FIN)
         GROUP BY U.MEDIA_SOURCE, OV.MOV_Orden_Venta, OV.USU_Usuario
      ),
      ORD_AGG AS (
        SELECT MEDIA_SOURCE,
               COUNT(DISTINCT MOV_Orden_Venta) AS CONV_TOTAL,
               SUM(MOV_Total) AS INGRESO,
               COUNT(DISTINCT USU_Usuario) AS USUARIOS_CON_COMPRA
          FROM ORD_FUENTE
         GROUP BY MEDIA_SOURCE
      )
      SELECT X.MEDIA_SOURCE,
             X.IMPRESIONES,
             X.CLICKS,
             X.EVENTOS_TOTAL,
             NVL(O.CONV_TOTAL, 0) AS CONVERSIONES_TOTAL,
             CASE
               WHEN UPPER(X.MEDIA_SOURCE) LIKE '%CLICK%'
                 OR UPPER(X.MEDIA_SOURCE) LIKE '%CLIC%'
                 OR UPPER(X.MEDIA_SOURCE) LIKE '%CTA%'
               THEN NVL(O.CONV_TOTAL, 0)
               ELSE 0
             END AS CONVERSIONES_CLICK,
             CASE
               WHEN UPPER(X.MEDIA_SOURCE) LIKE '%CLICK%'
                 OR UPPER(X.MEDIA_SOURCE) LIKE '%CLIC%'
                 OR UPPER(X.MEDIA_SOURCE) LIKE '%CTA%'
               THEN 0
               ELSE NVL(O.CONV_TOTAL, 0)
             END AS CONVERSIONES_VIEW,
             ROUND(
               (NVL(O.CONV_TOTAL, 0) / NULLIF(
                 CASE
                   WHEN NVL(X.CLICKS, 0) + NVL(X.IMPRESIONES, 0) > 0
                   THEN NVL(X.CLICKS, 0) + NVL(X.IMPRESIONES, 0)
                   ELSE NVL(X.EVENTOS_TOTAL, 0)
                 END,
                 0
               )) * 100,
               2
             ) AS TASA_CONVERSION_PCT,
             CAST(NULL AS NUMBER) AS COSTO,
             NVL(O.INGRESO, 0) AS INGRESO,
             CAST(NULL AS NUMBER) AS ROI,
             ROUND(
               NVL(O.INGRESO, 0) / NULLIF(O.USUARIOS_CON_COMPRA, 0),
               2
             ) AS ARPU,
             CAST(NULL AS NUMBER) AS ECPI
        FROM (
          SELECT EV.MEDIA_SOURCE,
                 COUNT(*) AS EVENTOS_TOTAL,
                 SUM(
                   CASE
                     WHEN UPPER(EV.MEDIA_SOURCE) LIKE '%IMPRES%'
                       OR UPPER(EV.MEDIA_SOURCE) LIKE '%VISTA%'
                       OR UPPER(EV.MEDIA_SOURCE) LIKE '%VIEW%'
                       OR UPPER(EV.MEDIA_SOURCE) LIKE '%DISPLAY%'
                       OR UPPER(EV.MEDIA_SOURCE) LIKE '%BANNER%'
                     THEN 1
                     ELSE 0
                   END
                 ) AS IMPRESIONES,
                 SUM(
                   CASE
                     WHEN UPPER(EV.MEDIA_SOURCE) LIKE '%CLICK%'
                       OR UPPER(EV.MEDIA_SOURCE) LIKE '%CLIC%'
                       OR UPPER(EV.MEDIA_SOURCE) LIKE '%CTA%'
                     THEN 1
                     ELSE 0
                   END
                 ) AS CLICKS
            FROM EV
           GROUP BY EV.MEDIA_SOURCE
        ) X
        LEFT JOIN ORD_AGG O ON O.MEDIA_SOURCE = X.MEDIA_SOURCE
       ORDER BY NVL(O.INGRESO, 0) DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en marketing remarketing: ' || SQLERRM;
  END PR_MARKETING_REMARKETING;
END PKG_MUE_REPORTE;
/
