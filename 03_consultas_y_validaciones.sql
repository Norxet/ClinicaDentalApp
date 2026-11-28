USE ClinicaDentalDB;
GO

-- ============================================================================
-- CONSULTA 1: Catálogo de servicios
-- ============================================================================
SELECT 
    ServicioID,
    Nombre AS Servicio,
    Precio AS PrecioRD,
    CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'No disponible' END AS Estado
FROM Servicios
ORDER BY Disponible DESC, Nombre ASC;

-- ============================================================================
-- CONSULTA 2: Agenda por profesional
-- ============================================================================
DECLARE @ProfesionalAgendaID INT = 1; -- Dr. Luis Mejía

SELECT 
    c.CitaID,
    pr.Nombre + ' ' + pr.Apellido AS Profesional,
    c.FechaHora,
    p.Nombre + ' ' + p.Apellido AS Paciente,
    c.Estado,
    c.Observaciones
FROM Citas c
INNER JOIN Profesionales pr ON c.ProfesionalID = pr.ProfesionalID
INNER JOIN Pacientes p ON c.PacienteID = p.PacienteID
WHERE c.ProfesionalID = @ProfesionalAgendaID
ORDER BY c.FechaHora ASC;

-- ============================================================================
-- CONSULTA 3: Detalle de una factura
-- ============================================================================
DECLARE @FacturaConsultaID INT = 1; -- Factura de Ana Gómez

SELECT 
    f.FacturaID,
    f.FechaEmision,
    p.Nombre + ' ' + p.Apellido AS Paciente,
    s.Nombre AS Servicio,
    pr.Nombre + ' ' + pr.Apellido AS Profesional,
    df.PrecioAplicado,
    f.Total AS TotalFactura
FROM Facturas f
INNER JOIN Pacientes p ON f.PacienteID = p.PacienteID
INNER JOIN DetalleFactura df ON f.FacturaID = df.FacturaID
INNER JOIN ServiciosRealizados sr ON df.ServicioRealizadoID = sr.ServicioRealizadoID
INNER JOIN Servicios s ON sr.ServicioID = s.ServicioID
INNER JOIN Profesionales pr ON sr.ProfesionalID = pr.ProfesionalID
WHERE f.FacturaID = @FacturaConsultaID;

-- ============================================================================
-- CONSULTA 4: Pagos a profesionales por rango de fechas (Detalle + Total)
-- Regla: 30% del precio facturado sobre servicios ya facturados en el período
-- ============================================================================
DECLARE @ProfesionalPagoID INT = 1; -- Dr. Luis Mejía
DECLARE @FechaInicio DATETIME2(0) = '2026-11-01 00:00:00';
DECLARE @FechaFin    DATETIME2(0) = '2026-11-30 23:59:59';

-- 4A. Desglose por servicio (debe mostrar RD$600.00 y RD$900.00)
SELECT 
    pr.Nombre + ' ' + pr.Apellido AS Profesional,
    sr.FechaRealizacion,
    s.Nombre AS Servicio,
    df.PrecioAplicado AS PrecioFacturado,
    pr.PorcentajePago,
    CAST(df.PrecioAplicado * (pr.PorcentajePago / 100.0) AS DECIMAL(10,2)) AS MontoAPagar
FROM ServiciosRealizados sr
INNER JOIN DetalleFactura df ON sr.ServicioRealizadoID = df.ServicioRealizadoID
INNER JOIN Servicios s ON sr.ServicioID = s.ServicioID
INNER JOIN Profesionales pr ON sr.ProfesionalID = pr.ProfesionalID
WHERE sr.ProfesionalID = @ProfesionalPagoID
  AND sr.FechaRealizacion BETWEEN @FechaInicio AND @FechaFin
ORDER BY sr.FechaRealizacion ASC;

-- 4B. Total a pagar en el período (debe mostrar RD$1500.00)
SELECT 
    pr.Nombre + ' ' + pr.Apellido AS Profesional,
    COUNT(sr.ServicioRealizadoID) AS CantidadServicios,
    SUM(df.PrecioAplicado) AS TotalFacturado,
    CAST(SUM(df.PrecioAplicado * (pr.PorcentajePago / 100.0)) AS DECIMAL(10,2)) AS TotalAPagar
FROM ServiciosRealizados sr
INNER JOIN DetalleFactura df ON sr.ServicioRealizadoID = df.ServicioRealizadoID
INNER JOIN Profesionales pr ON sr.ProfesionalID = pr.ProfesionalID
WHERE sr.ProfesionalID = @ProfesionalPagoID
  AND sr.FechaRealizacion BETWEEN @FechaInicio AND @FechaFin
GROUP BY pr.Nombre, pr.Apellido;

-- ============================================================================
-- PRUEBAS DE INTEGRIDAD (Deben ser rechazadas automáticamente por SQL Server)
-- ============================================================================

-- Prueba A: Intentar agendar una cita duplicada activa para Dr. Luis Mejía el 2026-11-12 10:00:00
BEGIN TRY
    INSERT INTO Citas (PacienteID, ProfesionalID, FechaHora, Estado)
    VALUES (4, 1, '2026-11-12 10:00:00', 'Programada');
END TRY
BEGIN CATCH
    SELECT 
        'Prueba A (Cita duplicada)' AS Validacion,
        ERROR_NUMBER() AS CodigoError,
        ERROR_MESSAGE() AS MensajeSQL;
END CATCH;

-- Prueba B: Intentar facturar por segunda vez el ServicioRealizadoID = 1
BEGIN TRY
    INSERT INTO DetalleFactura (FacturaID, ServicioRealizadoID, PrecioAplicado)
    VALUES (2, 1, 2000.00);
END TRY
BEGIN CATCH
    SELECT 
        'Prueba B (Doble facturación)' AS Validacion,
        ERROR_NUMBER() AS CodigoError,
        ERROR_MESSAGE() AS MensajeSQL;
END CATCH;
GO