# Visión y alcance del producto
## Club Deportivo — Sistema de gestión de cuotas en mora y apoyo a decisiones

**Proyecto:** P-07  
**Asignatura:** SIS-0321 · Sistemas de Información II  
**Docente:** Msc. Lic. Andrés Grover Albino Chambi  
**Metodología:** Aprendizaje Basado en Proyectos (ABP) · Scrum personal  
**Periodo del proyecto:** 07/12/2026 al 23/12/2026  
**Ubicación:** La Paz – Bolivia  
**Versión:** 1.0  

## 1. Visión del producto

Desarrollar un sistema de información web para un club deportivo que permita administrar socios, cuotas y pagos, y transformar estos registros en indicadores que ayuden a identificar diariamente a los socios que superaron su tolerancia de cuotas vencidas e impagas.

El sistema implementa el patrón de apoyo a decisiones **Saldo – Umbral – Alerta (SUA)**. El saldo se obtiene a partir de las cuotas vencidas que no tienen un pago asociado; el umbral corresponde a la tolerancia individual configurada para cada socio; y la alerta se genera cuando el saldo supera estrictamente ese umbral.

La información se presenta mediante consultas, alertas, brechas y resúmenes para facilitar la gestión de cobranza por parte de la secretaria.

### 1.1. Pregunta principal del proyecto

> **¿A qué socios debo gestionar HOY el cobro de cuotas?**

Esta pregunta representa la necesidad de información que orienta el desarrollo del sistema y la construcción de sus indicadores.

### 1.2. Problema identificado

La gestión manual de cuotas puede dificultar el seguimiento de vencimientos, la verificación de pagos y la identificación oportuna de socios con mora.

Cuando la información se encuentra dispersa o no existe un mecanismo uniforme de cálculo, pueden presentarse dificultades como:

- Desconocer cuántas cuotas vencidas e impagas tiene cada socio.
- No identificar oportunamente a los socios que superaron su tolerancia.
- Tener dificultades para priorizar las gestiones de cobranza.
- Registrar pagos duplicados para una misma cuota.
- Mantener saldos desactualizados o calcularlos manualmente.
- Carecer de un resumen general que permita conocer la situación de mora del club.

El producto busca resolver estas dificultades mediante información centralizada, reglas de negocio explícitas y consultas SQL reproducibles.

## 2. Objetivos del producto

### 2.1. Objetivo general — Product Goal

Desarrollar un sistema de información que permita a la secretaria del club deportivo identificar diariamente a los socios que superaron su tolerancia de cuotas vencidas e impagas, mediante el registro integrado de socios, cuotas y pagos en una base de datos relacional, proporcionando saldos derivados, alertas y brechas que respalden la gestión de cobranza.

### 2.2. Objetivos específicos

1. Registrar y administrar la información básica de los socios.
2. Emitir cuotas asociadas a un socio, con su período y fecha de vencimiento.
3. Registrar pagos vinculados a cuotas pendientes y rechazar pagos duplicados.
4. Calcular las cuotas vencidas e impagas a partir de los registros de cuotas y pagos, sin almacenar el saldo como dato editable.
5. Permitir configurar la tolerancia individual de cuotas impagas.
6. Identificar a los socios que superaron su tolerancia.
7. Calcular la brecha de mora y ordenar los casos para apoyar la priorización de cobranza.
8. Presentar un resumen general de socios en alerta y brecha total.
9. Proteger el acceso mediante autenticación y autorización por roles.
10. Permitir que cada socio consulte únicamente su propia información.
11. Incorporar el correo electrónico como canal complementario para invitaciones, verificación de cuentas y comunicaciones relacionadas con la mora.

## 3. Alcance del producto

### 3.1. Alcance funcional

El producto contempla las siguientes áreas funcionales:

| Área | Funcionalidades |
|---|---|
| Gestión de socios | Registrar, consultar y actualizar los datos básicos de los socios. |
| Gestión de cuotas | Emitir cuotas asociadas a un socio, período y fecha de vencimiento; consultar las cuotas registradas. |
| Gestión de pagos | Registrar pagos de cuotas pendientes y evitar que una misma cuota tenga más de un pago. |
| Consulta de saldos | Calcular la cantidad de cuotas vencidas e impagas desde los registros de cuotas y pagos. |
| Configuración de tolerancia | Establecer el número máximo de cuotas vencidas e impagas permitido para cada socio. |
| Alertas de mora | Identificar a los socios cuyo saldo supera estrictamente su tolerancia. |
| Priorización de cobranza | Mostrar los socios en alerta ordenados por brecha de mora descendente. |
| Resumen de mora | Mostrar la cantidad de socios en alerta y la brecha total. |
| Autenticación y seguridad | Permitir inicio y cierre de sesión y proteger las operaciones según el rol. |
| Administración de usuarios | Gestionar cuentas, activación y asignación de roles. |
| Espacio privado del socio | Permitir consultar el perfil, cuotas, pagos y situación personal. |
| Correo electrónico | Enviar invitaciones, mensajes de verificación y comunicaciones relacionadas con la gestión de mora mediante Brevo. |

