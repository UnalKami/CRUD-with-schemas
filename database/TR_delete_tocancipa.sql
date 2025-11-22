CREATE TRIGGER trg_borrar_persuasivo_tocancipa
ON tocancipa.casos
AFTER DELETE
AS
BEGIN
	SET NOCOUNT ON;
	
	DELETE p
	FROM persuasivos_table AS p
	INNER JOIN deleted AS d ON p.caso_key = d.identify_key
	WHERE p.schema_origen = 'tocancipa';
END;
