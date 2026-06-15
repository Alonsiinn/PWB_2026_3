/* =====================================================================
   AFLOS Films - Script de creacion de base de datos
   Materia: Tecnologia para el Desarrollo Web - UAI
   Autor: Gonzalo San Martin

   Este script recrea la base Proyecto_DW desde cero porque el backup
   original (Proyecto_DW.bak) fue generado en SQL Server 2025 (v17) y no
   se puede restaurar en versiones anteriores. El esquema se reconstruyo
   a partir de la capa de acceso a datos (DAL) del proyecto.

   Como ejecutar:
     sqlcmd -S . -E -i Proyecto_DW.sql
   o abriendo el archivo en SSMS y presionando F5.
   ===================================================================== */

-- 1) Crear la base (si ya existe, la elimina para empezar limpio)
IF DB_ID('Proyecto_DW') IS NOT NULL
BEGIN
    ALTER DATABASE Proyecto_DW SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Proyecto_DW;
END
GO

CREATE DATABASE Proyecto_DW;
GO

USE Proyecto_DW;
GO

-- 2) Tablas -----------------------------------------------------------

-- Usuarios del sistema
CREATE TABLE Usuario (
    ID_User   INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL,
    Password  NVARCHAR(100) NOT NULL
);
GO

-- Permisos (patron Composite: un permiso puede ser simple o compuesto)
CREATE TABLE Permiso (
    ID_Permiso  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(50) NOT NULL,
    EsCompuesto BIT NOT NULL DEFAULT 0
);
GO

-- Relacion padre/hijo entre permisos (un compuesto agrupa otros permisos)
CREATE TABLE Permiso_Componente (
    ID_Padre INT NOT NULL,
    ID_Hijo  INT NOT NULL,
    CONSTRAINT PK_Permiso_Componente PRIMARY KEY (ID_Padre, ID_Hijo),
    CONSTRAINT FK_PC_Padre FOREIGN KEY (ID_Padre) REFERENCES Permiso(ID_Permiso),
    CONSTRAINT FK_PC_Hijo  FOREIGN KEY (ID_Hijo)  REFERENCES Permiso(ID_Permiso)
);
GO

-- Asignacion de permiso (rol) a cada usuario
CREATE TABLE Usuario_Permiso (
    ID_User    INT NOT NULL,
    ID_Permiso INT NOT NULL,
    CONSTRAINT PK_Usuario_Permiso PRIMARY KEY (ID_User, ID_Permiso),
    CONSTRAINT FK_UP_User    FOREIGN KEY (ID_User)    REFERENCES Usuario(ID_User),
    CONSTRAINT FK_UP_Permiso FOREIGN KEY (ID_Permiso) REFERENCES Permiso(ID_Permiso)
);
GO

-- Bitacora / auditoria de acciones
CREATE TABLE Bitacora (
    ID_Bitacora INT IDENTITY(1,1) PRIMARY KEY,
    ID_User     INT NOT NULL,
    Accion      NVARCHAR(200) NOT NULL,
    Fecha       DATETIME NOT NULL,
    CONSTRAINT FK_Bitacora_User FOREIGN KEY (ID_User) REFERENCES Usuario(ID_User)
);
GO

-- Servicios ofrecidos (packs de contenido automotriz)
CREATE TABLE Servicio (
    ID_Servicio INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(50)  NOT NULL,
    Descripcion NVARCHAR(300) NOT NULL,
    Duracion    NVARCHAR(50)  NOT NULL,
    Precio      DECIMAL(12,2) NOT NULL
);
GO

-- Reservas de sesiones de fotografia/video
CREATE TABLE Reserva (
    ID_Reserva    INT IDENTITY(1,1) PRIMARY KEY,
    ID_Cliente    INT NOT NULL,
    ID_Servicio   INT NOT NULL,
    Fecha         DATETIME NOT NULL,          -- fecha y hora de la sesion
    Ubicacion     NVARCHAR(150) NOT NULL,
    Vehiculo      NVARCHAR(150) NOT NULL,
    Estado        NVARCHAR(30)  NOT NULL,     -- Pendiente, Confirmada, Asignada, Completada, Cancelada
    ID_Creador    INT NULL,                   -- quien hace las tomas
    ID_Editor     INT NULL,                   -- quien edita el contenido
    FechaCreacion DATETIME NOT NULL,
    CONSTRAINT FK_Reserva_Cliente FOREIGN KEY (ID_Cliente)  REFERENCES Usuario(ID_User),
    CONSTRAINT FK_Reserva_Servicio FOREIGN KEY (ID_Servicio) REFERENCES Servicio(ID_Servicio),
    CONSTRAINT FK_Reserva_Creador  FOREIGN KEY (ID_Creador)  REFERENCES Usuario(ID_User),
    CONSTRAINT FK_Reserva_Editor   FOREIGN KEY (ID_Editor)   REFERENCES Usuario(ID_User)
);
GO

