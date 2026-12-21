IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE TABLE [Ciudades] (
        [Codigo] varchar(5) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Departamento] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Ciudades] PRIMARY KEY ([Codigo])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE TABLE [Consecutivos] (
        [Codigo] varchar(20) NOT NULL,
        [UltimoValor] bigint NOT NULL,
        CONSTRAINT [PK_Consecutivos] PRIMARY KEY ([Codigo])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE TABLE [ParametrosNegocio] (
        [Codigo] varchar(50) NOT NULL,
        [Valor] decimal(18,4) NOT NULL,
        [Descripcion] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_ParametrosNegocio] PRIMARY KEY ([Codigo])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE TABLE [RangosValorDeclarado] (
        [Codigo] varchar(20) NOT NULL,
        [Hasta] decimal(18,2) NOT NULL,
        [Porcentaje] decimal(18,4) NOT NULL,
        CONSTRAINT [PK_RangosValorDeclarado] PRIMARY KEY ([Codigo])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [NombreUsuario] nvarchar(50) NOT NULL,
        [NombreCompleto] nvarchar(150) NOT NULL,
        [Rol] nvarchar(30) NOT NULL,
        [ContrasenaHash] nvarchar(256) NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE TABLE [Envios] (
        [NumeroRemesa] bigint NOT NULL,
        [FechaVenta] datetimeoffset NOT NULL,
        [Remitente_TipoDocumento] varchar(10) NOT NULL,
        [Remitente_NumeroDocumento] varchar(15) NOT NULL,
        [Remitente_PrimerNombre] nvarchar(50) NOT NULL,
        [Remitente_SegundoNombre] nvarchar(50) NULL,
        [Remitente_PrimerApellido] nvarchar(50) NOT NULL,
        [Remitente_SegundoApellido] nvarchar(50) NULL,
        [Remitente_CiudadCodigo] varchar(5) NOT NULL,
        [Remitente_CiudadNombre] nvarchar(100) NOT NULL,
        [Remitente_Direccion] nvarchar(150) NOT NULL,
        [Remitente_Telefono] varchar(10) NOT NULL,
        [Destinatario_TipoDocumento] varchar(10) NOT NULL,
        [Destinatario_NumeroDocumento] varchar(15) NOT NULL,
        [Destinatario_PrimerNombre] nvarchar(50) NOT NULL,
        [Destinatario_SegundoNombre] nvarchar(50) NULL,
        [Destinatario_PrimerApellido] nvarchar(50) NOT NULL,
        [Destinatario_SegundoApellido] nvarchar(50) NULL,
        [Destinatario_CiudadCodigo] varchar(5) NOT NULL,
        [Destinatario_CiudadNombre] nvarchar(100) NOT NULL,
        [Destinatario_Direccion] nvarchar(150) NOT NULL,
        [Destinatario_Telefono] varchar(10) NOT NULL,
        [LargoM] decimal(9,4) NOT NULL,
        [AnchoM] decimal(9,4) NOT NULL,
        [AltoM] decimal(9,4) NOT NULL,
        [PesoKg] decimal(8,3) NOT NULL,
        [ValorDeclarado] decimal(18,2) NOT NULL,
        [ValorBruto] decimal(18,2) NOT NULL,
        [PorcentajeRecargo] decimal(18,4) NOT NULL,
        [CargoValorDeclarado] decimal(18,2) NOT NULL,
        [PorcentajeIva] decimal(18,4) NOT NULL,
        [Iva] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Envios] PRIMARY KEY ([NumeroRemesa]),
        CONSTRAINT [FK_Envios_Ciudades_Destinatario_CiudadCodigo] FOREIGN KEY ([Destinatario_CiudadCodigo]) REFERENCES [Ciudades] ([Codigo]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Envios_Ciudades_Remitente_CiudadCodigo] FOREIGN KEY ([Remitente_CiudadCodigo]) REFERENCES [Ciudades] ([Codigo]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE INDEX [IX_Envios_Destinatario_CiudadCodigo] ON [Envios] ([Destinatario_CiudadCodigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE INDEX [IX_Envios_Remitente_CiudadCodigo] ON [Envios] ([Remitente_CiudadCodigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RangosValorDeclarado_Hasta] ON [RangosValorDeclarado] ([Hasta]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_NombreUsuario] ON [Usuarios] ([NombreUsuario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219170041_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261219170041_Inicial', N'10.0.16');
END;

COMMIT;
GO

