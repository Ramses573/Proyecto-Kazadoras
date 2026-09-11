/*
    Datos de prueba para TransporteDB.
    Ejecutar en SQL Server Management Studio o con sqlcmd.

    Usuarios creados:
      admin.pruebas     / AdminPruebas1#
      consulta.pruebas  / ConsultaPrueba1#
      chofer.pruebas    / ChoferPrueba1#

    El script es idempotente: puede ejecutarse varias veces sin duplicar
    registros por identificacion, codigo o fecha de revision.
*/

USE [TransporteDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    /* Los socios deben existir antes que usuarios y autobuses. */
    IF NOT EXISTS (SELECT 1 FROM dbo.Socios WHERE Identificacion = N'900000001')
    BEGIN
        INSERT INTO dbo.Socios
            (Identificacion, Nombre, PrimerApellido, SegundoApellido, Correo, Telefono)
        VALUES
            (N'900000001', N'Ana', N'Prueba', N'Solano', N'ana.prueba@kazadoras.test', N'88880001');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Socios WHERE Identificacion = N'900000002')
    BEGIN
        INSERT INTO dbo.Socios
            (Identificacion, Nombre, PrimerApellido, SegundoApellido, Correo, Telefono)
        VALUES
            (N'900000002', N'Luis', N'Demo', N'Vargas', N'luis.demo@kazadoras.test', N'88880002');
    END;

    /* Usuarios: las contrasenas cumplen la validacion de la aplicacion. */
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Identificacion = N'900000001')
    BEGIN
        INSERT INTO dbo.Usuarios
            (Identificacion, Nombre, PrimerApellido, SegundoApellido, Correo,
             Telefono, Direccion, NombreUsuario, Contrasenia, Rol, IdSocio, IdBusAsignado)
        VALUES
            (N'900000001', N'Administrador', N'Datos', N'Prueba',
             N'admin.pruebas@kazadoras.test', N'88881111', N'Oficina principal',
             N'admin.pruebas', N'AdminPruebas1#', N'Administrador', NULL, NULL);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Identificacion = N'900000002')
    BEGIN
        INSERT INTO dbo.Usuarios
            (Identificacion, Nombre, PrimerApellido, SegundoApellido, Correo,
             Telefono, Direccion, NombreUsuario, Contrasenia, Rol, IdSocio, IdBusAsignado)
        VALUES
            (N'900000002', N'Consultor', N'Datos', N'Prueba',
             N'consulta.pruebas@kazadoras.test', N'88881112', N'Oficina principal',
             N'consulta.pruebas', N'ConsultaPrueba1#', N'Consultor', NULL, NULL);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Identificacion = N'900000003')
    BEGIN
        INSERT INTO dbo.Usuarios
            (Identificacion, Nombre, PrimerApellido, SegundoApellido, Correo,
             Telefono, Direccion, NombreUsuario, Contrasenia, Rol, IdSocio, IdBusAsignado)
        VALUES
            (N'900000003', N'Chofer', N'Datos', N'Prueba',
             N'chofer.pruebas@kazadoras.test', N'88881113', N'Ruta de prueba',
             N'chofer.pruebas', N'ChoferPrueba1#', N'ChoferH', N'900000001', NULL);
    END;

    /* La tabla Choferes se usa para cargar choferes en algunos formularios. */
    IF NOT EXISTS (SELECT 1 FROM dbo.Choferes WHERE Id = N'900000003')
    BEGIN
        INSERT INTO dbo.Choferes (Id, Nombre)
        VALUES (N'900000003', N'Chofer Datos Prueba');
    END;

    /* Autobuses: IdChofer e IdSocio deben existir previamente. */
    IF NOT EXISTS (SELECT 1 FROM dbo.Autobuses WHERE codigo = N'PRUEBA-001')
    BEGIN
        INSERT INTO dbo.Autobuses
            (codigo, placa, Tipo, IdChofer, IdSocio)
        VALUES
            (N'PRUEBA-001', N'PRB-001', N'Buseta', N'900000003', N'900000001');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Autobuses WHERE codigo = N'PRUEBA-002')
    BEGIN
        INSERT INTO dbo.Autobuses
            (codigo, placa, Tipo, IdChofer, IdSocio)
        VALUES
            (N'PRUEBA-002', N'PRB-002', N'Microbus', N'900000003', N'900000002');
    END;

    /* Revisiones: Id es identity, por eso no se incluye en el INSERT. */
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Revisiones
        WHERE CodigoBus = N'PRUEBA-001'
          AND Fecha = CONVERT(datetime2, '2026-01-15T00:00:00', 126)
          AND Tipo = N'General'
    )
    BEGIN
        INSERT INTO dbo.Revisiones (CodigoBus, Fecha, Tipo, Resultado)
        VALUES (N'PRUEBA-001', CONVERT(datetime2, '2026-01-15T00:00:00', 126), N'General', N'Aprobada');
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Revisiones
        WHERE CodigoBus = N'PRUEBA-002'
          AND Fecha = CONVERT(datetime2, '2026-01-20T00:00:00', 126)
          AND Tipo = N'Tecnica'
    )
    BEGIN
        INSERT INTO dbo.Revisiones (CodigoBus, Fecha, Tipo, Resultado)
        VALUES (N'PRUEBA-002', CONVERT(datetime2, '2026-01-20T00:00:00', 126), N'Tecnica', N'Pendiente');
    END;

    COMMIT TRANSACTION;

    SELECT N'Datos de prueba insertados correctamente.' AS Mensaje;
    SELECT Identificacion, NombreUsuario, Rol
    FROM dbo.Usuarios
    WHERE Identificacion IN (N'900000001', N'900000002', N'900000003');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
