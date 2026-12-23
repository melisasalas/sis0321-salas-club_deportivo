# Historias de usuario técnicas y complementarias

## 1. Introducción

Este documento describe las historias de usuario técnicas y complementarias incorporadas al sistema de información del Club Deportivo P-07.

Estas historias amplían las capacidades de seguridad, administración de usuarios, comunicación por correo electrónico y consulta de información personal.

No reemplazan las ocho historias de negocio obligatorias H1–H8 ni modifican su numeración. Se identifican mediante el prefijo HU-T para distinguirlas de las historias principales.

## 2. Relación de historias complementarias

| ID | Historia | Área |
|---|---|---|
| HU-T01 | Autenticación y autorización por roles. | Seguridad |
| HU-T02 | Administración de cuentas y asignación de roles. | Administración |
| HU-T03 | Invitación y activación de cuentas. | Autenticación y correo |
| HU-T04 | Verificación de correo electrónico. | Seguridad y correo |
| HU-T05 | Recuperación y restablecimiento de contraseña. | Autenticación |
| HU-T06 | Envío de notificaciones de mora mediante Brevo. | Comunicación |
| HU-T07 | Trazabilidad y control de envíos de correo. | Auditoría técnica |
| HU-S01 | Espacio privado del socio. | Consulta personal |

## 3. Historias de usuario

### HU-T01 — Autenticación y autorización por roles

**Historia de usuario**

Como usuario registrado del sistema, quiero iniciar y cerrar sesión de forma segura y acceder únicamente a las funcionalidades permitidas para mi rol, para proteger la información y las operaciones del club.

**Objetivo**

Establecer un mecanismo de autenticación y autorización que permita controlar el acceso a la aplicación según las responsabilidades de cada usuario.

**Criterios de aceptación**

1. Dado que un usuario tiene una cuenta activa y credenciales válidas, cuando inicia sesión, entonces el sistema crea una sesión autenticada.
2. Dado que las credenciales son incorrectas, cuando intenta iniciar sesión, entonces el sistema deniega el acceso y muestra un mensaje apropiado.
3. Dado que un usuario no tiene el rol requerido, cuando intenta acceder a una operación protegida, entonces el sistema deniega la operación.
4. Dado que un usuario autenticado cierra sesión, cuando confirma la acción, entonces la sesión deja de estar disponible.
5. Dado que un socio inicia sesión, cuando consulta información personal, entonces únicamente puede acceder a sus propios datos.

**Tareas técnicas**

- Configurar ASP.NET Core Identity.
- Configurar autenticación mediante cookies.
- Implementar inicio y cierre de sesión.
- Crear los roles Administrador, Secretaria y Socio.
- Proteger controladores y acciones.
- Implementar el control de acceso en el servidor.
- Comprobar el comportamiento de los usuarios según sus roles.

### HU-T02 — Administración de cuentas y asignación de roles

**Historia de usuario**

Como administrador, quiero administrar las cuentas de usuario y asignar los roles correspondientes, para controlar quién puede acceder al sistema y qué operaciones puede realizar.

**Objetivo**

Permitir la administración centralizada de las cuentas de acceso, diferenciando las credenciales de los datos propios del socio.

**Criterios de aceptación**

1. Dado que el administrador ha iniciado sesión, cuando accede a la administración de usuarios, entonces puede consultar las cuentas existentes según los permisos definidos.
2. Dado que se crea una cuenta para una secretaria, cuando se completa el registro administrativo, entonces el sistema le asigna el rol Secretaria.
3. Dado que se crea una cuenta para un socio, cuando se completa la vinculación, entonces el sistema asigna el rol Socio y la relaciona con su registro de socio.
4. Dado que una cuenta tiene un rol asignado, cuando inicia sesión, entonces el sistema aplica los permisos correspondientes.
5. Dado que un usuario no es administrador, cuando intenta realizar una operación administrativa protegida, entonces el sistema deniega el acceso.

**Tareas técnicas**

- Configurar la entidad ApplicationUser basada en Identity.
- Definir la vinculación opcional entre ApplicationUser y Socio.
- Crear los roles iniciales.
- Implementar la creación y administración de cuentas.
- Restringir las operaciones administrativas al rol Administrador.
- Verificar que las cuentas de socio y secretaria reciban los roles correctos.

### HU-T03 — Invitación y activación de cuentas mediante correo electrónico

**Historia de usuario**

Como administrador o secretaria autorizada, quiero invitar a un usuario mediante su dirección de correo electrónico, para que pueda activar su cuenta y establecer su propia contraseña sin que el personal del club tenga que asignarle una contraseña manualmente.