### 3.2. Alcance del DSS: patrón Saldo – Umbral – Alerta

El núcleo del producto es el apoyo a decisiones de cobranza.

| Elemento | Descripción | Fuente |
|---|---|---|
| Maestro | Información de cada socio y su tolerancia individual. | `Socios` |
| Evento | Registro de cuotas emitidas y pagos realizados. | `Cuotas` y `Pagos` |
| Saldo | Cantidad de cuotas vencidas que no tienen un pago asociado. | `v_saldo_socios` |
| Umbral | Cantidad máxima de cuotas vencidas e impagas permitida para el socio. | `Socios` |
| Alerta | Identificación de socios cuyo saldo supera la tolerancia. | `v_alertas_mora` |
| Brecha | Diferencia entre el saldo y la tolerancia para los socios en alerta. | `v_alertas_mora` |
| Resumen | Cantidad de socios en alerta y brecha total. | `v_resumen_mora` |

**Regla principal de decisión:**

```text
cuotas_vencidas_impagas > cuotas_tolerancia
```

La comparación es estricta. La igualdad no genera alerta y una tolerancia `NULL` tampoco genera alerta.

El sistema apoya la decisión, pero no ejecuta automáticamente la cobranza.

### 3.3. Actores y responsabilidades

| Actor | Responsabilidad | Permisos principales | Restricciones |
|---|---|---|---|
| Secretaria | Gestionar las operaciones de socios, cuotas, pagos y cobranza. | Registrar y consultar socios; emitir cuotas; registrar pagos; consultar saldos, tolerancias, alertas y resúmenes. | No administra roles; no modifica saldos derivados; no puede registrar un segundo pago para una cuota ya pagada. |
| Socio | Consultar su propia situación dentro del club. | Iniciar sesión; consultar su perfil, cuotas, pagos y estado personal. | Solo accede a sus propios datos; no emite cuotas, no registra pagos y no consulta el panel general de mora. |
| Administrador | Administrar las cuentas y la seguridad de acceso. | Crear, consultar, actualizar, activar o desactivar cuentas y asignar roles. | No realiza las operaciones ordinarias de cobranza ni modifica pagos o saldos para alterar indicadores. |

La cuenta de usuario y el registro de socio son conceptos diferentes. La cuenta de usuario controla las credenciales y el rol; el registro de socio contiene los datos del miembro del club. Una cuenta con rol Socio se vincula con un único registro de socio. Las cuentas de Secretaria y Administrador no requieren esa vinculación.

## 4. Reglas de negocio principales

| Código | Regla | Aplicación |
|---|---|---|
| RN-01 | Saldo derivado. | El saldo se calcula desde las cuotas y los pagos; no se almacena ni se edita manualmente. |
| RN-02 | Rechazo de operaciones inválidas. | No se permite registrar un segundo pago para una cuota que ya tiene un pago asociado. |
| RN-03 | Cantidades y fechas válidas. | Las cantidades deben ser mayores a cero cuando corresponda y las fechas deben cumplir las validaciones establecidas. |
| RN-04 | Comparación estricta del umbral. | La alerta se genera únicamente cuando `cuotas_vencidas_impagas > cuotas_tolerancia`. |
| RN-05 | Tolerancia no configurada. | Si la tolerancia es `NULL`, no se genera alerta. |

### 4.1. Definición del saldo

Una cuota se considera vencida e impaga cuando su fecha de vencimiento es anterior o igual a la fecha de corte de la consulta y no existe un pago asociado.

El saldo de un socio corresponde al conteo de las cuotas que cumplen estas condiciones.

La fecha de corte utilizada para el dataset dorado y las pruebas reproducibles es:

**21/12/2026.**

La fecha de corte fija permite comparar los resultados del sistema con el cálculo manual documentado, sin depender de la fecha en la que se ejecute una demostración.

