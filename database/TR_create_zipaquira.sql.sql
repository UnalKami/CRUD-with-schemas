CREATE TRIGGER trg_crear_persuasivo_zipaquira
ON zipaquira.casos
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @caso_key INT;
    DECLARE @key_contacto INT;
    DECLARE @responsable_key UNIQUEIDENTIFIER;
    DECLARE @estado_key INT;
    DECLARE @nombre_persuasivo_generado VARCHAR(100);
    DECLARE @fecha_creación DATETIME2;

    SELECT 
        @caso_key = i.identify_key,
        @key_contacto = i.key_contacto,
        @responsable_key = i.responsable_key,
        @estado_key = i.estado_key,
        @fecha_creación = i.fecha_creación
    FROM 
        inserted i;

    INSERT INTO dbo.persuasivos_table (
        caso_key,
        schema_origen,
        nombre_persuasivo,
        key_contacto,
        responsable_key,
        estado_key,
        fecha_creación
    )
    VALUES (
        @caso_key,
        'zipaquira',
        CONCAT('ZIPAQUIRA-', @caso_key),
        @key_contacto,
        @responsable_key,
        @estado_key,
        @fecha_creación
    );
END;