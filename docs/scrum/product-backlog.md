# Product Backlog — Sistema de gestión de cuotas en mora

## 1. Información general

| Elemento | Descripción |
|---|---|
| Proyecto | Sistema de información para la gestión de cuotas en mora de un club deportivo |
| Identificador | P-07 |
| Metodología | Scrum personal |
| Product Goal | Identificar a los socios que superaron su tolerancia de cuotas vencidas e impagas para apoyar la gestión diaria de cobranza. |
| Responsable del producto | Desarrolladora del proyecto |
| Plataforma | Aplicación web ASP.NET Core MVC |
| Base de datos | PostgreSQL |

## 2. Objetivo del Product Backlog

El Product Backlog reúne las funcionalidades, mejoras y trabajos necesarios para construir el sistema de información del club deportivo.

Su prioridad se establece considerando las dependencias funcionales, las reglas de negocio y la necesidad principal del producto: permitir que la secretaria identifique a qué socios debe gestionar el cobro de cuotas.

Las historias H1–H8 corresponden a las ocho historias de negocio principales del proyecto. HU-T01 representa el trabajo técnico habilitador de autenticación y autorización. Las demás historias técnicas y complementarias amplían la seguridad, comunicación y experiencia de los usuarios, sin modificar la numeración de las historias obligatorias.

## 3. Product Goal

Desarrollar un sistema de información que permita a la secretaria del club deportivo identificar a los socios que superaron su tolerancia de cuotas vencidas e impagas, mediante el registro integrado de socios, cuotas y pagos en una base de datos relacional, proporcionando saldos derivados, alertas, brechas y resúmenes que respalden la gestión de cobranza.

## 4. Product Backlog priorizado

| Orden | ID | Historia / elemento | Prioridad | Sprint / clasificación |
|---:|---|---|---|---|
| 1 | HU-T01 | Autenticación y autorización por roles. | Muy alta | Transversal |
| 2 | H1 | Registrar socios con identificación única. | Muy alta | Sprint 1 |
| 3 | H2 | Emitir cuotas por socio y período. | Muy alta | Sprint 1 |
| 4 | H3 | Registrar pagos y rechazar pagos duplicados. | Muy alta | Sprint 1 |
| 5 | H4 | Consultar el saldo derivado de cuotas vencidas e impagas. | Muy alta | Sprint 1 |
| 6 | H5 | Configurar la tolerancia individual de cuotas vencidas. | Alta | Sprint 2 |
| 7 | H6 | Consultar alertas y calcular la brecha individual. | Alta | Sprint 2 |
| 8 | H7 | Visualizar el panel de socios en alerta ordenado por brecha descendente. | Alta | Sprint 2 |
| 9 | H8 | Consultar el resumen de socios en alerta y brecha total. | Alta | Sprint 2 |
| 10 | HU-S01 | Consultar el espacio privado del socio. | Media | Complementaria |
| 11 | HU-T02 | Administración de cuentas y asignación de roles. | Alta | Técnica complementaria |
| 12 | HU-T03 | Invitación y activación de cuentas mediante correo electrónico. | Alta | Técnica complementaria |
| 13 | HU-T04 | Verificación de correo electrónico. | Media | Técnica complementaria |
| 14 | HU-T05 | Recuperación y restablecimiento de contraseña. | Media | Técnica complementaria |
| 15 | HU-T06 | Envío de notificaciones de mora mediante Brevo. | Media | Técnica complementaria |
| 16 | HU-T07 | Trazabilidad y control de envíos de correo. | Media | Técnica complementaria |
| 17 | DOC-01 | Elaboración y mantenimiento de diagramas UML. | Alta | Documentación |
| 18 | DOC-02 | Documentación técnica, manual de usuario y README. | Alta | Documentación |
| 19 | DOC-03 | Evidencias de pruebas, Scrum y presentación del proyecto. | Alta | Documentación |

**Nota:** las prioridades expresan el orden de importancia y dependencia para construir el producto. No representan una estimación de esfuerzo ni significan que todos los elementos complementarios formen parte de los dos Sprints principales.

## 5. Detalle de las historias de usuario principales

### Sprint 1 — Gestión de socios, cuotas, pagos y saldos

#### H1 — Registrar socio

**Como** secretaria,  
**quiero** registrar un socio con identificación única,  
**para** mantener un padrón confiable de los miembros del club.

Criterios principales:
- Registrar los datos obligatorios de un socio.
- Rechazar identificaciones duplicadas.
- Validar los campos obligatorios y formatos.
- Consultar el socio registrado en el padrón.

Dependencia: ninguna historia de negocio previa.

#### H2 — Emitir cuota

