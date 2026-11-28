using System.Data;
using Microsoft.Data.SqlClient;

namespace ClinicaDentalApp.Data
{
    public class ClinicaDAL
    {
        // ============================================================
        // 1. PACIENTES
        // ============================================================
        public DataTable ObtenerPacientes()
        {
            const string sql = @"
                SELECT PacienteID,
                       Nombre,
                       Apellido,
                       Nombre + ' ' + Apellido AS NombreCompleto,
                       Telefono,
                       Correo,
                       FechaRegistro
                FROM Pacientes
                ORDER BY Nombre, Apellido;";

            return EjecutarConsulta(sql);
        }

        public int RegistrarPaciente(string nombre, string apellido, string telefono, string? correo)
        {
            const string sql = @"
                INSERT INTO Pacientes (Nombre, Apellido, Telefono, Correo)
                VALUES (@Nombre, @Apellido, @Telefono, @Correo);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre.Trim());
            cmd.Parameters.AddWithValue("@Apellido", apellido.Trim());
            cmd.Parameters.AddWithValue("@Telefono", telefono.Trim());
            cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(correo) ? DBNull.Value : correo.Trim());

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ============================================================
        // 2. PROFESIONALES
        // ============================================================
        public DataTable ObtenerProfesionales(bool soloActivos = false)
        {
            string sql = @"
                SELECT ProfesionalID,
                       Nombre,
                       Apellido,
                       Nombre + ' ' + Apellido AS NombreCompleto,
                       Especialidad,
                       Telefono,
                       PorcentajePago,
                       Activo
                FROM Profesionales " +
                (soloActivos ? "WHERE Activo = 1 " : "") +
                "ORDER BY Nombre, Apellido;";

            return EjecutarConsulta(sql);
        }

        public int RegistrarProfesional(string nombre, string apellido, string especialidad, string telefono, decimal porcentajePago = 30.00m)
        {
            const string sql = @"
                INSERT INTO Profesionales (Nombre, Apellido, Especialidad, Telefono, PorcentajePago)
                VALUES (@Nombre, @Apellido, @Especialidad, @Telefono, @PorcentajePago);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre.Trim());
            cmd.Parameters.AddWithValue("@Apellido", apellido.Trim());
            cmd.Parameters.AddWithValue("@Especialidad", especialidad.Trim());
            cmd.Parameters.AddWithValue("@Telefono", telefono.Trim());
            cmd.Parameters.AddWithValue("@PorcentajePago", porcentajePago);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ============================================================
        // 3. CATÁLOGO DE SERVICIOS
        // ============================================================
        public DataTable ObtenerCatalogoServicios(bool soloDisponibles = false)
        {
            string sql = @"
                SELECT ServicioID,
                       Nombre,
                       Precio,
                       CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'No disponible' END AS Estado,
                       Disponible
                FROM Servicios " +
                (soloDisponibles ? "WHERE Disponible = 1 " : "") +
                "ORDER BY Disponible DESC, Nombre ASC;";

            return EjecutarConsulta(sql);
        }

        public int RegistrarServicio(string nombre, decimal precio, bool disponible)
        {
            const string sql = @"
                INSERT INTO Servicios (Nombre, Precio, Disponible)
                VALUES (@Nombre, @Precio, @Disponible);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre.Trim());
            cmd.Parameters.AddWithValue("@Precio", precio);
            cmd.Parameters.AddWithValue("@Disponible", disponible);

