CREATE DATABASE ClinicaDentalDB;
GO

USE ClinicaDentalDB;
GO

-- 1. Pacientes
CREATE TABLE Pacientes (
    PacienteID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL,
    Apellido NVARCHAR(80) NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Correo NVARCHAR(120) NULL,
    FechaRegistro DATETIME2(0) NOT NULL DEFAULT GETDATE()
);

-- 2. Profesionales dentales
CREATE TABLE Profesionales (
    ProfesionalID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL,
    Apellido NVARCHAR(80) NOT NULL,
    Especialidad NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    PorcentajePago DECIMAL(5,2) NOT NULL DEFAULT 30.00,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Profesionales_Porcentaje CHECK (PorcentajePago > 0 AND PorcentajePago <= 100)
);

-- 3. Catálogo de servicios
CREATE TABLE Servicios (
    ServicioID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Disponible BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_Servicios_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_Servicios_Precio CHECK (Precio > 0)
);

-- 4. Citas
CREATE TABLE Citas (
    CitaID INT IDENTITY(1,1) PRIMARY KEY,
    PacienteID INT NOT NULL,
    ProfesionalID INT NOT NULL,
    FechaHora DATETIME2(0) NOT NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'Programada',
    Observaciones NVARCHAR(250) NULL,
    CONSTRAINT FK_Citas_Pacientes FOREIGN KEY (PacienteID) REFERENCES Pacientes(PacienteID),
    CONSTRAINT FK_Citas_Profesionales FOREIGN KEY (ProfesionalID) REFERENCES Profesionales(ProfesionalID),
    CONSTRAINT CK_Citas_Estado CHECK (Estado IN ('Programada', 'Atendida', 'Cancelada'))
);

-- Regla de negocio: impide que un profesional tenga dos citas activas a la misma fecha y hora
CREATE UNIQUE INDEX UX_Citas_Profesional_FechaHora_Activa
ON Citas (ProfesionalID, FechaHora)
WHERE Estado <> 'Cancelada';

-- 5. Servicios realizados
CREATE TABLE ServiciosRealizados (
    ServicioRealizadoID INT IDENTITY(1,1) PRIMARY KEY,
    CitaID INT NOT NULL,
    ServicioID INT NOT NULL,
    ProfesionalID INT NOT NULL,
    FechaRealizacion DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    Notas NVARCHAR(250) NULL,
    CONSTRAINT FK_ServReal_Citas FOREIGN KEY (CitaID) REFERENCES Citas(CitaID),
    CONSTRAINT FK_ServReal_Servicios FOREIGN KEY (ServicioID) REFERENCES Servicios(ServicioID),
    CONSTRAINT FK_ServReal_Profesionales FOREIGN KEY (ProfesionalID) REFERENCES Profesionales(ProfesionalID)
);

-- 6. Facturas
CREATE TABLE Facturas (
    FacturaID INT IDENTITY(1,1) PRIMARY KEY,
    PacienteID INT NOT NULL,
    FechaEmision DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    Total DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT FK_Facturas_Pacientes FOREIGN KEY (PacienteID) REFERENCES Pacientes(PacienteID),
    CONSTRAINT CK_Facturas_Total CHECK (Total >= 0)
);

-- 7. Detalle de factura
CREATE TABLE DetalleFactura (
    DetalleFacturaID INT IDENTITY(1,1) PRIMARY KEY,
    FacturaID INT NOT NULL,
    ServicioRealizadoID INT NOT NULL,
    PrecioAplicado DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_DetFact_Facturas FOREIGN KEY (FacturaID) REFERENCES Facturas(FacturaID),
    CONSTRAINT FK_DetFact_ServReal FOREIGN KEY (ServicioRealizadoID) REFERENCES ServiciosRealizados(ServicioRealizadoID),
    -- Regla de negocio: impide que un mismo servicio realizado se facture dos veces
    CONSTRAINT UQ_DetalleFactura_ServicioRealizado UNIQUE (ServicioRealizadoID),
    CONSTRAINT CK_DetFact_Precio CHECK (PrecioAplicado > 0)
);
GO