# Sprint 1 — Registro de socios, cuotas, pagos y consulta de saldos

## 1. Información general

| Elemento | Descripción |
|---|---|
| Proyecto | Sistema de información para la gestión de cuotas en mora de un club deportivo |
| Identificador | P-07 |
| Metodología | Scrum personal |
| Sprint | 1 |
| Historias de usuario | H1, H2, H3 y H4 |
| Historia técnica habilitadora | HU-T01 |
| Tecnología | ASP.NET Core MVC, C#, Razor Views, PostgreSQL, Entity Framework Core, ASP.NET Core Identity y Bootstrap |
| Responsable | Desarrolladora del proyecto |

## 2. Objetivo del Sprint

**Sprint Goal**

Construir un primer incremento funcional que permita a la secretaria registrar socios, emitir cuotas, registrar pagos con rechazo de duplicados y consultar el saldo derivado desde PostgreSQL, mediante una interfaz web protegida por autenticación y autorización según roles.

El objetivo es establecer la base operativa del sistema y asegurar que los registros de socios, cuotas y pagos se encuentren relacionados correctamente en una base de datos relacional.

## 3. Alcance del Sprint

El Sprint 1 comprende el desarrollo del corte vertical H1–H4 y la historia técnica habilitadora HU-T01.

| ID | Historia | Resultado esperado |
|---|---|---|
| HU-T01 | Autenticación y autorización por roles | Los usuarios pueden iniciar y cerrar sesión y acceder según sus permisos. |
| H1 | Registrar socio | La secretaria puede registrar y consultar socios con identificación única. |
| H2 | Emitir cuota | La secretaria puede emitir cuotas asociadas a un socio y a un período. |
| H3 | Registrar pago | La secretaria puede registrar el pago de una cuota pendiente, evitando pagos duplicados. |
| H4 | Consultar saldo derivado | La secretaria puede consultar la cantidad de cuotas vencidas e impagas de cada socio. |

### 3.1 Incluido en el Sprint

- Configuración inicial de ASP.NET Core MVC.
- Configuración de PostgreSQL y Entity Framework Core.
- Creación del modelo de datos de socios, cuotas y pagos.
- Configuración de ASP.NET Core Identity.
- Creación de roles Administrador, Secretaria y Socio.
- Inicio y cierre de sesión.
- Protección de controladores y acciones mediante autorización por roles.
- Registro y consulta de socios.
- Emisión de cuotas por socio y período.
- Registro de pagos de cuotas pendientes.
- Prevención de pagos duplicados.
- Consulta del saldo derivado mediante consultas SQL.
- Interfaz web para las operaciones principales.
- Pruebas funcionales y de integridad de datos.

### 3.2 Fuera del alcance inicial

Las siguientes funcionalidades no forman parte del objetivo principal del Sprint 1:

- Configuración individual de tolerancia de cuotas (H5).
- Consulta de alertas y cálculo de brecha (H6).
- Panel de socios ordenado por brecha (H7).
- Resumen de socios en alerta y brecha total (H8).
- Envío automático de recordatorios de mora.

Estas funcionalidades corresponden al Sprint 2 o a funcionalidades complementarias posteriores. La integración de correo electrónico se planificó como trabajo complementario y no reemplaza las historias obligatorias del Sprint 1.

## 4. Historias de usuario comprometidas

### HU-T01 — Autenticación y autorización por roles

**Historia de usuario**

Como usuario registrado del sistema, quiero iniciar y cerrar sesión de forma segura, para acceder únicamente a las funcionalidades permitidas para mi rol.

**Criterios de aceptación**

1. Dado que un usuario tiene una cuenta activa y credenciales válidas, cuando inicia sesión, entonces el sistema crea una sesión autenticada.
2. Dado que las credenciales son incorrectas, cuando intenta iniciar sesión, entonces el sistema deniega el acceso.
3. Dado que un usuario no tiene el rol requerido, cuando intenta acceder a una operación protegida, entonces el sistema deniega la operación.
4. Dado que un usuario autenticado cierra sesión, cuando confirma la acción, entonces la sesión deja de estar disponible.
5. Dado que un socio inicia sesión, cuando consulta su información, entonces únicamente puede acceder a sus propios datos.

