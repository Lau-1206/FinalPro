-- =====================================================
-- Base de datos: ReparacionesDB (SQL Server / T-SQL)
-- =====================================================
IF DB_ID('ReparacionesDB') IS NULL
    CREATE DATABASE ReparacionesDB;
GO
USE ReparacionesDB;
GO

-- ================= 1. TABLAS =================
CREATE TABLE Usuarios (
    UsuarioID         INT IDENTITY(1,1) PRIMARY KEY,
    Nombre            VARCHAR(100) NOT NULL,
    CorreoElectronico VARCHAR(150) NOT NULL UNIQUE,
    Telefono          VARCHAR(20)  NULL
);

CREATE TABLE Equipos (
    EquipoID   INT IDENTITY(1,1) PRIMARY KEY,
    TipoEquipo VARCHAR(80) NOT NULL,
    Modelo     VARCHAR(80) NOT NULL,
    UsuarioID  INT NOT NULL,
    CONSTRAINT FK_Equipos_Usuarios FOREIGN KEY (UsuarioID)
        REFERENCES Usuarios(UsuarioID)
);

CREATE TABLE Tecnicos (
    TecnicoID    INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       VARCHAR(100) NOT NULL,
    Especialidad VARCHAR(100) NULL
);

CREATE TABLE Reparaciones (
    ReparacionID   INT IDENTITY(1,1) PRIMARY KEY,
    EquipoID       INT NOT NULL,
    FechaSolicitud DATE NOT NULL DEFAULT GETDATE(),
    Estado         VARCHAR(30) NOT NULL DEFAULT 'Pendiente',
    CONSTRAINT FK_Reparaciones_Equipos FOREIGN KEY (EquipoID)
        REFERENCES Equipos(EquipoID)
);

CREATE TABLE Asignaciones (
    AsignacionID    INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID    INT NOT NULL,
    TecnicoID       INT NOT NULL,
    FechaAsignacion DATE NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Asignaciones_Reparaciones FOREIGN KEY (ReparacionID)
        REFERENCES Reparaciones(ReparacionID),
    CONSTRAINT FK_Asignaciones_Tecnicos FOREIGN KEY (TecnicoID)
        REFERENCES Tecnicos(TecnicoID)
);

CREATE TABLE DetallesReparacion (
    DetalleID    INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID INT NOT NULL,
    Descripcion  VARCHAR(255) NULL,
    FechaInicio  DATE NULL,
    FechaFin     DATE NULL,
    CONSTRAINT FK_Detalles_Reparaciones FOREIGN KEY (ReparacionID)
        REFERENCES Reparaciones(ReparacionID)
);

-- Tabla para el Login (punto 5)
CREATE TABLE UsuariosSistema (
    LoginID      INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
    Clave        VARBINARY(64) NOT NULL   -- hash SHA-256
);
GO

-- ================= 3. PROCEDIMIENTOS: USUARIOS =================
CREATE PROCEDURE sp_Usuarios_Crear
    @Nombre VARCHAR(100), @Correo VARCHAR(150), @Telefono VARCHAR(20)
AS
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono)
    VALUES (@Nombre, @Correo, @Telefono);
END
GO
CREATE PROCEDURE sp_Usuarios_Consultar
    @UsuarioID INT = NULL      -- NULL = todos
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono
    FROM Usuarios
    WHERE @UsuarioID IS NULL OR UsuarioID = @UsuarioID;
END
GO
CREATE PROCEDURE sp_Usuarios_Modificar
    @UsuarioID INT, @Nombre VARCHAR(100), @Correo VARCHAR(150), @Telefono VARCHAR(20)
AS
BEGIN
    UPDATE Usuarios
    SET Nombre = @Nombre, CorreoElectronico = @Correo, Telefono = @Telefono
    WHERE UsuarioID = @UsuarioID;
END
GO
CREATE PROCEDURE sp_Usuarios_Borrar
    @UsuarioID INT
