# Sistema de Gestión — Clínica Dental (`ClinicaDentalApp`)

Aplicación de escritorio desarrollada en **C# Windows Forms (.NET 10.0)** conectada a **Microsoft SQL Server** mediante **ADO.NET (`Microsoft.Data.SqlClient`)** para administrar pacientes, profesionales dentales, catálogo de servicios, citas, procedimientos realizados, facturación y liquidación de pagos a profesionales.

---

## Tabla de Contenidos

- [Características Principales](#características-principales)
- [Reglas de Negocio e Integridad](#reglas-de-negocio-e-integridad)
- [Modelo de Base de Datos (3FN)](#modelo-de-base-de-datos-3fn)
- [Tecnologías Utilizadas](#tecnologías-utilizadas)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Requisitos Previos y Configuración](#requisitos-previos-y-configuración)
- [Capturas de Pantalla](#capturas-de-pantalla)
- [Alcance Futuro](#alcance-futuro)
- [Autor](#autor)

---

## Características Principales

La interfaz principal (`MainForm`) está organizada en **6 módulos**:

1. **Pacientes y Profesionales**
   - Registro y consulta de pacientes (nombre, apellido, teléfono, correo y fecha de registro).
   - Registro y consulta de profesionales dentales (nombre, apellido, especialidad, teléfono, porcentaje interno de pago y estado activo).
2. **Catálogo de Servicios**
   - Registro y consulta de procedimientos odontológicos con precio en pesos dominicanos (**RD$**) y disponibilidad.
   - Soporte de baja lógica (`Disponible = 0`) sin afectar registros históricos.
3. **Citas**
   - Agendamiento de citas por paciente, profesional, fecha y hora exacta (`yyyy-MM-dd HH:mm`) y observaciones.
   - Consulta de agenda general o filtrada por profesional.
   - Actualización de estado (`Programada`, `Atendida`, `Cancelada`).
4. **Servicios Realizados**
   - Registro de uno o varios procedimientos dentro de una misma cita activa.
   - Actualización automática del estado de la cita a `Atendida` dentro de una transacción atómica.
   - Visualización del estado de facturación (`Pendiente` / `Facturado`) por procedimiento.
5. **Facturación**
   - Consulta de servicios realizados pendientes de facturar por paciente.
   - Selección múltiple (`Ctrl + clic`) para emitir una factura en transacción atómica, congelando el precio vigente (`PrecioAplicado`).
   - Consulta de facturas emitidas y desglose detallado de cada factura.
6. **Pagos a Profesionales**
   - Liquidación por profesional y rango de fechas (`Desde` – `Hasta`) considerando únicamente servicios realizados que ya hayan sido facturados.
   - Cálculo automático por servicio y total acumulado del período en **RD$**:
     ```text
     Monto a pagar = PrecioAplicado * (PorcentajePago / 100.0)
     ```

---

## Reglas de Negocio e Integridad

Todas las reglas críticas están respaldadas tanto en el motor de **SQL Server** como en la capa de acceso a datos (`ClinicaDAL.cs`) con consultas parametrizadas y transacciones ACID:

- **Unicidad de horario por profesional:** Índice único filtrado `UX_Citas_Profesional_FechaHora_Activa` sobre `(ProfesionalID, FechaHora)` donde `Estado <> 'Cancelada'`. Si una cita se cancela, el horario se libera automáticamente (rechaza duplicados con error SQL `2601`).
- **Múltiples servicios por cita:** Se pueden registrar varios procedimientos en una cita activa, bloqueando registros sobre citas canceladas.
- **Cero doble facturación:** Restricción `UQ_DetalleFactura_ServicioRealizado` (`UNIQUE` en `DetalleFactura.ServicioRealizadoID`) y validación de pertenencia al paciente (rechaza refacturación con error SQL `2627`).
- **Inmutabilidad de precios:** `DetalleFactura.PrecioAplicado` preserva el precio cobrado al momento de emitir la factura aunque el catálogo cambie después.
- **Privacidad de comisiones:** El porcentaje de pago del profesional (`30.00%` por defecto, configurable) es interno y no se expone en las facturas del paciente.
- **Validaciones `CHECK`:** Precios mayores a `0`, porcentajes en `(0, 100]`, totales `>= 0` y estados válidos de cita.

---

## Modelo de Base de Datos (3FN)

La base de datos `ClinicaDentalDB` está normalizada en **Tercera Forma Normal (3FN)** con **7 tablas**:

| Tabla | Clave Primaria | Propósito |
| :--- | :--- | :--- |
| `Pacientes` | `PacienteID` | Datos personales y de contacto de los pacientes. |
| `Profesionales` | `ProfesionalID` | Especialistas dentales, porcentaje interno de pago y estado activo. |
| `Servicios` | `ServicioID` | Catálogo oficial de procedimientos con nombre único, precio en RD$ y disponibilidad. |
| `Citas` | `CitaID` | Agenda de citas entre pacientes y profesionales con control de horario único activo. |
| `ServiciosRealizados` | `ServicioRealizadoID` | Procedimientos clínicos ejecutados en cada cita y profesional responsable. |
| `Facturas` | `FacturaID` | Cabecera de facturas emitidas a pacientes y monto total. |
| `DetalleFactura` | `DetalleFacturaID` | Líneas de factura con relación `1 : 0..1` hacia `ServiciosRealizados` y precio histórico. |

### Diagrama Entidad-Relación

![Diagrama Entidad-Relación](Gesti%C3%B3n%20Cl%C3%ADnica%20y%20Facturaci%C3%B3n%20Model.png)

---

## Tecnologías Utilizadas

- **Lenguaje y UI:** C# / Windows Forms (`.NET 10.0`, `net10.0-windows`)
- **Base de Datos:** Microsoft SQL Server (SQL Server Express / SSMS 22)
- **Controlador ADO.NET:** `Microsoft.Data.SqlClient` (`7.1.2`)
- **Configuración:** `Microsoft.Extensions.Configuration.Json` (`11.0.0`)

---

## Estructura del Proyecto

```text
ClinicaDentalApp/
├── ClinicaDentalApp.slnx
├── ClinicaDental1.sql
├── Gestión Clínica y Facturación Model.png
├── Informe Técnico - Sistema de Gestión para una Clínica Dental.docx
├── sql/
│   ├── 01_estructura_bd.sql              # Creación de ClinicaDentalDB, 7 tablas y restricciones
│   ├── 02_datos_prueba.sql               # Carga inicial de pacientes, profesionales, servicios, citas y facturas
│   └── 03_consultas_y_validaciones.sql   # Consultas obligatorias y pruebas de integridad (errores 2601 y 2627)
└── ClinicaDentalApp/
    ├── ClinicaDentalApp.csproj
    ├── Program.cs
    ├── appsettings.json
    ├── Data/
    │   ├── ConexionDB.cs        # Lectura de appsettings.json y fábrica de SqlConnection
    │   └── ClinicaDAL.cs        # Consultas parametrizadas, transacciones y control de errores SQL
    └── Forms/
        └── Mainform.cs          # Interfaz WinForms de 6 pestañas
```

---

## Requisitos Previos y Configuración

### Requisitos
- Windows 10/11
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server (por defecto configurado para `.\SQLEXPRESS`)

### 1. Clonar el repositorio

```bash
git clone https://github.com/Norxet/ClinicaDentalApp.git
cd ClinicaDentalApp
```

### 2. Crear y poblar la base de datos

Ejecuta los scripts en **SQL Server Management Studio (SSMS)** en el siguiente orden:

1. [`sql/01_estructura_bd.sql`](sql/01_estructura_bd.sql) — Crea la base de datos `ClinicaDentalDB`, las 7 tablas, llaves foráneas, `CHECK`, `UNIQUE` y el índice único filtrado de citas.
2. [`sql/02_datos_prueba.sql`](sql/02_datos_prueba.sql) — Inserta datos ficticios de prueba (pacientes, profesionales, catálogo de 9 servicios, citas, procedimientos y facturas).
3. [`sql/03_consultas_y_validaciones.sql`](sql/03_consultas_y_validaciones.sql) *(opcional)* — Ejecuta las 4 consultas principales y las pruebas de integridad (cita duplicada y doble facturación).

### 3. Configurar la conexión a SQL Server

Edita [`ClinicaDentalApp/appsettings.json`](ClinicaDentalApp/appsettings.json) si tu instancia de SQL Server tiene un nombre diferente:

```json
{
  "ConnectionStrings": {
    "ClinicaDentalDB": "Server=.\\SQLEXPRESS;Database=ClinicaDentalDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 4. Ejecutar la aplicación

Desde la terminal:

```bash
dotnet restore
dotnet run --project ClinicaDentalApp/ClinicaDentalApp.csproj
```

O abriendo `ClinicaDentalApp.slnx` directamente en **Visual Studio** y presionando `F5`.

---

## Capturas de Pantalla

### Citas y Validación de Horario Duplicado
![Citas y validación de horario](ClinicaDentalCap%20(6).png)

### Servicios Realizados
![Servicios Realizados](ClinicaDentalCap%20(5).png)

### Facturación y Detalle de Factura
![Facturación](ClinicaDentalCap%20(3).png)

### Pagos a Profesionales
![Pagos a Profesionales](ClinicaDentalCap%20(1).png)

### Validaciones y Pruebas de Integridad en SQL Server (SSMS 22)
![Pruebas de integridad SQL Server](ClinicaDentalCap%20(7).png)

---

## Alcance Futuro

La arquitectura normalizada en 3FN permite extender el sistema sin rediseñar el núcleo clínico para incorporar **cobertura de seguros médicos / ARS**:

- Tablas `Aseguradoras` y `Planes` con topes y reglas de cobertura.
- Relación opcional de afiliado/póliza en `Pacientes`.
- Número de autorización y desglose de `PrecioAplicado` en `MontoCubiertoSeguro` y `CopagoPaciente` dentro de `Facturas` y `DetalleFactura`.

---

## Autor

- **Néstor Henry González Salazar** — Matrícula: `2024-1669`
- **Asignatura:** Base de Datos
- **Repositorio:** [github.com/Norxet/ClinicaDentalApp](https://github.com/Norxet/ClinicaDentalApp)