### 4.2. Restricciones de integridad

- Cada cuota debe pertenecer a un socio existente.
- Un socio no puede tener dos cuotas correspondientes al mismo período.
- Cada pago debe estar asociado a una cuota existente.
- Una cuota puede tener como máximo un pago registrado.
- La tolerancia debe ser un número entero no negativo o permanecer en `NULL`.
- El saldo no debe almacenarse como un valor que pueda modificarse manualmente.

## 5. Alcance de los incrementos Scrum

### 5.1. Sprint 1 — Registro y control de operaciones básicas

**Sprint Goal:** Construir un primer incremento funcional que permita a la secretaria registrar socios, emitir cuotas, registrar pagos con rechazo de duplicados y consultar el saldo derivado desde PostgreSQL, mediante una interfaz web protegida por autenticación y roles.

| ID | Historia | Resultado esperado |
|---|---|---|
| HU-T01 | Autenticación y autorización por roles. | Acceso autenticado y operaciones protegidas según permisos. |
| H1 | Registrar socios. | Padrón de socios con identificación única. |
| H2 | Emitir cuotas. | Cuotas asociadas a socios y períodos. |
| H3 | Registrar pagos. | Registro de pago único por cuota y rechazo de duplicados. |
| H4 | Consultar saldo derivado. | Consulta de cuotas vencidas e impagas calculadas desde los eventos. |

La autenticación es trabajo habilitador y transversal: permite proteger las operaciones desde el inicio, sin reemplazar las historias de negocio H1–H4.

### 5.2. Sprint 2 — Umbral, alertas y apoyo a decisiones

**Sprint Goal:** Completar el patrón Saldo–Umbral–Alerta para que la secretaria pueda identificar, priorizar y analizar a los socios que superaron su tolerancia de cuotas vencidas e impagas.

| ID | Historia | Resultado esperado |
|---|---|---|
| H5 | Configurar tolerancia. | Cada socio puede tener un umbral individual. |
| H6 | Consultar alertas. | Identificación de socios que superaron su tolerancia y cálculo de brecha. |
| H7 | Panel ordenado por brecha. | Presentación de los casos en orden descendente de brecha. |
| H8 | Resumen de mora. | Cantidad de socios en alerta y brecha total. |

### 5.3. Funcionalidades complementarias

Además de las ocho historias de negocio, el sistema contempla funcionalidades técnicas y complementarias:

- Administración de cuentas y asignación de roles.
- Invitación y activación de cuentas de socios.
- Verificación de correo electrónico.
- Recuperación y restablecimiento de contraseña.
- Espacio privado del socio.
- Envío de comunicaciones mediante Brevo.
- Control de resultados de los envíos de correo, según el mecanismo de registro implementado.

Estas funcionalidades complementan el producto y no modifican las reglas de cálculo del DSS.

## 6. Fuera del alcance

El producto no contempla como objetivos principales:

- Pagos en línea mediante pasarelas bancarias.
- Integración directa con entidades financieras.
- Conciliación bancaria automática.
- Aplicación móvil nativa independiente.
- Predicción de mora mediante inteligencia artificial o aprendizaje automático.
- Decisión automática de iniciar acciones de cobranza.
- Modificación manual de los saldos derivados.
- Sustitución del criterio de la secretaria en la gestión de cobros.

El correo electrónico es un canal de comunicación complementario; no reemplaza la información oficial de cuotas y pagos almacenada en la base de datos.

## 7. Requisitos no funcionales

### 7.1. Seguridad

- Cada usuario debe disponer de una cuenta individual.
- Las contraseñas no deben almacenarse en texto plano.
- Las operaciones deben estar protegidas en el servidor mediante autenticación y autorización.
- El socio solo puede consultar información vinculada con su propia cuenta.
- Las claves de conexión, API keys y credenciales de correo deben mantenerse fuera del repositorio.
- Los mensajes de correo no deben incluir información financiera sensible innecesaria.

### 7.2. Integridad y consistencia

- Las restricciones de base de datos deben impedir cuotas duplicadas por socio y período.
- La restricción de pago único por cuota debe impedir pagos duplicados.
- Los saldos y alertas deben calcularse desde los registros operativos.
- Las consultas del dataset dorado deben ser reproducibles mediante una fecha de corte fija.

### 7.3. Usabilidad

- La interfaz debe permitir identificar las operaciones disponibles según el rol.
- Los formularios deben mostrar mensajes de validación comprensibles.
- Los resultados de mora deben presentarse de forma clara para facilitar su interpretación.
- El socio debe disponer de un espacio privado para consultar su información.

