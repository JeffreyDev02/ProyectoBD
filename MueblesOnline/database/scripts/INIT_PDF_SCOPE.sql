-- Ajustes mínimos para el alcance del PDF (web + app + compras)
-- Ejecutar como MUEBLERIA
DEFINE TIPO_ADMIN = 'A'
DEFINE TIPO_CLIENTE = 'C'

DECLARE
  v_count NUMBER;
BEGIN
  SELECT COUNT(1)
    INTO v_count
    FROM user_tables
   WHERE table_name = 'MUE_TIPO_USUARIO';

  IF v_count = 0 THEN
    EXECUTE IMMEDIATE '
      CREATE TABLE MUE_TIPO_USUARIO (
        TUS_TIPO_USUARIO CHAR(1) PRIMARY KEY,
        TUS_NOMBRE       VARCHAR2(50) NOT NULL
      )';
  END IF;
END;
/

MERGE INTO MUE_TIPO_USUARIO t
USING (SELECT 'A' AS codigo, 'Administrador' AS nombre FROM dual
       UNION ALL
       SELECT 'C', 'Cliente' FROM dual) src
ON (t.TUS_TIPO_USUARIO = src.codigo)
WHEN MATCHED THEN
  UPDATE SET t.TUS_NOMBRE = src.nombre
WHEN NOT MATCHED THEN
  INSERT (TUS_TIPO_USUARIO, TUS_NOMBRE)
  VALUES (src.codigo, src.nombre);

DECLARE
  v_count NUMBER;
BEGIN
  SELECT COUNT(1)
    INTO v_count
    FROM user_tab_columns
   WHERE table_name = 'MUE_USUARIO'
     AND column_name = 'USU_TIPO_USUARIO';

  IF v_count = 0 THEN
    EXECUTE IMMEDIATE 'ALTER TABLE MUE_USUARIO ADD (USU_TIPO_USUARIO CHAR(1) DEFAULT ''C'' NOT NULL)';
    EXECUTE IMMEDIATE 'ALTER TABLE MUE_USUARIO ADD CONSTRAINT FK_MUE_USUARIO_TIPO_USUARIO FOREIGN KEY (USU_TIPO_USUARIO) REFERENCES MUE_TIPO_USUARIO (TUS_TIPO_USUARIO)';
  END IF;
END;
/

MERGE INTO MUE_ROL r
USING (SELECT 1 AS id, 'ADMIN' AS nombre, 'Administrador' AS descripcion FROM dual
       UNION ALL
       SELECT 2, 'CLIENTE', 'Cliente web/app' FROM dual) src
ON (r.ROL_ROL = src.id)
WHEN MATCHED THEN
  UPDATE SET r.ROL_NOMBRE = src.nombre, r.ROL_DESCRIPCION = src.descripcion
WHEN NOT MATCHED THEN
  INSERT (ROL_ROL, ROL_NOMBRE, ROL_DESCRIPCION)
  VALUES (src.id, src.nombre, src.descripcion);

MERGE INTO MUE_TIPO_DOCUMENTO td
USING (SELECT 1 AS id, 'DPI' AS tipo FROM dual
       UNION ALL
       SELECT 2, 'NIT' FROM dual) src
ON (td.TDC_TIPO_DOCUMENTO = src.id)
WHEN MATCHED THEN
  UPDATE SET td.TDC_TIPO = src.tipo
WHEN NOT MATCHED THEN
  INSERT (TDC_TIPO_DOCUMENTO, TDC_TIPO)
  VALUES (src.id, src.tipo);

MERGE INTO MUE_CATEGORIA c
USING (SELECT 1 AS id, 'SALA' AS tipo, 'Muebles de sala' AS nombre FROM dual) src
ON (c.CAT_CATEGORIA = src.id)
WHEN MATCHED THEN
  UPDATE SET c.CAT_TIPO = src.tipo, c.CAT_NOMBRE = src.nombre
WHEN NOT MATCHED THEN
  INSERT (CAT_CATEGORIA, CAT_TIPO, CAT_NOMBRE)
  VALUES (src.id, src.tipo, src.nombre);

