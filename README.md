# Club Deportivo – Sistema de gestión de cuotas en mora

Sistema web desarrollado para administrar socios, cuotas y pagos de un club deportivo, incorporando funcionalidades de seguimiento de cuotas vencidas impagas y apoyo a la toma de decisiones mediante indicadores, alertas y un panel de morosidad.

El proyecto busca responder a la siguiente pregunta:

**¿A qué socios debo gestionar HOY el cobro de cuotas?**

Para ello, implementa el patrón **Saldo–Umbral–Alerta (SUA)**, que permite calcular los saldos derivados de cada socio, compararlos con su tolerancia configurada y priorizar las gestiones de cobro según la brecha de mora.

## Objetivo del proyecto

Desarrollar una aplicación web que centralice la gestión administrativa del club deportivo y facilite la identificación de socios que superan su tolerancia de cuotas vencidas impagas, proporcionando información confiable para la toma de decisiones.

## Tecnologías utilizadas

- **Lenguaje:** C#.
- **Framework:** ASP.NET Core MVC (.NET 10).
- **Acceso a datos:** Entity Framework Core.
- **Base de datos:** PostgreSQL.
- **Proveedor de PostgreSQL:** Npgsql.
- **Autenticación y autorización:** ASP.NET Core Identity.
- **Interfaz:** Razor Views, HTML, CSS, JavaScript y Bootstrap.
- **Servicio de correo:** Brevo API.
- **Control de versiones:** Git y GitHub.
- **Diagramas:** PlantUML.
- **Entorno de desarrollo:** Visual Studio Code.

## Funcionalidades principales

### 1. Autenticación y seguridad
- Inicio y cierre de sesión.
- Administración de roles: Administrador, Secretaria y Socio.
- Control de acceso según los permisos de cada rol.
- Invitación y activación de cuentas de socios.
- Verificación de correo electrónico.
- Recuperación y restablecimiento de contraseña.

### 2. Gestión de socios
- Registro y administración de socios.
- Consulta de información de los socios.
- Asociación de cuentas de usuario con sus respectivos registros de socios.
- Configuración individual de tolerancia de cuotas vencidas impagas.

### 3. Gestión de cuotas
- Emisión de cuotas por socio y período.
- Registro de importes y fechas de vencimiento.
- Validación para evitar cuotas duplicadas del mismo socio y período.

### 4. Gestión de pagos
- Registro de pagos asociados a cuotas.
- Validación de las operaciones.
- Prevención de pagos duplicados para una misma cuota.

### 5. Consulta de saldos
- Cálculo automático de cuotas vencidas impagas.
- Consulta de saldos derivados.
- Actualización de los indicadores a partir de los registros de cuotas y pagos.

### 6. Sistema de alertas de mora
- Identificación de socios que superan su tolerancia.
- Aplicación de reglas de negocio para determinar las alertas.
- Cálculo de la brecha de mora.
- Priorización de socios según la magnitud de su incumplimiento.

### 7. Panel de mora y resumen
- Visualización de socios en alerta.
- Ordenamiento por brecha descendente.
- Consulta de cantidad de cuotas vencidas impagas y tolerancia.
- Indicadores generales de socios en alerta y brecha total.

### 8. Integración con Brevo
- Envío de correos electrónicos mediante Brevo API.
- Invitaciones y activación de cuentas.
- Verificación de correo electrónico.
- Recuperación de contraseñas.
- Notificaciones relacionadas con cuotas en mora.

## Reglas de negocio principales

| Código | Descripción |
|---|---|
| RN-01 | El saldo se calcula a partir de las cuotas y pagos registrados; no se modifica manualmente. |
| RN-02 | Las operaciones inválidas se rechazan sin alterar los datos ni los indicadores derivados. |
| RN-03 | Los importes deben ser mayores que cero y las fechas deben cumplir las validaciones correspondientes. |
| RN-04 | Se genera una alerta cuando las cuotas vencidas impagas son estrictamente mayores que la tolerancia configurada. |
| RN-05 | Una tolerancia nula no genera alerta. |

**Fórmula de decisión:**

`Cuotas vencidas impagas > Cuotas de tolerancia`

**Cálculo de brecha:**

`Brecha = Cuotas vencidas impagas - Tolerancia`

## Estructura del repositorio

