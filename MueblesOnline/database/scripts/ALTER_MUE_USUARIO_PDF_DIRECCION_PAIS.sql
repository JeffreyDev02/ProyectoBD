-- Extensión PDF: solo país en MUE_USUARIO
-- Ejecutar como MUEBLERIA después del DDL base y de INIT_PDF_SCOPE (si aplica).

DECLARE
  v_n NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_n FROM user_tab_columns
   WHERE table_name = 'MUE_USUARIO' AND column_name = 'USU_PAIS';
  IF v_n = 0 THEN
    EXECUTE IMMEDIATE 'ALTER TABLE MUE_USUARIO ADD (USU_Pais VARCHAR2(60))';
  END IF;
END;
/

UPDATE MUE_USUARIO SET USU_Pais = 'Guatemala' WHERE USU_Pais IS NULL;

COMMIT;