MERGE INTO MUE_ESTADO_ORDEN_VENTA e
USING (SELECT 1 AS id, 'NUEVA' AS nombre FROM dual) src
ON (e.EOV_ESTADO_ORDEN_VENTA = src.id)
WHEN MATCHED THEN
  UPDATE SET e.EOV_ESTADO = src.nombre, e.EOV_DESCRIPCION = 'Orden registrada desde web/app'
WHEN NOT MATCHED THEN
  INSERT (EOV_ESTADO_ORDEN_VENTA, EOV_ESTADO, EOV_DESCRIPCION)
  VALUES (src.id, src.nombre, 'Orden registrada desde web/app');

MERGE INTO MUE_PRODUCTO p
USING (
  SELECT 1 AS id, 1 AS categoria, 'Sillon Oslo' AS nombre, 'Sillon de prueba para flujo local' AS descripcion,
         1299.99 AS precio, 20 AS stock, 95 AS alto, 210 AS ancho, 90 AS prof, 'Gris' AS color, 25000 AS peso,
         'PROD-001' AS referencia
    FROM dual
) src
ON (p.PRO_PRODUCTO = src.id)
WHEN MATCHED THEN
  UPDATE SET p.CAT_CATEGORIA = src.categoria,
             p.PRO_NOMBRE = src.nombre,
             p.PRO_DESCRIPCION = src.descripcion,
             p.PRO_PRECIO_UNITARIO = src.precio,
             p.PRO_CANT_EXISTENTE = src.stock,
             p.PRO_ALTO_CM = src.alto,
             p.PRO_ANCHO_CM = src.ancho,
             p.PRO_PROF_CM = src.prof,
             p.PRO_COLOR = src.color,
             p.PRO_PESO_G = src.peso,
             p.PRO_REFERENCIA = src.referencia
WHEN NOT MATCHED THEN
  INSERT (PRO_PRODUCTO, CAT_CATEGORIA, PRO_NOMBRE, PRO_DESCRIPCION, PRO_PRECIO_UNITARIO, PRO_CANT_EXISTENTE, PRO_ALTO_CM, PRO_ANCHO_CM, PRO_PROF_CM, PRO_COLOR, PRO_PESO_G, PRO_REFERENCIA, PRO_CREATED_AT)
  VALUES (src.id, src.categoria, src.nombre, src.descripcion, src.precio, src.stock, src.alto, src.ancho, src.prof, src.color, src.peso, src.referencia, SYSTIMESTAMP);

MERGE INTO MUE_METODO_PAGO mp
USING (SELECT 1 AS id, 'Tarjeta' AS nombre FROM dual
       UNION ALL
       SELECT 2, 'Transferencia' FROM dual
       UNION ALL
       SELECT 3, 'Contra entrega' FROM dual) src
ON (mp.MPA_METODO_PAGO = src.id)
WHEN MATCHED THEN
  UPDATE SET mp.MPA_METODO = src.nombre
WHEN NOT MATCHED THEN
  INSERT (MPA_METODO_PAGO, MPA_METODO)
  VALUES (src.id, src.nombre);

MERGE INTO MUE_TIPO_EVENTO t
USING (
  SELECT 1 AS id, 'LOGIN' AS tipo FROM dual
  UNION ALL SELECT 2, 'PERFIL_ACTUALIZADO' FROM dual
  UNION ALL SELECT 3, 'PASSWORD_CAMBIADA' FROM dual
  UNION ALL SELECT 4, 'CARRITO_AGREGAR' FROM dual
  UNION ALL SELECT 5, 'COMPRA_CONFIRMADA' FROM dual
) src
ON (t.TEV_TIPO_EVENTO = src.id)
WHEN MATCHED THEN
  UPDATE SET t.TEV_TIPO = src.tipo
WHEN NOT MATCHED THEN
  INSERT (TEV_TIPO_EVENTO, TEV_TIPO)
  VALUES (src.id, src.tipo);