### 7.4. Mantenibilidad

- La aplicación debe mantener una separación entre modelos, vistas y controladores.
- Las reglas de negocio no deben depender de la presentación visual.
- Las consultas de saldo y alertas deben centralizarse en vistas SQL.
- El código y la documentación deben mantenerse bajo control de versiones mediante Git y GitHub.

## 8. Arquitectura y tecnologías

La solución se desarrolla como una aplicación web siguiendo el patrón **ASP.NET Core MVC**.

| Componente | Tecnología o herramienta | Responsabilidad |
|---|---|---|
| Aplicación web | ASP.NET Core MVC | Estructura general y flujo de solicitudes. |
| Lenguaje | C# | Lógica de aplicación y reglas de negocio. |
| Interfaz | Razor Views, HTML, CSS y Bootstrap | Presentación e interacción con el usuario. |
| Base de datos | PostgreSQL | Persistencia de socios, cuotas, pagos y cuentas. |
| Acceso a datos | Entity Framework Core y Npgsql | Comunicación entre la aplicación y PostgreSQL. |
| Autenticación | ASP.NET Core Identity | Gestión de cuentas, contraseñas, sesiones y roles. |
| Correo transaccional | Brevo API | Envío de invitaciones y comunicaciones por correo. |
| Apoyo a decisiones | Vistas SQL | Cálculo de saldos, alertas, brechas y resúmenes. |
| Modelado | PlantUML | Elaboración de diagramas UML. |
| Control de versiones | Git y GitHub | Seguimiento de cambios y documentación del proyecto. |
| Entorno de desarrollo | Visual Studio Code y .NET SDK | Edición, compilación y ejecución de la aplicación. |

La arquitectura MVC organiza la presentación y el procesamiento de solicitudes. Entity Framework Core y Npgsql permiten acceder a PostgreSQL, mientras que las vistas SQL centralizan los cálculos del DSS.

ASP.NET Core Identity administra la autenticación y los roles. Brevo se utiliza como proveedor externo de correo transaccional.

## 9. Criterios generales de aceptación del producto

El producto cumple su propósito cuando:

1. La secretaria puede registrar socios y administrar las cuotas correspondientes.
2. El sistema permite registrar pagos y rechaza un segundo pago para la misma cuota.
3. El saldo se calcula desde las cuotas y los pagos, sin edición manual.
4. La tolerancia puede configurarse individualmente para cada socio.
5. Las alertas se generan solo cuando el saldo supera estrictamente la tolerancia.
6. Los socios con tolerancia `NULL` no generan alertas.
7. El panel permite identificar y ordenar los casos por brecha.
8. El resumen presenta la cantidad de socios en alerta y la brecha total.
9. Los usuarios acceden únicamente a las operaciones permitidas por su rol.
10. El socio consulta únicamente su propia información.
11. El dataset dorado produce los resultados esperados con fecha de corte 21/12/2026.
12. Las comunicaciones por correo funcionan como complemento y no alteran los datos ni los cálculos del DSS.

## 10. Dataset dorado y resultado de referencia

Para verificar las reglas de negocio se utiliza el siguiente conjunto de escenarios:

| Socio | Cuotas vencidas impagas | Tolerancia | Comparación | Alerta | Brecha |
|---|---:|---:|---|---|---:|
| A | 3 | 1 | 3 > 1 | Sí | 2 |
| B | 1 | 1 | 1 = 1 | No | No aplica |
| C | 4 | `NULL` | Sin umbral | No | No aplica |

**Resultado esperado:**

- 1 socio en alerta.
- Brecha total de 2 cuotas.
- El socio A es el único caso que debe aparecer en la consulta de alertas.
- El socio B no genera alerta porque existe igualdad entre saldo y tolerancia.
- El socio C no genera alerta porque no tiene tolerancia configurada.

Este conjunto permite comprobar los escenarios de superación del umbral, igualdad y ausencia de umbral.

## 11. Beneficio esperado

El sistema permite pasar de una gestión manual y dispersa de cuotas a un proceso centralizado, verificable y basado en indicadores.

La secretaria puede consultar la situación de cada socio, identificar quiénes superaron su tolerancia y priorizar las gestiones de cobranza utilizando información calculada desde los registros reales del sistema.

De esta manera, el producto no se limita a almacenar datos: los transforma en información útil para apoyar una decisión operativa diaria.