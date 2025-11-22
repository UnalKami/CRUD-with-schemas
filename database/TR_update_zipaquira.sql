CREATE TRIGGER trg_actualizar_persuasivo_zipaquira
ON zipaquira.casos 
AFTER UPDATE 
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE p
    SET
        p.key_contacto = i.key_contacto,
        p.responsable_key = i.responsable_key,
        p.estado_key = i.estado_key
    FROM
        dbo.persuasivos_table AS p
    INNER JOIN
        inserted AS i ON p.caso_key = i.identify_key
    WHERE
        p.schema_origen = 'zipaquira';
END;