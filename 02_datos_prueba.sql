USE ClinicaDentalDB;
GO

-- 1. Pacientes
INSERT INTO Pacientes (Nombre, Apellido, Telefono, Correo) VALUES
('Ana', 'Gómez', '809-555-0101', 'ana.gomez@ejemplo.com'),
('Carlos', 'Pérez', '809-555-0102', 'carlos.perez@ejemplo.com'),
('María', 'Rodríguez', '829-555-0103', 'maria.rodriguez@ejemplo.com'),
('José', 'Martínez', '849-555-0104', NULL);

-- 2. Profesionales dentales (todos con 30.00% de comisión según la regla documentada)
INSERT INTO Profesionales (Nombre, Apellido, Especialidad, Telefono, PorcentajePago) VALUES
('Luis', 'Mejía', 'Odontología General', '809-555-0201', 30.00),
('Elena', 'Vargas', 'Endodoncia', '809-555-0202', 30.00),
('Marcos', 'Díaz', 'Ortodoncia', '829-555-0203', 30.00);

-- 3. Catálogo de servicios (9 servicios, 1 marcado como no disponible)
INSERT INTO Servicios (Nombre, Precio, Disponible) VALUES
('Consulta y diagnóstico general', 1000.00, 1),
('Limpieza dental (Profilaxis)', 2000.00, 1),
('Extracción dental simple', 3000.00, 1),
('Empaste con resina (Obturación)', 2500.00, 1),
('Radiografía periapical', 800.00, 1),
('Profilaxis infantil con flúor', 1500.00, 1),
('Blanqueamiento dental láser', 8500.00, 1),
('Endodoncia (Tratamiento de canal)', 9000.00, 1),
('Ortodoncia estética invisible', 45000.00, 0);

-- 4. Citas
INSERT INTO Citas (PacienteID, ProfesionalID, FechaHora, Estado, Observaciones) VALUES
(1, 1, '2026-11-10 09:00:00', 'Atendida', 'Limpieza anual y revisión de molar'),
(2, 1, '2026-11-12 10:00:00', 'Cancelada', 'Paciente reprogramó por trabajo'),
-- Misma fecha/hora con Dr. Luis Mejía permitida porque la cita anterior fue Cancelada:
(3, 1, '2026-11-12 10:00:00', 'Programada', 'Primera consulta'),
(2, 2, '2026-11-15 11:00:00', 'Atendida', 'Dolor en premolar superior'),
(4, 3, '2026-11-26 14:00:00', 'Programada', 'Evaluación general');

-- 5. Servicios realizados
INSERT INTO ServiciosRealizados (CitaID, ServicioID, ProfesionalID, FechaRealizacion, Notas) VALUES
-- Cita 1 (Ana Gómez con Dr. Luis Mejía): 2 servicios en una misma cita
(1, 2, 1, '2026-11-10 09:15:00', 'Profilaxis completa sin complicaciones'),
(1, 3, 1, '2026-11-10 09:40:00', 'Extracción de tercer molar inferior'),
-- Cita 4 (Carlos Pérez con Dra. Elena Vargas): 3 servicios (2 facturados, 1 pendiente)
(4, 1, 2, '2026-11-15 11:10:00', 'Diagnóstico inicial'),
(4, 4, 2, '2026-11-15 11:35:00', 'Obturación con resina compuesta'),
(4, 5, 2, '2026-11-15 11:50:00', 'Radiografía de control (pendiente de facturar)');

-- 6. Facturas
INSERT INTO Facturas (PacienteID, FechaEmision, Total) VALUES
(1, '2026-11-10 10:00:00', 5000.00),
(2, '2026-11-15 12:00:00', 3500.00);

-- 7. Detalle de facturas
INSERT INTO DetalleFactura (FacturaID, ServicioRealizadoID, PrecioAplicado) VALUES
-- Factura 1 (Ana Gómez): Limpieza 2000 + Extracción 3000 = 5000
(1, 1, 2000.00),
(1, 2, 3000.00),
-- Factura 2 (Carlos Pérez): Consulta 1000 + Empaste 2500 = 3500
(2, 3, 1000.00),
(2, 4, 2500.00);
GO