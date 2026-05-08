-- TEST_SEED_SCOPE.sql
-- Inserta/actualiza datos base para pruebas funcionales del alcance PDF.
-- Uso recomendado:
--   1) @database/scripts/TEST_RESET_SCOPE.sql
--   2) @database/scripts/TEST_SEED_SCOPE.sql
--
-- Credenciales de prueba (determinísticas):
--   Admin:   admin_test / 1234
--   Cliente: cliente_test / 1234
DEFINE TIPO_ADMIN = 'A'
DEFINE TIPO_CLIENTE = 'C'

PROMPT Iniciando carga de datos semilla...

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

MERGE INTO MUE_TIPO_USUARIO t
USING (
  SELECT 'A' codigo, 'Administrador' nombre FROM dual
  UNION ALL
  SELECT 'C' codigo, 'Cliente' nombre FROM dual
) src
ON (t.TUS_TIPO_USUARIO = src.codigo)
WHEN MATCHED THEN UPDATE SET t.TUS_NOMBRE = src.nombre
WHEN NOT MATCHED THEN
  INSERT (TUS_TIPO_USUARIO, TUS_NOMBRE)
  VALUES (src.codigo, src.nombre);

MERGE INTO MUE_ROL r
USING (
  SELECT 1 id, 'ADMIN' nombre, 'Administrador del sistema' descripcion FROM dual
  UNION ALL
  SELECT 2 id, 'CLIENTE' nombre, 'Cliente del portal' descripcion FROM dual
) src
ON (r.ROL_ROL = src.id)
WHEN MATCHED THEN UPDATE SET r.ROL_NOMBRE = src.nombre, r.ROL_DESCRIPCION = src.descripcion
WHEN NOT MATCHED THEN
  INSERT (ROL_ROL, ROL_NOMBRE, ROL_DESCRIPCION)
  VALUES (src.id, src.nombre, src.descripcion);

MERGE INTO MUE_TIPO_DOCUMENTO td
USING (
  SELECT 1 id, 'DPI' tipo FROM dual
  UNION ALL
  SELECT 2 id, 'NIT' tipo FROM dual
) src
ON (td.TDC_TIPO_DOCUMENTO = src.id)
WHEN MATCHED THEN UPDATE SET td.TDC_TIPO = src.tipo
WHEN NOT MATCHED THEN
  INSERT (TDC_TIPO_DOCUMENTO, TDC_TIPO)
  VALUES (src.id, src.tipo);

MERGE INTO MUE_CATEGORIA c
USING (
  SELECT 1 id, 'Interior' tipo, 'Muebles interior' nombre FROM dual
  UNION ALL
  SELECT 2 id, 'Exterior' tipo, 'Muebles exterior' nombre FROM dual
) src
ON (c.CAT_CATEGORIA = src.id)
WHEN MATCHED THEN UPDATE SET c.CAT_TIPO = src.tipo, c.CAT_NOMBRE = src.nombre
WHEN NOT MATCHED THEN
  INSERT (CAT_CATEGORIA, CAT_TIPO, CAT_NOMBRE)
  VALUES (src.id, src.tipo, src.nombre);

MERGE INTO MUE_ESTADO_ORDEN_VENTA e
USING (SELECT 1 id, 'NUEVA' estado, 'Orden creada desde portal' descripcion FROM dual) src
ON (e.EOV_ESTADO_ORDEN_VENTA = src.id)
WHEN MATCHED THEN UPDATE SET e.EOV_ESTADO = src.estado, e.EOV_DESCRIPCION = src.descripcion
WHEN NOT MATCHED THEN
  INSERT (EOV_ESTADO_ORDEN_VENTA, EOV_ESTADO, EOV_DESCRIPCION)
  VALUES (src.id, src.estado, src.descripcion);

MERGE INTO MUE_METODO_PAGO m
USING (
  SELECT 1 id, 'Tarjeta' metodo FROM dual
  UNION ALL
  SELECT 2 id, 'Transferencia' metodo FROM dual
  UNION ALL
  SELECT 3 id, 'Contra entrega' metodo FROM dual
) src
ON (m.MPA_METODO_PAGO = src.id)
WHEN MATCHED THEN UPDATE SET m.MPA_METODO = src.metodo
WHEN NOT MATCHED THEN
  INSERT (MPA_METODO_PAGO, MPA_METODO)
  VALUES (src.id, src.metodo);

