-- TEST_RESET_SCOPE.sql
-- Limpia datos transaccionales y de prueba para MueblesOnline.
-- Uso:
--   sqlplus usuario/password@conexion @database/scripts/TEST_RESET_SCOPE.sql
-- Nota: evita DDL destructivo. No elimina tablas ni secuencias.

PROMPT Iniciando limpieza de datos de prueba...

BEGIN
  -- Dependencias de orden -> detalle -> factura -> transacciones
  DELETE FROM MUE_HIST_TRANSACCION;
  DELETE FROM MUE_FACTURA;
  DELETE FROM MUE_ORDEN_DETALLE;
  DELETE FROM MUE_ORDEN_VENTA;
  DELETE FROM MUE_EVENTO_APLICACION;
  DELETE FROM MUE_DEVOLUCION;
  DELETE FROM MUE_NOTA_CREDITO;
  DELETE FROM MUE_NOTA_DEBITO;

  -- Datos funcionales de precios/productos para pruebas del portal
  DELETE FROM MUE_PRECIO;
  DELETE FROM MUE_PRODUCTO
   WHERE PRO_REFERENCIA IN ('MESONAT001', 'MESOCAO001', 'MESOAVE001', 'SILLAEXT001');

  -- Usuarios de prueba determinísticos
  DELETE FROM MUE_USUARIO
   WHERE USU_LOGIN IN ('admin_test', 'cliente_test');

  COMMIT;
END;
/

PROMPT Limpieza finalizada.