**Objetivo**

Facilitar el alta segura de usuarios mediante un enlace enviado al correo registrado.

**Criterios de aceptación**

1. Dado que existe un socio registrado y una dirección de correo válida, cuando se genera su invitación, entonces el sistema crea la cuenta de acceso y la vincula con el socio.
2. Dado que se crea la cuenta, cuando se procesa la invitación, entonces el sistema asigna el rol Socio.
3. Dado que se genera la invitación correctamente, cuando se envía el correo, entonces el socio recibe un enlace para establecer su contraseña.
4. Dado que el socio accede a un enlace válido, cuando establece una contraseña que cumple los requisitos, entonces el sistema actualiza sus credenciales.
5. Dado que el proceso de activación finaliza correctamente, cuando el socio intenta iniciar sesión, entonces puede acceder con sus credenciales.
6. Dado que la dirección de correo ya está asociada a otra cuenta, cuando se intenta crear una cuenta duplicada, entonces el sistema rechaza la operación.
7. Dado que el enlace no es válido o ha expirado, cuando se intenta utilizar, entonces el sistema impide completar la activación.

**Tareas técnicas**

- Crear la cuenta mediante ASP.NET Core Identity.
- Vincular la cuenta con el registro de Socio.
- Asignar el rol correspondiente.
- Generar un token seguro de restablecimiento de contraseña.
- Construir el enlace de activación.
- Enviar el mensaje mediante Brevo.
- Permitir que el socio establezca su propia contraseña.
- Confirmar el correo durante el flujo de activación cuando corresponda.
- Validar los enlaces y manejar errores.

**Consideración de seguridad**

El sistema no debe enviar ni asignar contraseñas en texto plano. El socio establece su contraseña mediante el proceso seguro de activación.

### HU-T04 — Verificación de correo electrónico

**Historia de usuario**

Como usuario del sistema, quiero verificar mi dirección de correo electrónico, para confirmar que puedo recibir comunicaciones en la dirección registrada.

**Objetivo**

Mantener una indicación confiable del estado de verificación de las direcciones de correo utilizadas para autenticación y notificaciones.

**Criterios de aceptación**

1. Dado que un usuario tiene una dirección de correo pendiente de verificación, cuando se inicia el proceso correspondiente, entonces el sistema genera un mecanismo de confirmación.
2. Dado que el usuario recibe un enlace válido, cuando confirma su dirección, entonces el sistema actualiza su estado de correo verificado.
3. Dado que el enlace es inválido o expiró, cuando intenta confirmar el correo, entonces el sistema rechaza la operación.
4. Dado que un socio no ha completado la confirmación requerida, cuando intenta acceder a las funciones sujetas a verificación, entonces el sistema aplica la restricción definida.
5. Dado que el correo se confirma correctamente, cuando se consulta el estado de la cuenta, entonces aparece como verificado.

**Tareas técnicas**

- Utilizar los mecanismos de confirmación de correo de ASP.NET Core Identity.
- Generar tokens de confirmación.
- Construir enlaces de confirmación.
- Enviar los mensajes mediante el servicio de correo.
- Procesar la confirmación del token.
- Actualizar el estado de correo confirmado.
- Validar tokens inválidos o expirados.

### HU-T05 — Recuperación y restablecimiento de contraseña

**Historia de usuario**

Como usuario del sistema que ha olvidado su contraseña, quiero solicitar un enlace de recuperación por correo electrónico, para establecer una nueva contraseña y recuperar el acceso a mi cuenta.

**Objetivo**

Permitir que los usuarios recuperen el acceso sin intervención manual del administrador.

**Criterios de aceptación**

1. Dado que un usuario solicita recuperar su contraseña, cuando introduce su dirección de correo, entonces el sistema procesa la solicitud sin revelar si la cuenta existe.
2. Dado que la cuenta puede recuperar su contraseña, cuando se genera el proceso, entonces el usuario recibe un enlace de restablecimiento.
3. Dado que el usuario accede a un enlace válido, cuando introduce una nueva contraseña válida, entonces el sistema actualiza sus credenciales.
4. Dado que el token es inválido o expiró, cuando intenta restablecer la contraseña, entonces el sistema rechaza la operación.
5. Dado que la contraseña se restablece correctamente, cuando el usuario inicia sesión con la nueva contraseña, entonces el acceso es permitido.

**Tareas técnicas**

- Implementar la solicitud de recuperación.
- Generar el token mediante Identity.
- Codificar el token para transportarlo de forma segura en el enlace.
- Enviar el correo mediante Brevo.
- Implementar la vista de restablecimiento.
- Validar los requisitos de contraseña.
- Procesar el token y actualizar la contraseña.
- Mostrar la confirmación del resultado.