AS
BEGIN
    DELETE FROM Usuarios WHERE UsuarioID = @UsuarioID;
END
GO

-- ================= 3. PROCEDIMIENTOS: EQUIPOS =================
CREATE PROCEDURE sp_Equipos_Crear
    @TipoEquipo VARCHAR(80), @Modelo VARCHAR(80), @UsuarioID INT
AS
BEGIN
    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID)
    VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END
GO
CREATE PROCEDURE sp_Equipos_Consultar
    @EquipoID INT = NULL
AS
BEGIN
    SELECT e.EquipoID, e.TipoEquipo, e.Modelo, e.UsuarioID, u.Nombre AS NombreUsuario
    FROM Equipos e
    INNER JOIN Usuarios u ON u.UsuarioID = e.UsuarioID
    WHERE @EquipoID IS NULL OR e.EquipoID = @EquipoID;
END
GO
CREATE PROCEDURE sp_Equipos_Modificar
    @EquipoID INT, @TipoEquipo VARCHAR(80), @Modelo VARCHAR(80), @UsuarioID INT
AS
BEGIN
    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo, Modelo = @Modelo, UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END
GO
CREATE PROCEDURE sp_Equipos_Borrar
    @EquipoID INT
AS
BEGIN
    DELETE FROM Equipos WHERE EquipoID = @EquipoID;
END
GO

-- ================= 3. PROCEDIMIENTOS: TECNICOS =================
CREATE PROCEDURE sp_Tecnicos_Crear
    @Nombre VARCHAR(100), @Especialidad VARCHAR(100)
AS
BEGIN
    INSERT INTO Tecnicos (Nombre, Especialidad) VALUES (@Nombre, @Especialidad);
END
GO
CREATE PROCEDURE sp_Tecnicos_Consultar
    @TecnicoID INT = NULL
AS
BEGIN
    SELECT TecnicoID, Nombre, Especialidad
    FROM Tecnicos
    WHERE @TecnicoID IS NULL OR TecnicoID = @TecnicoID;
END
GO
CREATE PROCEDURE sp_Tecnicos_Modificar
    @TecnicoID INT, @Nombre VARCHAR(100), @Especialidad VARCHAR(100)
AS
BEGIN
    UPDATE Tecnicos SET Nombre = @Nombre, Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END
GO
CREATE PROCEDURE sp_Tecnicos_Borrar
    @TecnicoID INT
AS
BEGIN
    DELETE FROM Tecnicos WHERE TecnicoID = @TecnicoID;
END
GO

--================== 4. PROCEDIMIENTOS REPARACIONES, DETALLES, ASIGNACIONES =================
USE ReparacionesDB
GO

CREATE PROCEDURE sp_Reparaciones_Consultar
    @ReparacionID INT = NULL
AS 
BEGIN
    SELECT ReparacionID, EquipoID, FechaSolicitud, Estado
    FROM Reparaciones
    WHERE (@ReparacionID IS NULL OR ReparacionID = @ReparacionID)
END
GO

CREATE PROCEDURE sp_Reparaciones_Crear
    @EquipoID INT,
    @FechaSolicitud DATE = NULL,
    @Estado VARCHAR(30) = 'Pendiente'
AS
BEGIN
    INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado)
    VALUES (@EquipoID,ISNULL(@FechaSolicitud, CAST(GETDATE() AS DATE)),ISNULL(NULLIF(LTRIM(RTRIM(@Estado)), ''), 'Pendiente'))
    SELECT SCOPE_IDENTITY() AS NuevoID
END
GO

CREATE PROCEDURE sp_Reparaciones_Modificar
    @ReparacionID INT,
    @EquipoID INT,
    @FechaSolicitud DATE,
    @Estado VARCHAR(30)
AS
BEGIN
    UPDATE Reparaciones
    SET
        EquipoID = @EquipoID,
        FechaSolicitud = @FechaSolicitud,
        Estado = @Estado
    WHERE ReparacionID = @ReparacionID
END
GO

