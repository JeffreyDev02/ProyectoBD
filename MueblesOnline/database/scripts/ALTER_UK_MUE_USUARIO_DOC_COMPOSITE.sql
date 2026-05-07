-- -----------------------------------------------------------------------------
-- Unicidad de documento por tipo (TDC + número), no solo por número.
-- Ejecutar conectado al esquema MUEBLERIA.
-- Requiere que no existan filas con el mismo par (TDC_Tipo_Documento, USU_Numero_Documento).
-- Con el índice anterior (solo número) esto ya se cumplía; tras el cambio se permiten
-- el mismo número para distintos tipos (ej. mismo valor simbólico DPI vs NIT si aplica).
-- -----------------------------------------------------------------------------

DECLARE
  v_exists_old NUMBER;
  v_exists_new NUMBER;
BEGIN
  SELECT COUNT(1)
    INTO v_exists_old
    FROM USER_CONSTRAINTS
   WHERE TABLE_NAME = 'MUE_USUARIO'
     AND CONSTRAINT_NAME = 'UK_MUE_USUARIO_DOC'
     AND CONSTRAINT_TYPE = 'U';

  IF v_exists_old > 0 THEN
    EXECUTE IMMEDIATE 'ALTER TABLE MUE_USUARIO DROP CONSTRAINT UK_MUE_USUARIO_DOC';
  END IF;

  SELECT COUNT(1)
    INTO v_exists_new
    FROM USER_CONSTRAINTS
   WHERE TABLE_NAME = 'MUE_USUARIO'
     AND CONSTRAINT_NAME = 'UK_MUE_USUARIO_TDC_DOC'
     AND CONSTRAINT_TYPE = 'U';

  IF v_exists_new = 0 THEN
    BEGIN
      EXECUTE IMMEDIATE 'ALTER TABLE MUE_USUARIO ADD CONSTRAINT UK_MUE_USUARIO_TDC_DOC UNIQUE (TDC_TIPO_DOCUMENTO, USU_NUMERO_DOCUMENTO)';
    EXCEPTION
      WHEN OTHERS THEN
        IF SQLCODE != -2261 THEN -- ORA-02261: este tipo de clave única o primaria ya existe en la tabla
          RAISE;
        END IF;
    END;
  END IF;
END;
/