### HU-T06 — Envío de notificaciones de mora mediante Brevo

**Historia de usuario**

Como secretaria, quiero enviar notificaciones de mora a los socios que superaron su tolerancia de cuotas vencidas e impagas, para informarles sobre su situación y facilitar la gestión de cobranza.

**Objetivo**

Incorporar el correo electrónico como canal complementario de comunicación con los socios que presentan una alerta de mora.

**Criterios de aceptación**

1. Dado que un socio aparece en la consulta de alertas y dispone de una dirección de correo verificada, cuando se solicita el envío de una notificación, entonces el sistema prepara el mensaje con información correspondiente a su situación.
2. Dado que el sistema envía la solicitud al proveedor Brevo y este la acepta, entonces se registra el resultado de aceptación del envío.
3. Dado que ocurre un error al enviar el mensaje, cuando el proveedor devuelve un fallo, entonces el sistema registra el resultado sin modificar las cuotas, los pagos ni los saldos.
4. Dado que un socio no presenta alerta, cuando se consulta el conjunto de notificaciones de mora, entonces no se le genera un aviso por mora excedida.
5. Dado que la dirección no está verificada o no está disponible, cuando se intenta enviar la notificación, entonces el sistema aplica la restricción definida.
6. Dado que se envía una notificación, cuando el socio recibe el mensaje, entonces puede identificar que se trata de una comunicación informativa del club.

**Tareas técnicas**

- Configurar la integración con Brevo.
- Implementar el servicio de correo electrónico.
- Consultar los socios que aparecen en la vista SQL de alertas.
- Recuperar el correo de cada socio.
- Preparar el contenido del mensaje.
- Incorporar información de cuotas vencidas, tolerancia y brecha cuando corresponda.
- Enviar el mensaje mediante la API de Brevo.
- Manejar respuestas satisfactorias y errores.
- Mantener las operaciones de correo independientes de las operaciones de cobranza.

**Consideraciones**

- El correo es un aviso informativo.
- La fuente oficial de la mora continúa siendo PostgreSQL y las vistas SQL.
- La aceptación del mensaje por el proveedor no demuestra necesariamente su entrega o lectura por el destinatario.
- Un error del servicio de correo no puede modificar los indicadores de mora.

### HU-T07 — Trazabilidad y control de envíos de correo

**Historia de usuario**

Como administrador o secretaria autorizada, quiero conservar información sobre los intentos y resultados de los envíos de correo, para conocer el estado de las comunicaciones y detectar posibles fallos.

**Objetivo**

Proporcionar trazabilidad técnica de las comunicaciones enviadas mediante el proveedor de correo.

**Criterios de aceptación**

1. Dado que el sistema intenta enviar una notificación, cuando procesa el envío, entonces se registra la información de seguimiento definida.
2. Dado que Brevo acepta una solicitud, cuando se recibe la respuesta del proveedor, entonces se registra el resultado correspondiente.
3. Dado que Brevo devuelve un error, cuando finaliza el intento, entonces se registra el fallo y la información necesaria para su diagnóstico.
4. Dado que existe un envío exitoso registrado para la misma notificación lógica, cuando se intenta repetirla, entonces el sistema aplica el control de duplicidad definido.
5. Dado que se consulta el historial, cuando un usuario autorizado accede a la información, entonces puede revisar los resultados de los envíos.

**Datos de trazabilidad considerados**

- Socio relacionado.
- Dirección destinataria.
- Tipo de notificación.
- Fecha de corte utilizada.
- Cantidad de cuotas vencidas impagas.
- Tolerancia configurada.
- Brecha calculada.
- Fecha y hora del intento.
- Estado del envío.
- Identificador devuelto por el proveedor, cuando esté disponible.
- Descripción del error, cuando corresponda.

**Tareas técnicas**

- Definir el registro de seguimiento de notificaciones.
- Registrar los intentos de envío.
- Guardar la respuesta del proveedor.
- Diferenciar los resultados satisfactorios de los fallidos.
- Implementar el control de envíos duplicados exitosos.
- Permitir consultar el historial a usuarios autorizados.
- Evitar que los errores de correo alteren las operaciones de negocio.

### HU-S01 — Espacio privado del socio

**Historia de usuario**

Como socio del club deportivo, quiero acceder a un espacio privado donde pueda consultar mis datos personales, cuotas y pagos, para conocer mi situación dentro del club sin depender de una consulta presencial.

**Objetivo**

