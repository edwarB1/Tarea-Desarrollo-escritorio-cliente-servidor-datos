
IF DB_ID('SistemaFacturacion') IS NULL
BEGIN
    CREATE DATABASE SistemaFacturacion;
END
GO

USE SistemaFacturacion;
GO

IF OBJECT_ID('DetalleFacturas', 'U') IS NOT NULL DROP TABLE DetalleFacturas;
IF OBJECT_ID('Facturas',        'U') IS NOT NULL DROP TABLE Facturas;
IF OBJECT_ID('Informes',        'U') IS NOT NULL DROP TABLE Informes;
IF OBJECT_ID('Usuarios',        'U') IS NOT NULL DROP TABLE Usuarios;
IF OBJECT_ID('Productos',       'U') IS NOT NULL DROP TABLE Productos;
IF OBJECT_ID('Clientes',        'U') IS NOT NULL DROP TABLE Clientes;
IF OBJECT_ID('Empleados',       'U') IS NOT NULL DROP TABLE Empleados;
IF OBJECT_ID('Categorias',      'U') IS NOT NULL DROP TABLE Categorias;
IF OBJECT_ID('RolesEmpleados',  'U') IS NOT NULL DROP TABLE RolesEmpleados;
GO

CREATE TABLE RolesEmpleados
(
    IdRol      INT IDENTITY(1,1) PRIMARY KEY,
    NombreRol  VARCHAR(100) NOT NULL,
    Estado     BIT NOT NULL DEFAULT(1)
);

CREATE TABLE Categorias
(
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(200) NULL,
    Estado      BIT NOT NULL DEFAULT(1)
);

CREATE TABLE Clientes
(
    IdCliente  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(150) NOT NULL,
    Documento  VARCHAR(50)  NOT NULL,
    Telefono   VARCHAR(50)  NULL,
    Direccion  VARCHAR(200) NULL,
    Correo     VARCHAR(150) NULL,
    Estado     BIT NOT NULL DEFAULT(1)
);

CREATE TABLE Empleados
(
    IdEmpleado INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(100) NOT NULL,
    Apellido   VARCHAR(100) NULL,
    Documento  VARCHAR(50)  NOT NULL,
    Telefono   VARCHAR(50)  NULL,
    Direccion  VARCHAR(200) NULL,
    Correo     VARCHAR(150) NULL,
    IdRol      INT NOT NULL,
    Estado     BIT NOT NULL DEFAULT(1),
    CONSTRAINT FK_Empleados_Roles
        FOREIGN KEY (IdRol) REFERENCES RolesEmpleados(IdRol)
);

CREATE TABLE Productos
(
    IdProducto  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(150)  NOT NULL,
    Precio      DECIMAL(18,2) NOT NULL,
    Stock       INT           NOT NULL,
    IdCategoria INT           NOT NULL,
    Estado      BIT NOT NULL DEFAULT(1),
    CONSTRAINT FK_Productos_Categorias
        FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
);

CREATE TABLE Usuarios
(
    IdUsuario  INT IDENTITY(1,1) PRIMARY KEY,
    Usuario    NVARCHAR(50) NOT NULL,
    Clave      NVARCHAR(50) NOT NULL,
    IdEmpleado INT NOT NULL,
    Estado     INT NOT NULL DEFAULT(1),
    CONSTRAINT FK_Usuarios_Empleados
        FOREIGN KEY (IdEmpleado) REFERENCES Empleados(IdEmpleado)
);

CREATE TABLE Facturas
(
    IdFactura      INT IDENTITY(1,1) PRIMARY KEY,
    NumeroFactura  VARCHAR(20)  NOT NULL,
    FechaRegistro  DATETIME     NOT NULL,
    FechaFactura   DATETIME     NOT NULL,
    IdCliente      INT          NOT NULL,
    IdEmpleado     INT          NOT NULL,
    SubTotal       DECIMAL(18,2) NOT NULL,
    IVA            DECIMAL(18,2) NOT NULL,
    Descuento      DECIMAL(18,2) NOT NULL,
    Total          DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Facturas_Clientes
        FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente),
    CONSTRAINT FK_Facturas_Empleados
        FOREIGN KEY (IdEmpleado) REFERENCES Empleados(IdEmpleado)
);