**Tareas técnicas**

- Configurar ASP.NET Core Identity.
- Crear y asignar los roles Administrador, Secretaria y Socio.
- Configurar la autenticación mediante cookies.
- Implementar las acciones de inicio y cierre de sesión.
- Proteger controladores y acciones con autorización.
- Verificar que los permisos se apliquen en el servidor y no solamente en la interfaz.

### H1 — Registrar socio

**Historia de usuario**

Como secretaria, quiero registrar un socio con identificación única para mantener un padrón confiable de los miembros del club.

**Criterios de aceptación**

1. Dado que la secretaria ha iniciado sesión y tiene permiso de gestión de socios, cuando registra los datos obligatorios de un socio con identificación disponible, entonces el sistema guarda el registro.
2. Dado que ya existe un socio con la misma identificación, cuando intenta registrar otro socio con esa identificación, entonces el sistema rechaza la operación.
3. Dado que faltan datos obligatorios o un dato tiene formato inválido, cuando se envía el formulario, entonces el sistema muestra los errores y no guarda el registro.
4. Dado que el socio se registra correctamente, cuando se consulta el padrón, entonces el nuevo socio aparece con sus datos correspondientes.

**Tareas técnicas**

- Crear la entidad Socio.
- Definir los atributos obligatorios y opcionales.
- Configurar la persistencia en PostgreSQL.
- Aplicar la restricción de unicidad de identificación.
- Crear el controlador de socios.
- Implementar las vistas de listado, registro, consulta y edición.
- Incorporar validaciones del lado del servidor.
- Comprobar la persistencia y la prevención de identificaciones duplicadas.

### H2 — Emitir cuota

**Historia de usuario**

Como secretaria, quiero emitir una cuota para un socio, indicando período y fecha de vencimiento, para registrar la obligación que debe pagar.

**Criterios de aceptación**

1. Dado que existe un socio activo, cuando la secretaria registra una cuota con período y vencimiento válidos, entonces el sistema guarda la cuota asociada al socio.
2. Dado que el socio ya tiene una cuota para el mismo período, cuando intenta emitir otra cuota, entonces el sistema rechaza la operación y no crea un duplicado.
3. Dado que el socio indicado no existe o los datos son inválidos, cuando se intenta emitir la cuota, entonces el sistema informa el error y no registra la operación.
4. Dado que la cuota se emite correctamente, cuando se consulta el historial del socio, entonces la cuota aparece con su período y fecha de vencimiento.

**Tareas técnicas**

- Crear la entidad Cuota.
- Establecer la relación entre Socio y Cuota.
- Configurar la clave foránea correspondiente.
- Establecer la unicidad del período por socio.
- Crear el controlador de cuotas.
- Implementar el formulario de emisión.
- Validar la existencia del socio y los datos de la cuota.
- Verificar que no se puedan emitir cuotas duplicadas para el mismo socio y período.

### H3 — Registrar pago con rechazo de duplicados

**Historia de usuario**

Como secretaria, quiero registrar el pago de una cuota pendiente para mantener actualizado el historial de pagos y evitar que una misma cuota se pague dos veces en el sistema.

**Criterios de aceptación**

1. Dado que existe una cuota pendiente, cuando la secretaria registra un pago con fecha válida, entonces el sistema guarda un único pago asociado a esa cuota.
2. Dado que la cuota ya tiene un pago registrado, cuando se intenta registrar otro pago para la misma cuota, entonces el sistema rechaza la operación e informa que la cuota ya fue pagada.
3. Dado que la cuota no existe o la fecha de pago es inválida, cuando se intenta registrar el pago, entonces el sistema rechaza la operación y no modifica los datos.
4. Dado que ocurre un error durante el registro, cuando finaliza la operación, entonces no queda un pago parcial.
5. Dado que dos solicitudes intentan pagar simultáneamente la misma cuota, cuando ambas se procesan, entonces solamente una puede registrarse.

