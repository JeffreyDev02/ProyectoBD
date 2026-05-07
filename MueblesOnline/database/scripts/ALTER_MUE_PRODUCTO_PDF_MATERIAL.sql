-- Extensión PDF: columna PRO_Material en MUE_PRODUCTO (nullable; validación de negocio en PKG, no NOT NULL).
-- Ejecutar como MUEBLERIA después del DDL base.

DECLARE
  v_n NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_n FROM user_tab_columns
   WHERE table_name = 'MUE_PRODUCTO' AND column_name = 'PRO_MATERIAL';
  IF v_n = 0 THEN
    EXECUTE IMMEDIATE 'ALTER TABLE MUE_PRODUCTO ADD (PRO_Material VARCHAR2(80))';
  END IF;
END;
/

UPDATE MUE_PRODUCTO
   SET PRO_Material = 'Madera'
 WHERE PRO_Material IS NULL;

COMMIT;