CREATE TABLE DetalleFacturas
(
    IdDetalle      INT IDENTITY(1,1) PRIMARY KEY,
    IdFactura      INT          NOT NULL,
    IdProducto     INT          NOT NULL,
    Cantidad       INT          NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    Total          DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_DetalleFacturas_Facturas
        FOREIGN KEY (IdFactura) REFERENCES Facturas(IdFactura),
    CONSTRAINT FK_DetalleFacturas_Productos
        FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
);

CREATE TABLE Informes
(
    IdInforme  INT IDENTITY(1,1) PRIMARY KEY,
    TipoInforme VARCHAR(50) NOT NULL,
    Fecha       DATE        NOT NULL,
    Detalle     VARCHAR(200) NOT NULL,
    Valor       DECIMAL(18,2) NOT NULL
);
GO

DELETE FROM Informes;
DELETE FROM DetalleFacturas;
DELETE FROM Facturas;
DELETE FROM Usuarios;
DELETE FROM Empleados;
DELETE FROM Productos;
DELETE FROM Clientes;
DELETE FROM Categorias;
DELETE FROM RolesEmpleados;
GO

DBCC CHECKIDENT ('Informes',        RESEED, 0);
DBCC CHECKIDENT ('DetalleFacturas', RESEED, 0);
DBCC CHECKIDENT ('Facturas',        RESEED, 0);
DBCC CHECKIDENT ('Usuarios',        RESEED, 0);
DBCC CHECKIDENT ('Empleados',       RESEED, 0);
DBCC CHECKIDENT ('Productos',       RESEED, 0);
DBCC CHECKIDENT ('Clientes',        RESEED, 0);
DBCC CHECKIDENT ('Categorias',      RESEED, 0);
DBCC CHECKIDENT ('RolesEmpleados',  RESEED, 0);
GO
INSERT INTO RolesEmpleados (NombreRol, Estado) VALUES
('Administrador', 1),
('Vendedor',      1),
('Cajero',        1),
('Supervisor',    1);
GO


INSERT INTO Categorias (Nombre, Descripcion, Estado) VALUES
('Electrónica', 'Dispositivos electrónicos y tecnología', 1),
('Hogar',       'Artículos para el hogar y decoración',   1),
('Ropa',        'Prendas de vestir para hombre y mujer',  1),
('Alimentos',   'Productos comestibles y bebidas',        1),
('Papelería',   'Útiles escolares y de oficina',          1);
GO


INSERT INTO Clientes (Nombre, Documento, Telefono, Direccion, Correo, Estado) VALUES
('Juan Pérez',       '123456789', '3001234567', 'Calle 10 #5-20', 'juan@gmail.com',   1),
('María Gómez',      '987654321', '3017654321', 'Av 30 #12-45',   'maria@gmail.com',  1),
('Carlos Rodríguez', '111222333', '3109998877', 'Cra 5 #20-10',   'carlos@gmail.com', 1),
('Ana Martínez',     '444555666', '3201112233', 'Calle 50 #8-30', 'ana@gmail.com',    1),
('Laura Díaz',       '999888777', '3009998888', 'Av 5 #1-10',     'laura@gmail.com',  1);
GO


INSERT INTO Empleados (Nombre, Apellido, Documento, Telefono, Direccion, Correo, IdRol, Estado) VALUES
('Admin',   'Sistema',    '000000000', '3000000000', 'Oficina Central',  'admin@empresa.com',  1, 1),
('Pedro',   'López',      '100200300', '3100200300', 'Calle 1 #2-3',     'pedro@empresa.com',  2, 1),
('Laura',   'Fernández',  '200300400', '3200300400', 'Av 2 #3-4',        'laura@empresa.com',  3, 1),
('Andrés',  'Torres',     '300400500', '3300400500', 'Cra 3 #4-5',       'andres@empresa.com', 4, 1);
GO