```text
sis0321-salas-club_deportivo/
│
├── src/
│   └── ClubDeportivo.Web/
│       ├── Controllers/
│       ├── Data/
│       ├── Models/
│       ├── Services/
│       ├── Views/
│       ├── wwwroot/
│       └── Program.cs
│
├── database/
│   └── scripts/
│
├── docs/
│   ├── dss/
│   ├── models-uml/
│   ├── scrum/
│   ├── technical/
│   ├── testing/
│   ├── user-guide/
│   ├── uml/
│   └── vision-alcance.md
│
├── .gitignore
└── README.md
```

## Roles del sistema

| Rol | Descripción |
|---|---|
| Administrador | Administra el acceso y supervisa las funcionalidades administrativas. |
| Secretaria | Gestiona socios, cuotas, pagos y consultas administrativas autorizadas. |
| Socio | Accede a su espacio privado y consulta su información personal y financiera. |

## Instalación y ejecución

### Requisitos previos

- .NET SDK 10.
- PostgreSQL.
- Git.
- Un editor compatible con .NET, como Visual Studio Code.

### 1. Clonar el repositorio

```bash
git clone https://github.com/melisasalas/sis0321-salas_club_deportivo.git
```

### 2. Acceder al proyecto

```bash
cd sis0321-salas_club_deportivo
```

### 3. Configurar la conexión a PostgreSQL

Configurar la cadena de conexión mediante la configuración local de la aplicación o el mecanismo de secretos de usuario de .NET.

No publicar contraseñas, claves API ni credenciales en GitHub.

### 4. Restaurar dependencias

```bash
dotnet restore src/ClubDeportivo.Web
```

### 5. Aplicar migraciones

Desde la raíz del repositorio:

```bash
dotnet ef database update --project src/ClubDeportivo.Web
```

Si la herramienta EF Core no está instalada, puede instalarse mediante:

```bash
dotnet tool install --global dotnet-ef
```

### 6. Ejecutar la aplicación

```bash
dotnet run --project src/ClubDeportivo.Web
```

La dirección local dependerá del perfil de ejecución configurado en el proyecto. Durante el desarrollo se utiliza:

`http://localhost:5024`

## Configuración de servicios externos

### Brevo

El proyecto utiliza Brevo API para el envío de correos electrónicos.

La clave API debe configurarse de forma segura mediante User Secrets de .NET o variables de entorno.

Ejemplo de configuración con User Secrets:

```bash
dotnet user-secrets set "Brevo:ApiKey" "TU_API_KEY"
```

No se debe incluir la clave real en el repositorio.

## Metodología de trabajo

El proyecto se desarrolla mediante Aprendizaje Basado en Proyectos (ABP), organizando las actividades con Scrum individual.

### Sprint 1 – Gestión operativa
- HU-T01: Autenticación y autorización por roles.
- H1: Registrar socios.
- H2: Emitir cuotas.
- H3: Registrar pagos.
- H4: Consultar saldo derivado.

### Sprint 2 – Apoyo a la toma de decisiones
- H5: Configurar tolerancia.
- H6: Consultar socios que superaron la tolerancia.
- H7: Panel ordenado por brecha descendente.
- H8: Resumen de socios en alerta y brecha total.

Las historias complementarias contemplan la administración de cuentas, invitaciones, activación, verificación de correo, recuperación de contraseña y notificaciones mediante Brevo.

## Documentación

La documentación del proyecto se encuentra en la carpeta `docs/` e incluye:

- Visión y alcance del producto.
- Requisitos funcionales y reglas de negocio.
- Arquitectura y seguridad.
- Product Backlog.
- Planificación y documentación de Sprints.
- Historias de usuario complementarias.
- Matriz decisión–indicador–fuente.
- Diagramas UML.
- Plan de pruebas.
- Manual de usuario.

## Estado del proyecto

**Estado:** En desarrollo – etapa de integración, validación y documentación final.

Las funcionalidades implementadas se validan mediante pruebas funcionales y un conjunto de datos controlado para comprobar el cálculo de saldos, tolerancias, alertas y brechas de mora.

## Autora

**Melisa Salas**

Proyecto académico desarrollado para la asignatura:

**SIS-0321 – Sistemas de Información II**

Docente: Msc. Lic. Andrés Grover Albino Chambi.

Gestión académica: 2026.


**Repositorio GitHub:**  
https://github.com/melisasalas/sis0321-salas_club_deportivo