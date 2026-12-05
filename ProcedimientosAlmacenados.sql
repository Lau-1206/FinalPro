-- Punto 3: procedimientos almacenados del CRUD
-- Se asume que las tablas ya existen (punto 1) y que los ID son IDENTITY
-- Cambie el nombre de la base de datos si el suyo es otro
USE Reparaciones;
GO

-- ================= USUARIOS =================
CREATE OR ALTER PROCEDURE sp_Usuarios_Insertar
    @Nombre NVARCHAR(100),
    @CorreoElectronico NVARCHAR(100),
    @Telefono NVARCHAR(20)
AS
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono)
    VALUES (@Nombre, @CorreoElectronico, @Telefono);
END
GO

-- si @UsuarioID es NULL devuelve todos
CREATE OR ALTER PROCEDURE sp_Usuarios_Consultar
    @UsuarioID INT = NULL
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono
    FROM Usuarios
    WHERE @UsuarioID IS NULL OR UsuarioID = @UsuarioID;
END
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Modificar
    @UsuarioID INT,
    @Nombre NVARCHAR(100),
    @CorreoElectronico NVARCHAR(100),
    @Telefono NVARCHAR(20)
AS
BEGIN
    UPDATE Usuarios
    SET Nombre = @Nombre,
        CorreoElectronico = @CorreoElectronico,
        Telefono = @Telefono
    WHERE UsuarioID = @UsuarioID;
END
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Eliminar
    @UsuarioID INT
AS
BEGIN
    DELETE FROM Usuarios WHERE UsuarioID = @UsuarioID;
END
GO

-- ================= TECNICOS =================
CREATE OR ALTER PROCEDURE sp_Tecnicos_Insertar
    @Nombre NVARCHAR(100),
    @Especialidad NVARCHAR(100)
AS
BEGIN
    INSERT INTO Tecnicos (Nombre, Especialidad)
    VALUES (@Nombre, @Especialidad);
END
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Consultar
    @TecnicoID INT = NULL
AS
BEGIN
    SELECT TecnicoID, Nombre, Especialidad
    FROM Tecnicos
    WHERE @TecnicoID IS NULL OR TecnicoID = @TecnicoID;
END
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Modificar
    @TecnicoID INT,
    @Nombre NVARCHAR(100),
    @Especialidad NVARCHAR(100)
AS
BEGIN
    UPDATE Tecnicos
    SET Nombre = @Nombre,
        Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Eliminar
    @TecnicoID INT
AS
BEGIN
    DELETE FROM Tecnicos WHERE TecnicoID = @TecnicoID;
END
GO

-- ================= EQUIPOS =================
CREATE OR ALTER PROCEDURE sp_Equipos_Insertar
    @TipoEquipo NVARCHAR(80),
    @Modelo NVARCHAR(80),
    @UsuarioID INT
AS
BEGIN
    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID)
    VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END
GO

-- devuelve tambien el nombre del usuario para mostrarlo en la tabla
CREATE OR ALTER PROCEDURE sp_Equipos_Consultar
    @EquipoID INT = NULL
AS
BEGIN
    SELECT e.EquipoID, e.TipoEquipo, e.Modelo, e.UsuarioID,
           u.Nombre AS NombreUsuario
    FROM Equipos e
    INNER JOIN Usuarios u ON u.UsuarioID = e.UsuarioID
    WHERE @EquipoID IS NULL OR e.EquipoID = @EquipoID;
END
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Modificar
    @EquipoID INT,
    @TipoEquipo NVARCHAR(80),
    @Modelo NVARCHAR(80),
    @UsuarioID INT
AS
BEGIN
    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Eliminar
    @EquipoID INT
AS
BEGIN
    DELETE FROM Equipos WHERE EquipoID = @EquipoID;
END
GO