INSERT INTO Productos (Nombre, Precio, Stock, IdCategoria, Estado) VALUES
('Mouse inalámbrico',    55000.00, 30, 1, 1),
('Teclado mecánico',    220000.00, 15, 1, 1),
('Audífonos Bluetooth', 180000.00, 20, 1, 1),
('Sartén antiadherente', 78000.00, 25, 2, 1),
('Juego de vasos x6',    45000.00, 40, 2, 1),
('Almohada ortopédica',  69000.00, 18, 2, 1),
('Camiseta básica',      35000.00, 50, 3, 1),
('Jean clásico',        120000.00, 22, 3, 1),
('Chaqueta impermeable',210000.00, 10, 3, 1),
('Galletas integrales',   8500.00, 60, 4, 1),
('Jugo natural 1L',       6500.00, 45, 4, 1),
('Café molido 500g',     24000.00, 35, 4, 1),
('Cuaderno 100 hojas',    7000.00,100, 5, 1),
('Esferos x10',           9500.00, 80, 5, 1),
('Resaltadores x6',      12000.00, 50, 5, 1);
GO


INSERT INTO Usuarios (Usuario, Clave, IdEmpleado, Estado) VALUES
('admin', '1234', 1, 1);
GO


DECLARE @IdFac1 INT, @IdFac2 INT;

INSERT INTO Facturas (NumeroFactura, FechaRegistro, FechaFactura, IdCliente, IdEmpleado,
                      SubTotal, IVA, Descuento, Total)
VALUES ('FAC-001', GETDATE(), GETDATE(), 1, 2, 220000.00, 41800.00, 0.00, 261800.00);
SET @IdFac1 = SCOPE_IDENTITY();

INSERT INTO Facturas (NumeroFactura, FechaRegistro, FechaFactura, IdCliente, IdEmpleado,
                      SubTotal, IVA, Descuento, Total)
VALUES ('FAC-002', GETDATE(), GETDATE(), 2, 2, 375000.00, 71250.00, 5000.00, 441250.00);
SET @IdFac2 = SCOPE_IDENTITY();


INSERT INTO DetalleFacturas (IdFactura, IdProducto, Cantidad, PrecioUnitario, Total)
VALUES (@IdFac1, 2, 1, 220000.00, 220000.00);

INSERT INTO DetalleFacturas (IdFactura, IdProducto, Cantidad, PrecioUnitario, Total)
VALUES (@IdFac2, 1, 3, 55000.00, 165000.00);

INSERT INTO DetalleFacturas (IdFactura, IdProducto, Cantidad, PrecioUnitario, Total)
VALUES (@IdFac2, 3, 2, 180000.00, 360000.00);
GO


INSERT INTO Informes (TipoInforme, Fecha, Detalle, Valor) VALUES
('Ventas', '2026-02-28', 'Venta FAC-001', 261800.00),
('Ventas', '2026-02-28', 'Venta FAC-002', 441250.00);
GO


SELECT 'RolesEmpleados'   AS Tabla, COUNT(*) AS Registros FROM RolesEmpleados  UNION ALL
SELECT 'Categorias',       COUNT(*) FROM Categorias    UNION ALL
SELECT 'Clientes',         COUNT(*) FROM Clientes      UNION ALL
SELECT 'Empleados',        COUNT(*) FROM Empleados     UNION ALL
SELECT 'Productos',        COUNT(*) FROM Productos     UNION ALL
SELECT 'Usuarios',         COUNT(*) FROM Usuarios      UNION ALL
SELECT 'Facturas',         COUNT(*) FROM Facturas      UNION ALL
SELECT 'DetalleFacturas',  COUNT(*) FROM DetalleFacturas UNION ALL
SELECT 'Informes',         COUNT(*) FROM Informes;
GO