**Como** secretaria,  
**quiero** emitir una cuota para un socio, indicando período y fecha de vencimiento,  
**para** registrar la obligación que debe pagar.

Criterios principales:
- Asociar la cuota a un socio existente.
- Registrar período y vencimiento válidos.
- Impedir dos cuotas del mismo período para un socio.
- Consultar las cuotas emitidas.

Dependencia: H1.

#### H3 — Registrar pago

**Como** secretaria,  
**quiero** registrar el pago de una cuota pendiente,  
**para** mantener actualizado el historial de pagos y evitar que una misma cuota se pague dos veces.

Criterios principales:
- Registrar un pago para una cuota pendiente.
- Rechazar el pago si la cuota ya fue pagada.
- Validar la existencia de la cuota y la fecha de pago.
- Mantener la integridad de los datos ante errores o solicitudes simultáneas.

Dependencia: H2.

#### H4 — Consultar saldo derivado

**Como** secretaria,  
**quiero** consultar las cuotas vencidas e impagas de cada socio,  
**para** conocer su saldo derivado.

Criterios principales:
- Contar las cuotas vencidas sin pago asociado.
- Excluir las cuotas pagadas.
- Mostrar cero cuando no existan cuotas vencidas impagas.
- Actualizar el resultado automáticamente después de registrar un pago.
- Obtener el resultado desde la consulta SQL, sin almacenar un saldo editable.

Dependencias: H2 y H3.

### Sprint 2 — Configuración de tolerancia y gestión de mora

#### H5 — Configurar tolerancia

**Como** secretaria,  
**quiero** configurar la cantidad de cuotas vencidas que puede tolerar cada socio,  
**para** establecer el umbral individual que utilizará el sistema al detectar situaciones de mora.

Criterios principales:
- Permitir configurar valores enteros mayores o iguales a cero.
- Permitir mantener la tolerancia en NULL.
- Rechazar valores negativos o inválidos.
- Mostrar el valor configurado al consultar los datos del socio.
- Guardar el cambio en PostgreSQL.

Dependencia: H1.

#### H6 — Consultar alertas y calcular brecha

**Como** secretaria,  
**quiero** identificar a los socios que superaron su tolerancia de cuotas vencidas e impagas y conocer su brecha,  
**para** determinar quiénes requieren gestión de cobro.

Criterios principales:
- Generar alerta cuando cuotas vencidas impagas > tolerancia.
- No generar alerta cuando el saldo sea igual a la tolerancia.
- Excluir socios cuya tolerancia sea NULL.
- Calcular la brecha como saldo menos tolerancia.
- Utilizar la fecha de corte definida para obtener resultados reproducibles.

Dependencias: H4 y H5.

#### H7 — Panel ordenado por brecha

**Como** secretaria,  
**quiero** visualizar un panel con los socios que superaron su tolerancia, ordenados por brecha descendente,  
**para** priorizar la gestión de cobros según la magnitud de la mora.

Criterios principales:
- Mostrar únicamente socios en alerta.
- Ordenar de mayor a menor brecha.
- Excluir tolerancias NULL.
- Excluir socios cuyo saldo sea igual a su tolerancia.
- Mostrar identificación, nombre, cuotas vencidas impagas, tolerancia y brecha.

Dependencia: H6.

#### H8 — Resumen de alertas y brecha total

**Como** secretaria,  
**quiero** consultar un resumen del número de socios en alerta y la brecha total de cuotas,  
**para** conocer la magnitud de la mora que requiere gestión de cobro.

Criterios principales:
- Mostrar el número de socios en alerta.
- Sumar las brechas individuales.
- Mostrar cero socios y brecha total cero cuando no existan alertas.
- Excluir socios con tolerancia NULL.
- Mantener coincidencia con el panel y la consulta SQL de alertas.

Dependencia: H6.

## 6. Historias técnicas y complementarias

Las siguientes historias amplían el funcionamiento del producto y se documentan por separado de las historias H1–H8.

| ID | Nombre | Objetivo |
|---|---|---|
| HU-T01 | Autenticación y autorización por roles | Proteger el acceso al sistema y restringir las operaciones según el rol. |
| HU-T02 | Administración de cuentas y roles | Permitir al administrador gestionar las cuentas y asignar permisos. |
| HU-T03 | Invitación y activación de cuentas | Permitir que los usuarios invitados establezcan su propia contraseña mediante un enlace enviado por correo. |
| HU-T04 | Verificación del correo electrónico | Confirmar que la dirección de correo del usuario ha sido verificada. |
| HU-T05 | Recuperación de contraseña | Permitir restablecer la contraseña mediante un enlace enviado al correo registrado. |
| HU-T06 | Notificaciones de mora mediante Brevo | Enviar avisos informativos a los socios que presentan mora. |
| HU-T07 | Trazabilidad y control de correos | Registrar los intentos y resultados de envío para facilitar el seguimiento. |
| HU-S01 | Espacio privado del socio | Permitir que el socio consulte exclusivamente su propia información. |

