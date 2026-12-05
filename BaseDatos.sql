-- Punto 1: base de datos Reparaciones (tablas, llaves primarias y foraneas)
-- Ejecutar este script primero y despues ProcedimientosAlmacenados.sql
IF DB_ID('Reparaciones') IS NULL
    CREATE DATABASE Reparaciones;
GO

USE Reparaciones;
GO

CREATE TABLE Usuarios (
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    CorreoElectronico NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20)
);

CREATE TABLE Tecnicos (
    TecnicoID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(100)
);

CREATE TABLE Equipos (
    EquipoID INT IDENTITY(1,1) PRIMARY KEY,
    TipoEquipo NVARCHAR(80) NOT NULL,
    Modelo NVARCHAR(80) NOT NULL,
    UsuarioID INT NOT NULL,
    CONSTRAINT FK_Equipos_Usuarios
        FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID)
);

CREATE TABLE Reparaciones (
    ReparacionID INT IDENTITY(1,1) PRIMARY KEY,
    EquipoID INT NOT NULL,
    FechaSolicitud DATE NOT NULL,
    Estado NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_Reparaciones_Equipos
        FOREIGN KEY (EquipoID) REFERENCES Equipos(EquipoID)
);

CREATE TABLE Asignaciones (
    AsignacionID INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID INT NOT NULL,
    TecnicoID INT NOT NULL,
    FechaAsignacion DATE NOT NULL,
    CONSTRAINT FK_Asignaciones_Reparaciones
        FOREIGN KEY (ReparacionID) REFERENCES Reparaciones(ReparacionID),
    CONSTRAINT FK_Asignaciones_Tecnicos
        FOREIGN KEY (TecnicoID) REFERENCES Tecnicos(TecnicoID)
);

CREATE TABLE DetallesReparacion (
    DetalleID INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID INT NOT NULL,
    Descripcion NVARCHAR(200),
    FechaInicio DATE,
    FechaFin DATE,
    CONSTRAINT FK_Detalles_Reparaciones
        FOREIGN KEY (ReparacionID) REFERENCES Reparaciones(ReparacionID)
);
GO