Proporcionar a cada socio una vista personal y protegida de la información que le corresponde.

**Criterios de aceptación**

1. Dado que un socio tiene una cuenta activa, cuando inicia sesión, entonces puede acceder a su espacio privado.
2. Dado que el socio consulta su perfil, cuando accede a sus datos, entonces el sistema muestra únicamente la información vinculada a su cuenta.
3. Dado que el socio consulta sus cuotas, cuando accede al historial, entonces el sistema muestra las cuotas que le corresponden.
4. Dado que el socio consulta sus pagos, cuando accede al historial, entonces el sistema muestra los pagos asociados a sus cuotas.
5. Dado que un socio intenta consultar información de otro socio, cuando solicita esa información, entonces el sistema deniega el acceso.
6. Dado que un socio intenta acceder a funciones administrativas o de cobranza, cuando solicita esas operaciones, entonces el sistema deniega el acceso.

**Tareas técnicas**

- Vincular ApplicationUser con Socio.
- Implementar el controlador del espacio privado.
- Recuperar el identificador del socio autenticado.
- Filtrar las consultas por el socio correspondiente.
- Implementar las vistas de perfil, cuotas y pagos.
- Proteger las acciones con autorización.
- Verificar que no exista acceso a registros de otros socios.

## 4. Matriz de trazabilidad de historias complementarias

| Historia | Componente principal | Tecnología / mecanismo |
|---|---|---|
| HU-T01 | Autenticación y autorización | ASP.NET Core Identity y cookies |
| HU-T02 | Administración de cuentas | Identity y roles |
| HU-T03 | Invitación y activación | Identity, tokens y Brevo |
| HU-T04 | Confirmación de correo | Identity y tokens de confirmación |
| HU-T05 | Recuperación de contraseña | Identity y Brevo |
| HU-T06 | Notificaciones de mora | Vista SQL de alertas y Brevo |
| HU-T07 | Seguimiento de correos | Registro de intentos y respuestas |
| HU-S01 | Espacio privado | ASP.NET Core MVC, Identity y PostgreSQL |

## 5. Reglas de seguridad transversales

1. Las contraseñas deben ser administradas por ASP.NET Core Identity y no almacenarse en texto plano.
2. Las claves API y credenciales del proveedor de correo deben mantenerse fuera del repositorio.
3. Los tokens de activación, confirmación y recuperación deben validarse antes de ejecutar operaciones.
4. Los usuarios solo pueden acceder a las funciones autorizadas para su rol.
5. Los socios únicamente pueden consultar sus propios datos.
6. Los correos electrónicos no constituyen la fuente oficial de información de mora.
7. Los errores del proveedor de correo no pueden alterar cuotas, pagos, saldos ni alertas.
8. La aceptación de un envío por el proveedor no debe interpretarse automáticamente como confirmación de entrega.

## 6. Definition of Ready (DoR)

Una historia complementaria está preparada para su implementación cuando:

- Tiene identificador y objetivo definidos.
- Describe al actor que utilizará la funcionalidad.
- Presenta criterios de aceptación verificables.
- Identifica los componentes y servicios involucrados.
- Define las restricciones de seguridad.
- Identifica sus dependencias.

## 7. Definition of Done (DoD)

Una historia complementaria se considera terminada cuando:

- Se cumplen sus criterios de aceptación.
- La funcionalidad está integrada en la aplicación.
- Se aplican las restricciones de acceso correspondientes.
- Se validan los datos y tokens cuando corresponde.
- Se verifican los casos de éxito y error.
- Se protege la información sensible.
- Se comprueba la integración con los servicios externos cuando corresponde.
- Se conserva evidencia de las pruebas.
- La aplicación compila correctamente.
- El código y la documentación están integrados en GitHub.

## 8. Relación con los Sprints principales

Las historias complementarias no alteran la estructura obligatoria del proyecto:

- Sprint 1: HU-T01 y las historias H1–H4.
- Sprint 2: H5–H8.
- Funcionalidades complementarias: HU-T02–HU-T07 y HU-S01, incorporadas según las necesidades de seguridad, administración, comunicación y consulta privada.

Esta separación permite distinguir las funcionalidades que responden directamente al patrón Saldo–Umbral–Alerta de las que amplían el producto.

## 9. Cierre

Las historias técnicas y complementarias fortalecen el sistema mediante mecanismos de autenticación, administración de cuentas, activación de usuarios, recuperación de contraseñas, notificaciones y consulta privada.

Su implementación amplía la utilidad del producto y mejora la seguridad y comunicación con los socios, manteniendo intactas las reglas de negocio y las historias principales H1–H8.