-- Entregas: contenido final cargado por el creador/editor para una reserva
CREATE TABLE Entrega (
    ID_Entrega     INT IDENTITY(1,1) PRIMARY KEY,
    ID_Reserva     INT NOT NULL,
    ID_Responsable INT NOT NULL,                -- usuario que sube la entrega
    Url            NVARCHAR(300) NOT NULL,       -- link al video / carpeta de contenido
    Observaciones  NVARCHAR(500) NULL,
    Fecha          DATETIME NOT NULL,
    CONSTRAINT FK_Entrega_Reserva     FOREIGN KEY (ID_Reserva)     REFERENCES Reserva(ID_Reserva),
    CONSTRAINT FK_Entrega_Responsable FOREIGN KEY (ID_Responsable) REFERENCES Usuario(ID_User)
);
GO

-- 3) Stored Procedures ------------------------------------------------

-- Busca un usuario por su nombre de usuario (lo usa UsuarioAD.BuscarPorUsername)
CREATE PROCEDURE USP_USUARIO_USERNAME
    @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID_User, Username, Password
    FROM Usuario
    WHERE Username = @Username;
END
GO

-- Inserta un permiso y devuelve el ID generado (lo usa PermisoDAL.InsertarPermisoSP)
CREATE PROCEDURE sp_InsertarPermiso
    @Nombre      NVARCHAR(50),
    @EsCompuesto BIT,
    @IdPermiso   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Permiso (Nombre, EsCompuesto)
    VALUES (@Nombre, @EsCompuesto);

    SET @IdPermiso = SCOPE_IDENTITY();
END
GO

-- 4) Datos de prueba --------------------------------------------------

-- Permisos simples (acciones / secciones del sistema)
SET IDENTITY_INSERT Permiso ON;
INSERT INTO Permiso (ID_Permiso, Nombre, EsCompuesto) VALUES
    (1, 'Bitacora',        0),
    (2, 'Configuracion',   0),
    (3, 'Perfil',          0),
    (4, 'Reservas',        0),
    (5, 'Servicios',       0),
    (6, 'Entregas',        0),
    (7, 'GestionUsuarios', 0),
    (8, 'GestionReservas', 0),
    -- Permisos compuestos (roles)
    (10, 'Administrador',  1),
    (11, 'Cliente',        1),
    (12, 'Creador',        1),
    (13, 'Editor',         1);
SET IDENTITY_INSERT Permiso OFF;
GO

-- Composicion de cada rol (que permisos simples agrupa)
INSERT INTO Permiso_Componente (ID_Padre, ID_Hijo) VALUES
    -- Administrador: acceso total
    (10, 1), (10, 2), (10, 3), (10, 4), (10, 5), (10, 6), (10, 7), (10, 8),
    -- Cliente: su perfil, reservar y ver servicios
    (11, 3), (11, 4), (11, 5),
    -- Creador: su perfil y subir entregas
    (12, 3), (12, 6),
    -- Editor: su perfil y subir entregas
    (13, 3), (13, 6);
GO

-- Usuarios (uno por rol). Password en texto plano: asi compara el codigo.
SET IDENTITY_INSERT Usuario ON;
INSERT INTO Usuario (ID_User, Username, Password) VALUES
    (1, 'admin',   'admin123'),
    (2, 'cliente', 'cliente123'),
    (3, 'creador', 'creador123'),
    (4, 'editor',  'editor123');
SET IDENTITY_INSERT Usuario OFF;
GO

-- Asignacion de rol a cada usuario
INSERT INTO Usuario_Permiso (ID_User, ID_Permiso) VALUES
    (1, 10),  -- admin   -> Administrador
    (2, 11),  -- cliente -> Cliente
    (3, 12),  -- creador -> Creador
    (4, 13);  -- editor  -> Editor
GO

-- Servicios (packs de AFLOS Films)
INSERT INTO Servicio (Nombre, Descripcion, Duracion, Precio) VALUES
    ('Pack Rolling', 'Tomas en movimiento y estaticas. Entrega de un video vertical editado.', '30-45 minutos', 150000.00),
    ('Pack Pro',     'Tomas multiples en una sesion mas extensa. Entrega de video vertical editado.', 'Hasta 2 horas', 300000.00),
    ('Pack Elite',   'Multiples locaciones, entrega horizontal y vertical, incluye mencion en redes.', '2 a 3 horas', 500000.00);
GO

PRINT 'Base Proyecto_DW creada correctamente con datos de prueba.';
GO
