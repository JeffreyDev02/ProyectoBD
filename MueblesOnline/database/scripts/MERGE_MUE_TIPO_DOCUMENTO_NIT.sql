-- Asegura tipo de documento NIT (id 2) para coincidir con el portal (DPI=1, NIT=2).
-- Ejecutar como MUEBLERIA si al editar cliente aparece "El tipo de documento no existe".

MERGE INTO MUE_TIPO_DOCUMENTO td
USING (SELECT 2 AS id, 'NIT' AS tipo FROM dual) src
ON (td.TDC_TIPO_DOCUMENTO = src.id)
WHEN MATCHED THEN
  UPDATE SET td.TDC_TIPO = src.tipo
WHEN NOT MATCHED THEN
  INSERT (TDC_TIPO_DOCUMENTO, TDC_TIPO)
  VALUES (src.id, src.tipo);

COMMIT;