-- PRO_Precio_Unitario es NUMBER(7,2): máximo 99999,99 (DDL_MUEBLERIA.sql)
MERGE INTO MUE_PRODUCTO p
USING (
  SELECT 'MESONAT001' ref, 1 cat, 'Mesa Ovalada Natural' nom, 'Mesa estilo griego para interiores' des, 95000 val, 2 stock, 140 alto, 40 ancho, 55 prof, 'Natural' color, 30000 peso FROM dual
  UNION ALL
  SELECT 'MESOCAO001', 1, 'Mesa Ovalada Caoba', 'Mesa estilo griego en acabado caoba', 94500, 3, 140, 40, 55, 'Caoba', 30000 FROM dual
  UNION ALL
  SELECT 'MESOAVE001', 1, 'Mesa Ovalada Avellana', 'Mesa estilo griego color avellana', 89999.99, 1, 140, 60, 55, 'Avellana', 60000 FROM dual
  UNION ALL
  SELECT 'SILLAEXT001', 2, 'Silla Terraza Aluminio', 'Silla para exterior en aluminio fundido', 45000, 6, 95, 48, 50, 'Negro', 12000 FROM dual
) src
ON (p.PRO_REFERENCIA = src.ref)
WHEN MATCHED THEN
  UPDATE SET p.CAT_CATEGORIA = src.cat,
             p.PRO_NOMBRE = src.nom,
             p.PRO_DESCRIPCION = src.des,
             p.PRO_PRECIO_UNITARIO = src.val,
             p.PRO_CANT_EXISTENTE = src.stock,
             p.PRO_ALTO_CM = src.alto,
             p.PRO_ANCHO_CM = src.ancho,
             p.PRO_PROF_CM = src.prof,
             p.PRO_COLOR = src.color,
             p.PRO_PESO_G = src.peso
WHEN NOT MATCHED THEN
  INSERT (CAT_CATEGORIA, PRO_NOMBRE, PRO_DESCRIPCION, PRO_PRECIO_UNITARIO, PRO_CANT_EXISTENTE, PRO_ALTO_CM, PRO_ANCHO_CM, PRO_PROF_CM, PRO_COLOR, PRO_PESO_G, PRO_REFERENCIA, PRO_CREATED_AT)
  VALUES (src.cat, src.nom, src.des, src.val, src.stock, src.alto, src.ancho, src.prof, src.color, src.peso, src.ref, SYSTIMESTAMP);

MERGE INTO MUE_PRECIO pr
USING (
  SELECT p.PRO_PRODUCTO pro_id, p.PRO_PRECIO_UNITARIO precio
    FROM MUE_PRODUCTO p
   WHERE p.PRO_REFERENCIA IN ('MESONAT001', 'MESOCAO001', 'MESOAVE001', 'SILLAEXT001')
) src
ON (pr.PRO_PRODUCTO = src.pro_id AND pr.PRE_FECHA_INI = DATE '2026-01-01')
WHEN MATCHED THEN
  UPDATE SET pr.PRE_VALOR = src.precio, pr.PRE_FECHA_FIN = NULL, pr.PRE_ACTIVO = 1
WHEN NOT MATCHED THEN
  INSERT (PRO_PRODUCTO, PRE_VALOR, PRE_FECHA_INI, PRE_FECHA_FIN, PRE_ACTIVO)
  VALUES (src.pro_id, src.precio, DATE '2026-01-01', NULL, 1);

MERGE INTO MUE_USUARIO u
USING (
  SELECT 'admin_test' login, 1 rol, 1 tdc, 1000000000001 doc, 'Admin' nom, 'Test' snom, 'Portal' ape1, 'Local' ape2, 'admin_test@muebles.local' correo, 'A' tipo FROM dual
  UNION ALL
  SELECT 'cliente_test', 2, 1, 1000000000002, 'Cliente', 'Test', 'Portal', 'Local', 'cliente_test@muebles.local', 'C' FROM dual
) src
ON (u.USU_LOGIN = src.login)
WHEN MATCHED THEN
  UPDATE SET u.ROL_ROL = src.rol,
             u.TDC_TIPO_DOCUMENTO = src.tdc,
             u.USU_PASSWORD_HASH = '1234',
             u.USU_ACTIVO = 1,
             u.USU_NUMERO_DOCUMENTO = src.doc,
             u.USU_PRIMER_NOMBRE = src.nom,
             u.USU_SEGUNDO_NOMBRE = src.snom,
             u.USU_PRIMER_APELLIDO = src.ape1,
             u.USU_SEGUNDO_APELLIDO = src.ape2,
             u.USU_CORREO = src.correo,
             u.USU_TIPO_USUARIO = src.tipo,
             u.USU_UPDATED_AT = SYSTIMESTAMP
WHEN NOT MATCHED THEN
  INSERT (ROL_ROL, TDC_TIPO_DOCUMENTO, PRF_PROFESION, USU_LOGIN, USU_PASSWORD_HASH, USU_ACTIVO, USU_NUMERO_DOCUMENTO, USU_PRIMER_NOMBRE, USU_SEGUNDO_NOMBRE, USU_PRIMER_APELLIDO, USU_SEGUNDO_APELLIDO, USU_CORREO, USU_CREATED_AT, USU_TIPO_USUARIO)
  VALUES (src.rol, src.tdc, NULL, src.login, '1234', 1, src.doc, src.nom, src.snom, src.ape1, src.ape2, src.correo, SYSTIMESTAMP, src.tipo);

COMMIT;

PROMPT Datos semilla cargados correctamente.