CREATE PROCEDURE sp_Reparaciones_Borrar
    @ReparacionID INT
AS
BEGIN
    DELETE FROM Reparaciones
    WHERE ReparacionID = @ReparacionID
END
GO

CREATE PROCEDURE sp_DetallesReparacion_Consultar
    @DetalleID INT = NULL,
    @ReparacionID INT = NULL
AS
BEGIN
    SELECT
        DetalleID,
        ReparacionID,
        Descripcion,
        FechaInicio,
        FechaFin
    FROM DetallesReparacion
    WHERE (@DetalleID IS NULL OR DetalleID = @DetalleID)
      AND (@ReparacionID IS NULL OR ReparacionID = @ReparacionID)
END
GO

CREATE PROCEDURE sp_DetallesReparacion_Crear
    @ReparacionID INT,
    @Descripcion VARCHAR(255) = NULL,
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL
AS
BEGIN
    INSERT INTO DetallesReparacion (ReparacionID, Descripcion, FechaInicio, FechaFin)
    VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin);
    SELECT SCOPE_IDENTITY() AS NuevoID;
END
GO

CREATE PROCEDURE sp_DetallesReparacion_Modificar
    @DetalleID INT,
    @ReparacionID INT,
    @Descripcion VARCHAR(255) = NULL,
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL
AS
BEGIN
    UPDATE DetallesReparacion
    SET
        ReparacionID = @ReparacionID,
        Descripcion = @Descripcion,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin
    WHERE DetalleID = @DetalleID
END
GO

CREATE PROCEDURE sp_DetallesReparacion_Borrar
    @DetalleID INT
AS
BEGIN
    DELETE FROM DetallesReparacion
    WHERE DetalleID = @DetalleID
END
GO

CREATE PROCEDURE sp_Asignaciones_Consultar
    @AsignacionID INT = NULL
AS
BEGIN
    SELECT
        AsignacionID,
        ReparacionID,
        TecnicoID,
        FechaAsignacion
    FROM Asignaciones
    WHERE (@AsignacionID IS NULL OR AsignacionID = @AsignacionID)
END
GO

CREATE PROCEDURE sp_Asignaciones_Crear
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE = NULL
AS
BEGIN
    INSERT INTO Asignaciones (ReparacionID, TecnicoID, FechaAsignacion)
    VALUES (@ReparacionID,@TecnicoID,ISNULL(@FechaAsignacion, GETDATE()))
    SELECT SCOPE_IDENTITY() AS NuevoID
END
GO

CREATE PROCEDURE sp_Asignaciones_Modificar
    @AsignacionID INT,
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE
AS
BEGIN
    UPDATE Asignaciones
    SET
        ReparacionID = @ReparacionID,
        TecnicoID = @TecnicoID,
        FechaAsignacion = @FechaAsignacion
    WHERE AsignacionID = @AsignacionID
END
GO

CREATE PROCEDURE sp_Asignaciones_Borrar
    @AsignacionID INT
AS
BEGIN
    DELETE FROM Asignaciones
    WHERE AsignacionID = @AsignacionID
END
GO

-- ================= 5. LOGIN =================
CREATE PROCEDURE sp_Login_Validar
    @NombreUsuario VARCHAR(50), @Clave VARCHAR(100)
AS
BEGIN
    SELECT LoginID, NombreUsuario
    FROM UsuariosSistema
    WHERE NombreUsuario = @NombreUsuario
      AND Clave = HASHBYTES('SHA2_256', @Clave);
END
GO
CREATE PROCEDURE sp_Login_Registrar
    @NombreUsuario VARCHAR(50), @Clave VARCHAR(100)
AS
BEGIN
    INSERT INTO UsuariosSistema (NombreUsuario, Clave)
    VALUES (@NombreUsuario, HASHBYTES('SHA2_256', @Clave));
END
GO

-- Usuario inicial: admin / Admin123
EXEC sp_Login_Registrar 'admin', 'Admin123';
GO