**Tareas técnicas**

- Crear la entidad Pago.
- Establecer la relación uno a uno entre Cuota y Pago.
- Configurar la restricción UNIQUE sobre la referencia de cuota en Pago.
- Crear el controlador de pagos.
- Mostrar únicamente cuotas pendientes en el formulario de registro.
- Validar que la cuota exista y no tenga un pago asociado.
- Registrar el pago con una fecha válida.
- Manejar los errores de integridad de la base de datos.
- Verificar que un segundo pago no pueda registrarse para la misma cuota.

**Regla de negocio relacionada**

Cada cuota puede tener como máximo un pago registrado. La restricción de unicidad en PostgreSQL constituye una protección adicional frente a solicitudes simultáneas o intentos de duplicación.

### H4 — Consultar saldo derivado

**Historia de usuario**

Como secretaria, quiero consultar las cuotas vencidas e impagas de cada socio para conocer su saldo derivado.

**Criterios de aceptación**

1. Dado que un socio tiene cuotas vencidas sin pago, cuando consulta su saldo, entonces el sistema muestra la cantidad de cuotas vencidas e impagas.
2. Dado que una cuota tiene un pago asociado, cuando se calcula el saldo, entonces esa cuota no se cuenta como impaga.
3. Dado que un socio no tiene cuotas vencidas e impagas, cuando consulta su saldo, entonces el sistema muestra cero.
4. Dado que se registra un pago válido, cuando se vuelve a consultar el saldo, entonces el resultado refleja el pago sin que un usuario edite manualmente el saldo.
5. Dado que se consulta el conjunto de demostración con la fecha de corte definida, cuando se ejecuta la consulta SQL, entonces los resultados coinciden con el cálculo manual documentado.

**Tareas técnicas**

- Definir el criterio de cuota vencida e impaga.
- Relacionar las tablas Cuota y Pago.
- Crear la vista SQL de saldos por socio.
- Calcular el saldo mediante el conteo de cuotas vencidas sin pago.
- Crear el modelo de lectura correspondiente.
- Implementar la consulta desde la aplicación MVC.
- Mostrar los resultados en la interfaz.
- Comparar los resultados de la vista SQL con el cálculo manual.

**Regla fundamental**

El saldo es un dato derivado. No se almacena como una cantidad editable en Socio ni se modifica manualmente. Se obtiene de los registros de cuotas y pagos.

## 5. Reglas de negocio aplicadas

| Código | Regla | Aplicación |
|---|---|---|
| RN-01 | El saldo es derivado. | Se calcula desde Cuota y Pago. |
| RN-02 | Una operación inválida se rechaza sin registrar datos. | No se permite un segundo pago para una cuota pagada. |
| RN-03 | Las cantidades y fechas deben ser válidas. | Se validan los datos de cuotas y pagos. |
| RN-04 | La alerta requiere superar estrictamente la tolerancia. | Se desarrolla en el Sprint 2. |
| RN-05 | Una tolerancia NULL no genera alerta. | Se desarrolla en el Sprint 2. |

## 6. Modelo de datos y relaciones

El modelo inicial utiliza las siguientes entidades:

| Entidad | Responsabilidad |
|---|---|
| ApplicationUser / Usuario | Gestionar las credenciales y la autenticación del usuario. |
| Socio | Mantener los datos del miembro del club. |
| Cuota | Registrar las obligaciones emitidas a los socios. |
| Pago | Registrar el pago asociado a una cuota. |

**Relaciones principales**

- Un socio puede tener muchas cuotas.
- Una cuota pertenece a un único socio.
- Una cuota puede tener cero o un pago.
- Un pago pertenece a una única cuota.
- Una cuenta con rol Socio puede vincularse con un registro de Socio.

La entidad de usuario y la entidad de socio representan conceptos distintos: Identity gestiona las credenciales, mientras que Socio contiene la información propia del dominio.

## 7. Estrategia de pruebas del Sprint

Las pruebas se orientan a verificar tanto el funcionamiento de la interfaz como las reglas de integridad de la base de datos.

