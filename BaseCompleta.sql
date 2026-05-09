IF DB_ID('SalesAgencia') IS NULL
CREATE DATABASE SalesAgencia;
GO

USE SalesAgencia;
GO

DROP TABLE IF EXISTS DetalleVentas;
DROP TABLE IF EXISTS Ventas;
DROP TABLE IF EXISTS Productos;
DROP TABLE IF EXISTS Categorias;
DROP TABLE IF EXISTS DireccionesProveedor;
DROP TABLE IF EXISTS Proveedores;
DROP TABLE IF EXISTS DireccionesCliente;
DROP TABLE IF EXISTS TelefonosCliente;
DROP TABLE IF EXISTS Clientes;
DROP TABLE IF EXISTS Usuarios;
GO

CREATE TABLE Usuarios
(
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
    Contrasena VARCHAR(50) NOT NULL
);

CREATE TABLE Clientes
(
    NitCliente VARCHAR(20) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Apellidos VARCHAR(50) NOT NULL
);

CREATE TABLE TelefonosCliente
(
    IdTelefono INT IDENTITY(1,1) PRIMARY KEY,
    NitCliente VARCHAR(20) NOT NULL,
    Numero VARCHAR(20) NOT NULL,
    FOREIGN KEY (NitCliente) REFERENCES Clientes(NitCliente)
);

CREATE TABLE DireccionesCliente
(
    IdDireccion INT IDENTITY(1,1) PRIMARY KEY,
    NitCliente VARCHAR(20) NOT NULL,
    Calle VARCHAR(100) NOT NULL,
    Numero VARCHAR(20) NOT NULL,
    Comuna VARCHAR(50) NOT NULL,
    Ciudad VARCHAR(50) NOT NULL,
    FOREIGN KEY (NitCliente) REFERENCES Clientes(NitCliente)
);

CREATE TABLE Proveedores
(
    NitProveedor VARCHAR(20) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Apellidos VARCHAR(50) NOT NULL,
    Telefono VARCHAR(20) NOT NULL,
    PaginaWeb VARCHAR(100)
);

CREATE TABLE DireccionesProveedor
(
    IdDireccion INT IDENTITY(1,1) PRIMARY KEY,
    NitProveedor VARCHAR(20) NOT NULL,
    Calle VARCHAR(100) NOT NULL,
    Numero VARCHAR(20) NOT NULL,
    Comuna VARCHAR(50) NOT NULL,
    Ciudad VARCHAR(50) NOT NULL,
    FOREIGN KEY (NitProveedor) REFERENCES Proveedores(NitProveedor)
);

CREATE TABLE Categorias
(
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Descripcion VARCHAR(150) NOT NULL
);

CREATE TABLE Productos
(
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    IdCategoria INT NOT NULL,
    NitProveedor VARCHAR(20) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria),
    FOREIGN KEY (NitProveedor) REFERENCES Proveedores(NitProveedor)
);

CREATE TABLE Ventas
(
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,
    NitCliente VARCHAR(20) NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    Descuento DECIMAL(10,2) NOT NULL DEFAULT 0,
    MontoFinal DECIMAL(10,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (NitCliente) REFERENCES Clientes(NitCliente)
);

CREATE TABLE DetalleVentas
(
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta INT NOT NULL,
    IdProducto INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Cantidad INT NOT NULL,
    Total AS (Precio * Cantidad) PERSISTED,
    FOREIGN KEY (IdVenta) REFERENCES Ventas(IdVenta),
    FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
);

INSERT INTO Usuarios (NombreUsuario, Contrasena)
VALUES 
('admin', '123'),
('JUAN PEREZ', '321');
GO

SELECT * FROM Usuarios;


USE SalesAgencia;
GO

SELECT * FROM Ventas;
SELECT * FROM DetalleVentas;
SELECT * FROM Productos;

SELECT 
    v.IdVenta,
    v.Fecha,
    c.Nombre + ' ' + c.Apellidos AS Cliente,
    v.Descuento,
    v.MontoFinal
FROM Ventas v
INNER JOIN Clientes c ON v.NitCliente = c.NitCliente
ORDER BY v.IdVenta DESC;

SELECT 
    dv.IdDetalle,
    dv.IdVenta,
    p.Nombre AS Producto,
    dv.Precio,
    dv.Cantidad,
    dv.Total
FROM DetalleVentas dv
INNER JOIN Productos p ON dv.IdProducto = p.IdProducto;