            try
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new InvalidOperationException("Ya existe un servicio con ese nombre en el catálogo.", ex);
            }
        }

        // ============================================================
        // 4. CITAS
        // ============================================================
        public DataTable ObtenerCitas(int? profesionalId = null, bool excluirCanceladas = false)
        {
            var condiciones = new List<string>();
            if (profesionalId.HasValue)
                condiciones.Add("c.ProfesionalID = @ProfesionalID");
            if (excluirCanceladas)
                condiciones.Add("c.Estado <> 'Cancelada'");

            string whereClause = condiciones.Count > 0
                ? "WHERE " + string.Join(" AND ", condiciones) + " "
                : "";

            string sql = @"
                SELECT c.CitaID,
                       CONCAT('#', c.CitaID, ' - ', FORMAT(c.FechaHora, 'yyyy-MM-dd HH:mm'), ' - ', p.Nombre, ' ', p.Apellido) AS DescripcionCita,
                       c.FechaHora,
                       p.Nombre + ' ' + p.Apellido AS Paciente,
                       pr.Nombre + ' ' + pr.Apellido AS Profesional,
                       c.Estado,
                       c.Observaciones
                FROM Citas c
                INNER JOIN Pacientes p ON c.PacienteID = p.PacienteID
                INNER JOIN Profesionales pr ON c.ProfesionalID = pr.ProfesionalID " +
                whereClause +
                "ORDER BY c.FechaHora DESC;";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            if (profesionalId.HasValue)
                cmd.Parameters.AddWithValue("@ProfesionalID", profesionalId.Value);

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        public int CrearCita(int pacienteId, int profesionalId, DateTime fechaHora, string? observaciones)
        {
            // Normaliza al minuto exacto para coincidir con el selector HH:mm y validar duplicados
            var fechaNormalizada = new DateTime(fechaHora.Year, fechaHora.Month, fechaHora.Day, fechaHora.Hour, fechaHora.Minute, 0);

            const string sql = @"
                INSERT INTO Citas (PacienteID, ProfesionalID, FechaHora, Estado, Observaciones)
                VALUES (@PacienteID, @ProfesionalID, @FechaHora, 'Programada', @Observaciones);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PacienteID", pacienteId);
            cmd.Parameters.AddWithValue("@ProfesionalID", profesionalId);
            cmd.Parameters.AddWithValue("@FechaHora", fechaNormalizada);
            cmd.Parameters.AddWithValue("@Observaciones", string.IsNullOrWhiteSpace(observaciones) ? DBNull.Value : observaciones.Trim());

            try
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException(
                    "El profesional ya tiene una cita activa programada en esa misma fecha y hora.", ex);
            }
        }

        public void ActualizarEstadoCita(int citaId, string nuevoEstado)
        {
            const string sql = "UPDATE Citas SET Estado = @Estado WHERE CitaID = @CitaID;";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
            cmd.Parameters.AddWithValue("@CitaID", citaId);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException(
                    "No se puede reactivar la cita porque el profesional ya tiene otra cita activa en ese horario.", ex);
            }
        }

        // ============================================================
        // 5. SERVICIOS REALIZADOS
        // ============================================================
        public DataTable ObtenerServiciosRealizados(int? citaId = null)
        {
            string sql = @"
                SELECT sr.ServicioRealizadoID,
                       sr.CitaID,
                       sr.FechaRealizacion,
                       p.Nombre + ' ' + p.Apellido AS Paciente,
                       s.Nombre AS Servicio,
                       s.Precio AS PrecioCatalogo,
                       pr.Nombre + ' ' + pr.Apellido AS Profesional,
                       CASE WHEN df.DetalleFacturaID IS NULL THEN 'Pendiente' ELSE 'Facturado' END AS EstadoFactura,
                       sr.Notas
                FROM ServiciosRealizados sr
                INNER JOIN Citas c ON sr.CitaID = c.CitaID
                INNER JOIN Pacientes p ON c.PacienteID = p.PacienteID
                INNER JOIN Servicios s ON sr.ServicioID = s.ServicioID
                INNER JOIN Profesionales pr ON sr.ProfesionalID = pr.ProfesionalID
                LEFT JOIN DetalleFactura df ON sr.ServicioRealizadoID = df.ServicioRealizadoID " +
                (citaId.HasValue ? "WHERE sr.CitaID = @CitaID " : "") +
                "ORDER BY sr.FechaRealizacion DESC;";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            if (citaId.HasValue)
                cmd.Parameters.AddWithValue("@CitaID", citaId.Value);

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        public int RegistrarServicioRealizado(int citaId, int servicioId, int profesionalId, DateTime fechaRealizacion, string? notas)
        {
            var fechaNormalizada = new DateTime(
                fechaRealizacion.Year, fechaRealizacion.Month, fechaRealizacion.Day,
                fechaRealizacion.Hour, fechaRealizacion.Minute, fechaRealizacion.Second);

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                const string sqlEstado = "SELECT Estado FROM Citas WHERE CitaID = @CitaID;";
                string? estadoActual;
                using (var cmdEst = new SqlCommand(sqlEstado, conn, tx))
                {
                    cmdEst.Parameters.AddWithValue("@CitaID", citaId);
                    object? res = cmdEst.ExecuteScalar();
                    if (res == null || res == DBNull.Value)
                        throw new InvalidOperationException($"No se encontró la cita #{citaId}.");
                    estadoActual = res.ToString();
                }

                if (string.Equals(estadoActual, "Cancelada", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("No se pueden registrar servicios realizados en una cita cancelada.");

                const string sqlInsert = @"
                    INSERT INTO ServiciosRealizados (CitaID, ServicioID, ProfesionalID, FechaRealizacion, Notas)
                    VALUES (@CitaID, @ServicioID, @ProfesionalID, @FechaRealizacion, @Notas);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int servicioRealizadoId;
                using (var cmdIns = new SqlCommand(sqlInsert, conn, tx))
                {
                    cmdIns.Parameters.AddWithValue("@CitaID", citaId);
                    cmdIns.Parameters.AddWithValue("@ServicioID", servicioId);
                    cmdIns.Parameters.AddWithValue("@ProfesionalID", profesionalId);
                    cmdIns.Parameters.AddWithValue("@FechaRealizacion", fechaNormalizada);
                    cmdIns.Parameters.AddWithValue("@Notas", string.IsNullOrWhiteSpace(notas) ? DBNull.Value : notas.Trim());
                    servicioRealizadoId = Convert.ToInt32(cmdIns.ExecuteScalar());
                }

                if (!string.Equals(estadoActual, "Atendida", StringComparison.OrdinalIgnoreCase))
                {
                    const string sqlAtendida = "UPDATE Citas SET Estado = 'Atendida' WHERE CitaID = @CitaID;";
                    using var cmdUpd = new SqlCommand(sqlAtendida, conn, tx);
                    cmdUpd.Parameters.AddWithValue("@CitaID", citaId);
                    cmdUpd.ExecuteNonQuery();
                }

                tx.Commit();
                return servicioRealizadoId;
            }
            catch
            {
                IntentarRollback(tx);
                throw;
            }
        }

        public DataTable ObtenerServiciosPendientesDeFacturar(int pacienteId)
        {
            const string sql = @"
                SELECT sr.ServicioRealizadoID,
                       sr.FechaRealizacion,
                       s.Nombre AS Servicio,
                       s.Precio AS PrecioActual,
                       pr.Nombre + ' ' + pr.Apellido AS Profesional
                FROM ServiciosRealizados sr
                INNER JOIN Citas c ON sr.CitaID = c.CitaID
                INNER JOIN Servicios s ON sr.ServicioID = s.ServicioID
                INNER JOIN Profesionales pr ON sr.ProfesionalID = pr.ProfesionalID
                LEFT JOIN DetalleFactura df ON sr.ServicioRealizadoID = df.ServicioRealizadoID
                WHERE c.PacienteID = @PacienteID
                  AND df.DetalleFacturaID IS NULL
                ORDER BY sr.FechaRealizacion ASC;";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PacienteID", pacienteId);

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        // ============================================================
        // 6. FACTURACIÓN
        // ============================================================
        public int EmitirFactura(int pacienteId, List<int> serviciosRealizadosIds)
        {
            if (serviciosRealizadosIds == null || serviciosRealizadosIds.Count == 0)
                throw new InvalidOperationException("Debe seleccionar al menos un servicio realizado para facturar.");

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                const string sqlFactura = @"
                    INSERT INTO Facturas (PacienteID, FechaEmision, Total)
                    VALUES (@PacienteID, GETDATE(), 0.00);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int facturaId;
                using (var cmdFac = new SqlCommand(sqlFactura, conn, tx))
                {
                    cmdFac.Parameters.AddWithValue("@PacienteID", pacienteId);
                    facturaId = Convert.ToInt32(cmdFac.ExecuteScalar());
                }

                decimal totalFactura = 0m;

                foreach (int srId in serviciosRealizadosIds)
                {
                    const string sqlPrecio = @"
                        SELECT s.Precio
                        FROM ServiciosRealizados sr
                        INNER JOIN Citas c ON sr.CitaID = c.CitaID
                        INNER JOIN Servicios s ON sr.ServicioID = s.ServicioID
                        WHERE sr.ServicioRealizadoID = @SRID
                          AND c.PacienteID = @PacienteID;";

                    decimal precioActual;
                    using (var cmdPrecio = new SqlCommand(sqlPrecio, conn, tx))
                    {
                        cmdPrecio.Parameters.AddWithValue("@SRID", srId);
                        cmdPrecio.Parameters.AddWithValue("@PacienteID", pacienteId);
                        object? res = cmdPrecio.ExecuteScalar();
                        if (res == null || res == DBNull.Value)
                            throw new InvalidOperationException(
                                $"El servicio realizado #{srId} no existe o no pertenece al paciente seleccionado.");
                        precioActual = Convert.ToDecimal(res);
                    }

                    const string sqlDetalle = @"
                        INSERT INTO DetalleFactura (FacturaID, ServicioRealizadoID, PrecioAplicado)
                        VALUES (@FacturaID, @SRID, @PrecioAplicado);";

                    using (var cmdDet = new SqlCommand(sqlDetalle, conn, tx))
                    {
                        cmdDet.Parameters.AddWithValue("@FacturaID", facturaId);
                        cmdDet.Parameters.AddWithValue("@SRID", srId);
                        cmdDet.Parameters.AddWithValue("@PrecioAplicado", precioActual);
                        cmdDet.ExecuteNonQuery();
                    }

                    totalFactura += precioActual;
                }

                const string sqlUpdateTotal = "UPDATE Facturas SET Total = @Total WHERE FacturaID = @FacturaID;";
                using (var cmdTot = new SqlCommand(sqlUpdateTotal, conn, tx))
                {
                    cmdTot.Parameters.AddWithValue("@Total", totalFactura);
                    cmdTot.Parameters.AddWithValue("@FacturaID", facturaId);
                    cmdTot.ExecuteNonQuery();
                }

                tx.Commit();
                return facturaId;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                IntentarRollback(tx);
                throw new InvalidOperationException(
                    "Uno de los servicios seleccionados ya fue facturado anteriormente. No se permite doble facturación.", ex);
            }
            catch
            {
                IntentarRollback(tx);
                throw;
            }
        }

        public DataTable ObtenerFacturas()
        {
            const string sql = @"
                SELECT f.FacturaID,
                       f.FechaEmision,
                       p.Nombre + ' ' + p.Apellido AS Paciente,
                       f.Total
                FROM Facturas f
                INNER JOIN Pacientes p ON f.PacienteID = p.PacienteID
                ORDER BY f.FechaEmision DESC;";

            return EjecutarConsulta(sql);
        }

        public DataTable ObtenerDetalleFactura(int facturaId)
        {
            const string sql = @"
                SELECT df.DetalleFacturaID,
                       s.Nombre AS Servicio,
                       pr.Nombre + ' ' + pr.Apellido AS Profesional,
                       sr.FechaRealizacion,
                       df.PrecioAplicado
                FROM DetalleFactura df
                INNER JOIN ServiciosRealizados sr ON df.ServicioRealizadoID = sr.ServicioRealizadoID
                INNER JOIN Servicios s ON sr.ServicioID = s.ServicioID
                INNER JOIN Profesionales pr ON sr.ProfesionalID = pr.ProfesionalID
                WHERE df.FacturaID = @FacturaID;";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FacturaID", facturaId);

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        // ============================================================
        // 7. PAGOS A PROFESIONALES
        // ============================================================
        public DataTable ConsultarPagosProfesional(int profesionalId, DateTime desde, DateTime hasta, out decimal totalPagar)
        {
            if (desde.Date > hasta.Date)
                throw new InvalidOperationException("La fecha inicial ('Desde') no puede ser mayor que la fecha final ('Hasta').");

            const string sql = @"
                SELECT sr.FechaRealizacion,
                       s.Nombre AS Servicio,
                       df.PrecioAplicado AS PrecioFacturado,
                       pr.PorcentajePago,
                       CAST(df.PrecioAplicado * (pr.PorcentajePago / 100.0) AS DECIMAL(10,2)) AS MontoAPagar
                FROM ServiciosRealizados sr
                INNER JOIN DetalleFactura df ON sr.ServicioRealizadoID = df.ServicioRealizadoID
                INNER JOIN Servicios s ON sr.ServicioID = s.ServicioID
                INNER JOIN Profesionales pr ON sr.ProfesionalID = pr.ProfesionalID
                WHERE sr.ProfesionalID = @ProfesionalID
                  AND sr.FechaRealizacion >= @Desde
                  AND sr.FechaRealizacion < @HastaExclusivo
                ORDER BY sr.FechaRealizacion ASC;";

            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ProfesionalID", profesionalId);
            cmd.Parameters.AddWithValue("@Desde", desde.Date);
            cmd.Parameters.AddWithValue("@HastaExclusivo", hasta.Date.AddDays(1));

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            totalPagar = 0m;
            foreach (DataRow row in dt.Rows)
                totalPagar += Convert.ToDecimal(row["MontoAPagar"]);

            return dt;
        }

        // ============================================================
        // HELPERS PRIVADOS
        // ============================================================
        private static void IntentarRollback(SqlTransaction tx)
        {
            try { tx.Rollback(); } catch { /* La conexión o transacción ya no está activa */ }
        }

        private static DataTable EjecutarConsulta(string sql)
        {
            using var conn = ConexionDB.ObtenerConexion();
            using var cmd = new SqlCommand(sql, conn);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
    }
}