| Código | Prueba | Resultado esperado |
|---|---|---|
| P01 | Iniciar sesión con credenciales válidas. | Acceso permitido según el rol. |
| P02 | Intentar acceder a una función sin autorización. | Acceso denegado. |
| P03 | Registrar un socio con identificación disponible. | Socio guardado correctamente. |
| P04 | Registrar un socio con identificación duplicada. | Operación rechazada. |
| P05 | Emitir una cuota para un socio existente. | Cuota guardada correctamente. |
| P06 | Emitir otra cuota para el mismo socio y período. | Operación rechazada. |
| P07 | Registrar el pago de una cuota pendiente. | Pago guardado correctamente. |
| P08 | Intentar pagar nuevamente una cuota pagada. | Operación rechazada. |
| P09 | Consultar saldo de un socio con cuotas vencidas impagas. | Se muestra el conteo correcto. |
| P10 | Consultar saldo después de registrar un pago. | El conteo se actualiza automáticamente. |
| P11 | Consultar saldo de un socio sin cuotas vencidas impagas. | Se muestra cero. |

## 8. Resultado del Sprint

El incremento del Sprint 1 estableció el funcionamiento de los procesos fundamentales del sistema:

- Se implementó la autenticación y autorización por roles.
- Se habilitó el registro y consulta de socios.
- Se implementó la emisión de cuotas por socio y período.
- Se implementó el registro de pagos.
- Se incorporó la prevención de pagos duplicados.
- Se implementó la consulta del saldo derivado desde PostgreSQL.
- Se integró la aplicación web con la base de datos relacional.

Las pruebas funcionales realizadas permitieron comprobar el funcionamiento de las operaciones principales y la aplicación de las reglas de negocio correspondientes.

## 9. Definición de Terminado (Definition of Done)

Una historia se considera terminada cuando:

- Cumple su objetivo y sus criterios de aceptación.
- La funcionalidad está implementada en ASP.NET Core MVC.
- Los datos se guardan y consultan correctamente en PostgreSQL.
- Se aplican las validaciones correspondientes.
- Se respetan las reglas de negocio.
- Se verifican los casos válidos e inválidos.
- Las operaciones protegidas requieren autenticación y autorización.
- La interfaz permite utilizar la funcionalidad.
- El código está integrado en el proyecto.
- Se conserva evidencia de las pruebas realizadas.

## 10. Evidencias del Sprint

Las evidencias que respaldan el incremento son:

1. Captura del inicio de sesión.
2. Captura de la interfaz de gestión de socios.
3. Captura del registro de un socio.
4. Captura de la emisión de cuotas.
5. Captura del historial de cuotas.
6. Captura del formulario y del historial de pagos.
7. Evidencia del rechazo de un pago duplicado.
8. Captura de la consulta de saldos.
9. Evidencia de los registros almacenados en PostgreSQL.
10. Historial de commits del repositorio GitHub.

## 11. Organización Scrum personal

Al tratarse de un proyecto individual, se asumieron las responsabilidades de los roles Scrum de la siguiente manera:

| Rol | Responsabilidad realizada |
|---|---|
| Product Owner | Definir y priorizar las historias de usuario y verificar sus criterios de aceptación. |
| Scrum Master | Organizar el trabajo, revisar el avance e identificar impedimentos. |
| Developer | Diseñar, programar, integrar y probar las funcionalidades. |
| Revisor cruzado | Solicitar observaciones al docente o a un compañero cuando corresponda. |

## 12. Resultado y cierre

El Sprint 1 permitió obtener una base funcional para la gestión de socios, cuotas y pagos. La consulta del saldo derivado constituye el resultado técnico fundamental, porque permite calcular la situación de cada socio a partir de sus registros y sin almacenar manualmente el saldo.

Este incremento deja preparada la información necesaria para implementar el patrón Saldo–Umbral–Alerta durante el Sprint 2.

**Estado del Sprint:** funcionalidades principales implementadas y verificadas mediante pruebas funcionales.