Los criterios completos de estas historias se encuentran en `historias-complementarias.md`.

## 7. Elementos de documentación

| ID | Elemento | Resultado esperado |
|---|---|---|
| DOC-01 | Diagramas UML | Nueve diagramas con fuentes editables PlantUML y sus respectivas representaciones. |
| DOC-02 | Documentación técnica | Visión, alcance, requisitos, reglas de negocio, arquitectura y seguridad. |
| DOC-03 | Documentación Scrum | Product Backlog, objetivos de Sprint, historias y Definition of Done. |
| DOC-04 | Plan de pruebas | Casos de prueba, dataset dorado y resultados verificables. |
| DOC-05 | Manual de usuario | Instrucciones de uso para Administrador, Secretaria y Socio. |
| DOC-06 | README | Descripción del proyecto, tecnologías, requisitos e instrucciones de ejecución. |
| DOC-07 | Evidencias y presentación | Capturas, commits y video de demostración. |

## 8. Dependencias funcionales

El desarrollo sigue la secuencia de dependencias siguiente:

1. La autenticación y autorización permiten proteger las operaciones del sistema.
2. El registro de socios proporciona el maestro necesario para emitir cuotas.
3. La emisión de cuotas genera las obligaciones que posteriormente pueden pagarse.
4. El registro de pagos permite identificar qué cuotas continúan impagas.
5. La consulta de saldo calcula las cuotas vencidas e impagas.
6. La configuración de tolerancia establece el umbral individual.
7. La consulta de alertas compara el saldo con el umbral.
8. El panel organiza los socios en alerta según su brecha.
9. El resumen presenta la cantidad de socios en alerta y la brecha total.

## 9. Reglas de negocio transversales

| Código | Regla |
|---|---|
| RN-01 | El saldo se deriva de los registros de cuotas y pagos; no se almacena ni modifica manualmente. |
| RN-02 | Una operación inválida se rechaza sin dejar registros parciales ni alterar el saldo. |
| RN-03 | Las cantidades y fechas deben cumplir las validaciones definidas. |
| RN-04 | La alerta se genera únicamente cuando las cuotas vencidas impagas superan estrictamente la tolerancia. |
| RN-05 | Si la tolerancia es NULL, no se genera alerta. |

## 10. Definition of Ready (DoR)

Una historia está preparada para su desarrollo cuando:

- Tiene un identificador único.
- Tiene un objetivo expresado desde la perspectiva del usuario.
- Cuenta con criterios de aceptación comprensibles y verificables.
- Se conocen sus dependencias.
- Se identifica la información que necesita consultar o modificar.
- Se conocen las reglas de negocio relacionadas.
- Puede ser probada mediante uno o más escenarios.

## 11. Definition of Done (DoD)

Una historia se considera terminada cuando:

- Cumple el objetivo y los criterios de aceptación.
- La funcionalidad está implementada en la aplicación.
- Se aplican las validaciones correspondientes.
- Se respetan las reglas de negocio.
- Los permisos se verifican en el servidor.
- La persistencia en PostgreSQL funciona correctamente cuando corresponde.
- Se ejecutan pruebas funcionales y de los escenarios inválidos.
- No se conocen regresiones que afecten las funcionalidades existentes.
- La aplicación compila correctamente.
- El código está integrado en Git.
- La documentación y las evidencias correspondientes están actualizadas.

## 12. Criterios de priorización

La priorización se realiza considerando:

- Valor para la decisión de cobranza.
- Dependencia con otras funcionalidades.
- Necesidad de mantener la integridad de la información.
- Seguridad y protección de datos.
- Importancia para demostrar el patrón Saldo–Umbral–Alerta.
- Tiempo disponible para desarrollar y verificar el producto.

Las historias H1–H8 conservan su identificación y alcance. Las funcionalidades técnicas y complementarias se incorporan como elementos adicionales, sin sustituir las historias de negocio obligatorias.

## 13. Estado general del Product Backlog

El Product Backlog constituye el registro de funcionalidades del producto. Su estado se actualiza conforme se implementan, prueban y aceptan los elementos.

Las historias H1–H8 fueron desarrolladas en los dos Sprints principales. Las funcionalidades complementarias de autenticación, activación, correo electrónico y espacio privado fueron incorporadas al producto como ampliaciones. La documentación, los diagramas y las evidencias forman parte del trabajo de cierre y entrega académica.