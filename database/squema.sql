IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[roles_table]') AND type in (N'U'))
CREATE TABLE roles_table (
	identify_key INT PRIMARY KEY IDENTITY(1,1),
	nombre_rol VARCHAR(20) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[estados_table]') AND type in (N'U'))
CREATE TABLE estados_table (
	identify_key INT PRIMARY KEY IDENTITY(1,1),
	nombre_estado VARCHAR(20) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[responsables_table]') AND type in (N'U'))
CREATE TABLE responsables_table (
	identify_key UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	nombre VARCHAR(100) NOT NULL,
	rol_key INT NOT NULL ,
	ultima_operación DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT fk_rol_key FOREIGN KEY (rol_key) REFERENCES roles_table(identify_key)
);

IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'cajica')
    EXEC('CREATE SCHEMA cajica');

IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'tocancipa')
    EXEC('CREATE SCHEMA tocancipa');

IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'zipaquira')
    EXEC('CREATE SCHEMA zipaquira');

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[cajica].[casos]') AND type in (N'U'))
CREATE TABLE cajica.casos (
	identify_key INT PRIMARY KEY IDENTITY(1,1),
	nombre_empresa VARCHAR(100) NOT NULL UNIQUE,
	nit_key INT UNIQUE NOT NULL,
	correo_contacto VARCHAR(100) NOT NULL,
	key_contacto INT NOT NULL,
	nombre_contacto VARCHAR(150) NOT NULL,
	estado_key INT NOT NULL,
	responsable_key UNIQUEIDENTIFIER NOT NULL,
	valor_pago INT NOT NULL,
	fecha_creación DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT fk_estado_key FOREIGN KEY (estado_key) REFERENCES estados_table(identify_key),
	CONSTRAINT fk_responsable_key FOREIGN KEY (responsable_key) REFERENCES responsables_table(identify_key)
);

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[tocancipa].[casos]') AND type in (N'U'))
CREATE TABLE tocancipa.casos (
	identify_key INT PRIMARY KEY IDENTITY(1,1),
	nombre_empresa VARCHAR(100) NOT NULL UNIQUE,
	nit_key INT UNIQUE NOT NULL,
	correo_contacto VARCHAR(100) NOT NULL,
	key_contacto INT NOT NULL,
	nombre_contacto VARCHAR(150) NOT NULL,
	estado_key INT NOT NULL,
	responsable_key UNIQUEIDENTIFIER NOT NULL,
	valor_pago INT NOT NULL,
	fecha_creación DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT fk_estado_key FOREIGN KEY (estado_key) REFERENCES estados_table(identify_key),
	CONSTRAINT fk_responsable_key FOREIGN KEY (responsable_key) REFERENCES responsables_table(identify_key)
);

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[zipaquira].[casos]') AND type in (N'U'))
CREATE TABLE zipaquira.casos (
	identify_key INT PRIMARY KEY IDENTITY(1,1),
	nombre_empresa VARCHAR(100) NOT NULL UNIQUE,
	nit_key INT UNIQUE NOT NULL,
	correo_contacto VARCHAR(100) NOT NULL,
	key_contacto INT NOT NULL,
	nombre_contacto VARCHAR(150) NOT NULL,
	estado_key INT NOT NULL,
	responsable_key UNIQUEIDENTIFIER NOT NULL,
	valor_pago INT NOT NULL,
	fecha_creación DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT fk_estado_key FOREIGN KEY (estado_key) REFERENCES estados_table(identify_key),
	CONSTRAINT fk_responsable_key FOREIGN KEY (responsable_key) REFERENCES responsables_table(identify_key)
);

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[persuasivos_table]') AND type in (N'U'))
CREATE TABLE persuasivos_table (
    identify_key INT PRIMARY KEY IDENTITY(1,1), 
    caso_key INT NOT NULL, 
    schema_origen VARCHAR(10) NOT NULL, 
    nombre_persuasivo VARCHAR(100) NULL, 
    key_contacto INT NOT NULL,
    responsable_key UNIQUEIDENTIFIER NOT NULL,
    estado_key INT NOT NULL,
    fecha_creación DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP
);