MERGE INTO MUE_USUARIO u
USING (
  SELECT 1 AS id, 2 AS rol, 1 AS tdc, 'cliente1' AS login, '1234' AS pass_hash, 1 AS activo,
         1234567890101 AS doc_num, 'Cliente' AS pnom, 'Demo' AS snom, 'Local' AS pap, '' AS sap,
         'cliente1@muebles.local' AS correo, 'C' AS tipo
    FROM dual
) src
ON (u.USU_USUARIO = src.id)
WHEN MATCHED THEN
  UPDATE SET u.ROL_ROL = src.rol,
             u.TDC_TIPO_DOCUMENTO = src.tdc,
             u.USU_LOGIN = src.login,
             u.USU_PASSWORD_HASH = src.pass_hash,
             u.USU_ACTIVO = src.activo,
             u.USU_NUMERO_DOCUMENTO = src.doc_num,
             u.USU_PRIMER_NOMBRE = src.pnom,
             u.USU_SEGUNDO_NOMBRE = src.snom,
             u.USU_PRIMER_APELLIDO = src.pap,
             u.USU_SEGUNDO_APELLIDO = src.sap,
             u.USU_CORREO = src.correo,
             u.USU_TIPO_USUARIO = src.tipo,
             u.USU_UPDATED_AT = SYSTIMESTAMP
WHEN NOT MATCHED THEN
  INSERT (USU_USUARIO, ROL_ROL, TDC_TIPO_DOCUMENTO, PRF_PROFESION, USU_LOGIN, USU_PASSWORD_HASH, USU_ACTIVO, USU_NUMERO_DOCUMENTO, USU_PRIMER_NOMBRE, USU_SEGUNDO_NOMBRE, USU_PRIMER_APELLIDO, USU_SEGUNDO_APELLIDO, USU_CORREO, USU_CREATED_AT, USU_TIPO_USUARIO)
  VALUES (src.id, src.rol, src.tdc, NULL, src.login, src.pass_hash, src.activo, src.doc_num, src.pnom, src.snom, src.pap, src.sap, src.correo, SYSTIMESTAMP, src.tipo);

MERGE INTO MUE_USUARIO u
USING (
  SELECT 2 AS id, 1 AS rol, 1 AS tdc, 'admin1' AS login, '1234' AS pass_hash, 1 AS activo,
         1234567890102 AS doc_num, 'Admin' AS pnom, 'Demo' AS snom, 'Local' AS pap, '' AS sap,
         'admin1@muebles.local' AS correo, 'A' AS tipo
    FROM dual
) src
ON (u.USU_USUARIO = src.id)
WHEN MATCHED THEN
  UPDATE SET u.ROL_ROL = src.rol,
             u.TDC_TIPO_DOCUMENTO = src.tdc,
             u.USU_LOGIN = src.login,
             u.USU_PASSWORD_HASH = src.pass_hash,
             u.USU_ACTIVO = src.activo,
             u.USU_NUMERO_DOCUMENTO = src.doc_num,
             u.USU_PRIMER_NOMBRE = src.pnom,
             u.USU_SEGUNDO_NOMBRE = src.snom,
             u.USU_PRIMER_APELLIDO = src.pap,
             u.USU_SEGUNDO_APELLIDO = src.sap,
             u.USU_CORREO = src.correo,
             u.USU_TIPO_USUARIO = src.tipo,
             u.USU_UPDATED_AT = SYSTIMESTAMP
WHEN NOT MATCHED THEN
  INSERT (USU_USUARIO, ROL_ROL, TDC_TIPO_DOCUMENTO, PRF_PROFESION, USU_LOGIN, USU_PASSWORD_HASH, USU_ACTIVO, USU_NUMERO_DOCUMENTO, USU_PRIMER_NOMBRE, USU_SEGUNDO_NOMBRE, USU_PRIMER_APELLIDO, USU_SEGUNDO_APELLIDO, USU_CORREO, USU_CREATED_AT, USU_TIPO_USUARIO)
  VALUES (src.id, src.rol, src.tdc, NULL, src.login, src.pass_hash, src.activo, src.doc_num, src.pnom, src.snom, src.pap, src.sap, src.correo, SYSTIMESTAMP, src.tipo);

COMMIT;
