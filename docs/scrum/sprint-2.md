# Sprint 2 — Configuración de tolerancia, alertas y panel de mora

## 1. Información general

| Elemento | Descripción |
|---|---|
| Proyecto | Sistema de información para la gestión de cuotas en mora de un club deportivo |
| Identificador | P-07 |
| Metodología | Scrum personal |
| Sprint | 2 |
| Historias de usuario | H5, H6, H7 y H8 |
| Incremento anterior | Sprint 1: H1–H4 y HU-T01 |
| Tecnología | ASP.NET Core MVC, C#, Razor Views, PostgreSQL, Entity Framework Core, ASP.NET Core Identity y Bootstrap |
| Responsable | Desarrolladora del proyecto |

## 2. Objetivo del Sprint

**Sprint Goal**

Implementar el patrón Saldo–Umbral–Alerta (SUA), permitiendo que la secretaria configure la tolerancia individual de cuotas vencidas de cada socio, consulte las alertas generadas cuando se supera ese límite, visualice un panel de mora ordenado por brecha descendente y consulte un resumen general de socios en alerta y brecha total.

El propósito del Sprint es transformar los registros de cuotas y pagos del Sprint 1 en indicadores útiles para apoyar la gestión diaria de cobranza.

## 3. Alcance del Sprint

El Sprint 2 comprende las cuatro historias de usuario obligatorias H5–H8.

| ID | Historia | Resultado esperado |
|---|---|---|
| H5 | Configurar tolerancia de cuotas | La secretaria puede establecer, consultar y modificar el umbral individual de cada socio. |
| H6 | Consultar alertas y calcular brecha | El sistema identifica a los socios que superaron su tolerancia y calcula su brecha. |
| H7 | Panel de socios en alerta ordenado por brecha | Se visualizan únicamente los socios en alerta, ordenados de mayor a menor brecha. |
| H8 | Resumen de socios en alerta y brecha total | Se muestra la cantidad de socios en alerta y la suma de sus brechas. |

### 3.1 Incluido en el Sprint

- Incorporación de la tolerancia individual en el registro de Socio.
- Edición y consulta de la tolerancia.
- Validación de valores enteros mayores o iguales a cero.
- Conservación del valor NULL cuando no se configura una tolerancia.
- Cálculo de cuotas vencidas e impagas a partir de los registros de Cuota y Pago.
- Identificación de socios que superan estrictamente su tolerancia.
- Cálculo de brecha individual.
- Creación y consulta de la vista SQL de alertas.
- Implementación del panel de mora.
- Ordenamiento descendente por brecha.
- Implementación del resumen de socios en alerta.
- Cálculo de la brecha total.
- Validación con un dataset dorado de tres escenarios.
- Comprobación de que las consultas utilizan una fecha de corte reproducible.
- Integración de los resultados con la interfaz web.

### 3.2 Funcionalidades complementarias

Además de las historias obligatorias del Sprint 2, se completaron funcionalidades complementarias relacionadas con el uso real del sistema:

- Integración con Brevo para el envío de correos electrónicos.
- Invitación de socios para activar sus cuentas.
- Establecimiento de contraseña por parte del socio.
- Confirmación del correo electrónico.
- Recuperación de contraseña mediante correo electrónico.
- Envío de notificaciones de mora a los correos correspondientes.
- Espacio privado del socio para consultar su información.

Estas funcionalidades complementan el producto, pero no sustituyen ni modifican los criterios de aceptación de H5–H8.

## 4. Historias de usuario comprometidas

### H5 — Configurar tolerancia de cuotas

**Historia de usuario**

Como secretaria, quiero configurar la cantidad de cuotas vencidas que puede tolerar cada socio, para establecer el umbral individual que utilizará el sistema al detectar situaciones de mora.

**Criterios de aceptación**

1. Dado que la secretaria ha iniciado sesión y tiene permiso de gestión de socios, cuando selecciona un socio y configura una tolerancia válida mayor o igual a cero, entonces el sistema guarda el nuevo umbral asociado a ese socio.
2. Dado que un socio tiene una tolerancia configurada, cuando la secretaria consulta sus datos, entonces el sistema muestra el valor de tolerancia registrado.
3. Dado que la secretaria deja la tolerancia sin configurar (NULL), cuando guarda los cambios, entonces el sistema conserva el valor nulo y no asigna automáticamente una tolerancia.
4. Dado que la secretaria introduce una tolerancia negativa o un valor inválido, cuando intenta guardar los cambios, entonces el sistema rechaza la operación y muestra un mensaje de validación.
5. Dado que se modifica la tolerancia de un socio, cuando se consulta nuevamente su información, entonces el nuevo valor queda almacenado en PostgreSQL y disponible para el cálculo de alertas.

**Tareas técnicas**

- Incorporar el atributo de tolerancia en la entidad Socio.
- Permitir que el atributo admita NULL.
- Definir la validación para aceptar valores enteros no negativos.
- Incorporar el campo en el formulario de registro o edición del socio.
- Implementar la actualización de la tolerancia desde la interfaz.
- Mostrar la tolerancia almacenada al consultar los datos del socio.
- Verificar la persistencia del cambio en PostgreSQL.
- Comprobar que NULL se conserva y no se reemplaza automáticamente por cero.

**Regla aplicada**

La tolerancia es un parámetro individual del socio. Un valor NULL significa que no se ha configurado un umbral; no debe interpretarse automáticamente como una tolerancia de cero.

### H6 — Consultar alertas y calcular brecha

**Historia de usuario**

Como secretaria, quiero identificar a los socios que superaron su tolerancia de cuotas vencidas e impagas y conocer su brecha, para determinar quiénes requieren gestión de cobro.

**Criterios de aceptación**

1. Dado que un socio tiene tolerancia configurada y sus cuotas vencidas impagas superan ese valor, cuando se consulta el sistema de alertas, entonces el sistema lo identifica como socio en alerta.
2. Dado que un socio tiene cuotas vencidas impagas iguales a su tolerancia, cuando se consulta el sistema de alertas, entonces no se genera una alerta.
3. Dado que un socio tiene tolerancia NULL, cuando se consulta el sistema de alertas, entonces no se genera una alerta para ese socio.
4. Dado que un socio supera su tolerancia, cuando el sistema calcula su brecha, entonces obtiene la diferencia entre las cuotas vencidas impagas y la tolerancia configurada.
5. Dado que un socio no supera su tolerancia o no tiene tolerancia configurada, cuando se consulta su brecha, entonces no se considera una brecha positiva de mora.
6. Dado que se consulta el sistema utilizando la fecha de corte definida, cuando se calculan las alertas, entonces los resultados son reproducibles y no dependen de la fecha actual del equipo.

**Tareas técnicas**

- Recuperar el saldo derivado implementado en el Sprint 1.
- Relacionar el saldo con la tolerancia individual de cada socio.
- Aplicar la condición estricta de alerta.
- Excluir los registros cuya tolerancia sea NULL.
- Calcular la brecha individual.
- Crear o actualizar la vista SQL de alertas.
- Definir una fecha de corte fija para el dataset de demostración.
- Crear el modelo de lectura de alertas.
- Implementar la consulta desde ASP.NET Core MVC.
- Verificar los resultados mediante consultas SQL y cálculos manuales.

**Regla de cálculo**

\[
\text{Alerta} =
\text{Cuotas vencidas impagas} > \text{Tolerancia}
\]

\[
\text{Brecha} =
\text{Cuotas vencidas impagas} - \text{Tolerancia}
\]

La alerta se genera únicamente cuando la comparación es verdadera y la tolerancia está configurada.

**Reglas de negocio aplicadas**

- RN-01: el saldo continúa siendo derivado desde Cuota y Pago.
- RN-04: la alerta se genera únicamente cuando se supera estrictamente la tolerancia.
- RN-05: si la tolerancia es NULL, no se genera alerta.

### H7 — Panel de socios en alerta ordenado por brecha

**Historia de usuario**

Como secretaria, quiero visualizar un panel con los socios que superaron su tolerancia, ordenados por brecha descendente, para priorizar la gestión de cobros según la magnitud de la mora.

**Criterios de aceptación**

1. Dado que existen socios en alerta, cuando la secretaria accede al panel, entonces el sistema muestra únicamente los socios que superaron su tolerancia.
2. Dado que existen varios socios en alerta, cuando se muestra el panel, entonces los registros aparecen ordenados de mayor a menor brecha.
3. Dado que un socio tiene una tolerancia igual a NULL, cuando se consulta el panel, entonces no aparece entre los socios en alerta.
4. Dado que un socio tiene cuotas vencidas impagas iguales a su tolerancia, cuando se consulta el panel, entonces no aparece entre los socios en alerta.
5. Dado que el panel presenta un socio en alerta, cuando se consulta su información, entonces muestra su identificación, nombre, cuotas vencidas impagas, tolerancia y brecha.

**Tareas técnicas**

- Implementar el controlador del panel de mora.
- Consultar los registros de la vista SQL de alertas.
- Filtrar exclusivamente los socios que superan la tolerancia.
- Ordenar los registros por brecha de forma descendente.
- Incorporar la identificación y el nombre del socio.
- Mostrar las cuotas vencidas e impagas.
- Mostrar la tolerancia configurada.
- Mostrar la brecha individual.
- Diseñar la vista web del panel.
- Verificar que los registros coincidan con la consulta SQL.

**Criterio de priorización**

La brecha permite conocer cuántas cuotas vencidas impagas exceden la tolerancia del socio. Por ello, el panel ordena los registros de mayor a menor brecha para facilitar la priorización de la gestión de cobranza.

### H8 — Resumen de socios en alerta y brecha total

**Historia de usuario**

Como secretaria, quiero consultar un resumen del número de socios en alerta y la brecha total de cuotas, para conocer la magnitud de la mora que requiere gestión de cobro.

**Criterios de aceptación**

1. Dado que existen socios que superaron su tolerancia, cuando la secretaria consulta el resumen, entonces el sistema muestra la cantidad de socios en alerta.
2. Dado que existen socios en alerta con diferentes brechas, cuando se calcula el resumen, entonces el sistema suma las brechas individuales y muestra la brecha total.
3. Dado que ningún socio supera su tolerancia, cuando se consulta el resumen, entonces el sistema muestra cero socios en alerta y brecha total cero.
4. Dado que existen socios con tolerancia NULL, cuando se calcula el resumen, entonces esos socios no se contabilizan como alertas ni aportan a la brecha total.
5. Dado que se consulta el resumen con la fecha de corte definida, cuando se ejecuta el cálculo, entonces los resultados coinciden con el panel y con la consulta SQL de alertas.

**Tareas técnicas**

- Implementar el controlador del resumen.
- Consultar la vista SQL de alertas.
- Calcular la cantidad de socios en alerta.
- Calcular la suma de las brechas individuales.
- Controlar el resultado cuando no existen alertas.
- Mostrar los indicadores en la interfaz.
- Verificar que los datos coincidan con el panel de mora.
- Comparar los indicadores con el cálculo manual del dataset dorado.

**Fórmulas**

\[
\text{Socios en alerta} = COUNT(\text{registros de alerta})
\]

\[
\text{Brecha total} = \sum \text{brechas individuales}
\]

El resumen utiliza los mismos registros de alertas que el panel. De esta manera se mantiene una única fuente de información para ambos resultados.

## 5. Patrón Saldo–Umbral–Alerta (SUA)

El Sprint 2 completa el patrón central del sistema:

| Elemento | Significado | Fuente |
|---|---|---|
| Saldo | Cantidad de cuotas vencidas e impagas de un socio. | Vista SQL de saldos. |
| Umbral | Cantidad de cuotas que puede tolerar el socio. | Atributo de tolerancia de Socio. |
| Alerta | Indica si el socio superó su tolerancia. | Vista SQL de alertas. |
| Brecha | Diferencia entre el saldo y la tolerancia cuando existe alerta. | Cálculo derivado. |

### 5.1 Flujo de cálculo

1. El sistema consulta las cuotas registradas para cada socio.
2. Identifica cuáles están vencidas según la fecha de corte.
3. Excluye las cuotas que tienen un pago asociado.
4. Cuenta las cuotas vencidas e impagas.
5. Recupera la tolerancia individual del socio.
6. Compara el saldo con la tolerancia.
7. Si el saldo supera estrictamente la tolerancia, genera una alerta.
8. Calcula la brecha individual.
9. El panel ordena los socios en alerta por brecha descendente.
10. El resumen calcula la cantidad de socios en alerta y la brecha total.

### 5.2 Reglas de negocio

| Código | Regla | Aplicación |
|---|---|---|
| RN-01 | Saldo derivado. | El conteo se obtiene de Cuota y Pago. |
| RN-02 | Operación inválida rechazada. | Se mantiene la prevención de pagos duplicados. |
| RN-03 | Datos válidos. | La tolerancia debe ser un entero no negativo cuando se configura. |
| RN-04 | Comparación estricta. | Solo se genera alerta cuando saldo > tolerancia. |
| RN-05 | Tolerancia NULL. | No se genera alerta ni se suma brecha para ese socio. |

## 6. Dataset dorado y validación de resultados

Para verificar el patrón SUA se utiliza un conjunto de datos de demostración con tres escenarios.

**Fecha de corte de las pruebas: 21/12/2026.**

| Socio | Cuotas vencidas impagas | Tolerancia | Comparación | Alerta | Brecha |
|---|---:|---:|---|---|---:|
| A | 3 | 1 | 3 > 1 | Sí | 2 |
| B | 1 | 1 | 1 = 1 | No | No aplica |
| C | 4 | NULL | Sin umbral | No | No aplica |

### 6.1 Construcción de los escenarios

**Socio A**

- Tres cuotas vencidas e impagas.
- Tolerancia configurada en 1.
- El saldo supera la tolerancia.
- El sistema genera una alerta.
- La brecha es 3 − 1 = 2.

**Socio B**

- Una cuota vencida e impaga.
- Tolerancia configurada en 1.
- El saldo es igual a la tolerancia.
- El sistema no genera una alerta.

**Socio C**

- Cuatro cuotas vencidas e impagas.
- Tolerancia sin configurar (NULL).
- El sistema no genera una alerta.
- El socio no aporta a la brecha total.

### 6.2 Resultado esperado

- Socios en alerta: **1**.
- Brecha total: **2**.
- Único socio en el panel: **Socio A**.

Este conjunto de datos permite demostrar los tres comportamientos fundamentales: alerta por superación, ausencia de alerta por igualdad y ausencia de alerta por tolerancia NULL.

La cuota adicional correspondiente a enero de 2027, registrada y pagada anticipadamente, no modifica el resultado de la demostración al 21/12/2026 porque su vencimiento es posterior a la fecha de corte.

## 7. Estrategia de pruebas del Sprint

| Código | Prueba | Resultado esperado |
|---|---|---|
| P12 | Configurar tolerancia igual a cero. | El sistema acepta y guarda el valor. |
| P13 | Configurar tolerancia positiva. | El sistema guarda el nuevo umbral. |
| P14 | Dejar la tolerancia sin configurar. | El sistema conserva NULL. |
| P15 | Introducir una tolerancia negativa. | El sistema rechaza el valor y muestra validación. |
| P16 | Consultar un socio con tolerancia configurada. | Se muestra el valor almacenado. |
| P17 | Consultar un socio cuyo saldo supera la tolerancia. | Se genera una alerta. |
| P18 | Consultar un socio cuyo saldo es igual a la tolerancia. | No se genera alerta. |
| P19 | Consultar un socio con tolerancia NULL. | No se genera alerta. |
| P20 | Calcular la brecha de un socio en alerta. | Se obtiene saldo menos tolerancia. |
| P21 | Consultar el panel con varios socios en alerta. | Se ordena por brecha descendente. |
| P22 | Consultar el resumen con socios en alerta. | Se muestra el conteo y la brecha total correctos. |
| P23 | Consultar el resumen sin socios en alerta. | Se muestran cero socios y brecha total cero. |
| P24 | Comparar panel y resumen con la vista SQL. | Los resultados coinciden. |
| P25 | Ejecutar las consultas con la fecha de corte definida. | Los resultados son reproducibles. |

## 8. Resultados de las pruebas del dataset dorado

Las verificaciones realizadas sobre los registros de demostración produjeron los siguientes resultados:

| Comprobación | Resultado obtenido |
|---|---|
| Socio A: tres cuotas impagas y tolerancia uno. | Aparece en alerta. |
| Socio A: brecha individual. | 2 cuotas. |
| Socio B: una cuota impaga y tolerancia uno. | No aparece en alerta. |
| Socio C: cuatro cuotas impagas y tolerancia NULL. | No aparece en alerta. |
| Panel de mora. | Muestra únicamente al Socio A. |
| Ordenamiento del panel. | Ordenado por brecha descendente. |
| Resumen de socios en alerta. | 1 socio. |
| Brecha total. | 2 cuotas. |

Los resultados coinciden con el cálculo manual y con las reglas de negocio definidas para el sistema.

## 9. Funcionalidades complementarias: correo electrónico y espacio privado del socio

Como ampliación del producto, se incorporaron funcionalidades para mejorar la comunicación y el acceso de los socios.

### 9.1 Integración con Brevo

Se implementó un servicio de correo electrónico utilizando Brevo para enviar mensajes desde la aplicación ASP.NET Core.

Funcionalidades incorporadas:

- Configuración del servicio de correo.
- Envío de invitaciones a socios.
- Activación de cuentas.
- Establecimiento de contraseña por parte del socio.
- Confirmación del correo electrónico.
- Recuperación de contraseña.
- Envío de notificaciones de mora.

El proceso de invitación permite crear la cuenta del socio, asignar el rol correspondiente y enviar un enlace para que el propio usuario establezca su contraseña.

**Consideración de seguridad:** las claves y credenciales del servicio de correo se mantienen fuera del repositorio. Los correos son informativos y no reemplazan las consultas de PostgreSQL para determinar la situación real de mora.

### 9.2 Espacio privado del socio

Se incorporó un espacio privado para que cada socio pueda consultar su propia información.

El acceso se encuentra protegido mediante autenticación y autorización. La cuenta del socio se vincula con su registro correspondiente y las consultas se limitan a sus propios datos.

El socio no tiene permisos para gestionar cuotas, registrar pagos ni consultar el panel general de cobranza.

## 10. Seguridad y autorización

Las operaciones del sistema se encuentran organizadas según los siguientes roles:

| Rol | Responsabilidades principales |
|---|---|
| Administrador | Administrar cuentas de usuario y asignación de roles. |
| Secretaria | Gestionar socios, cuotas, pagos, tolerancias, alertas y resúmenes. |
| Socio | Consultar únicamente su perfil, cuotas y pagos propios. |

Las restricciones de acceso se implementan en el servidor mediante autenticación y autorización por roles. La interfaz no constituye el único mecanismo de protección.

## 11. Definición de Terminado (Definition of Done)

Una historia del Sprint 2 se considera terminada cuando:

- Cumple su objetivo y todos sus criterios de aceptación.
- La funcionalidad está implementada en ASP.NET Core MVC.
- Los datos se consultan o guardan correctamente en PostgreSQL.
- La tolerancia admite valores enteros no negativos y NULL.
- La condición de alerta utiliza una comparación estricta.
- La brecha se calcula a partir del saldo y la tolerancia.
- El panel muestra únicamente socios en alerta.
- El panel está ordenado por brecha descendente.
- El resumen coincide con los resultados del panel y de la consulta SQL.
- Se verifican los tres escenarios del dataset dorado.
- Se respeta la fecha de corte definida para las pruebas.
- Se aplican las restricciones de acceso correspondientes.
- La interfaz permite consultar los resultados.
- Se conserva evidencia de las pruebas realizadas.
- El código está integrado en el repositorio del proyecto.

## 12. Evidencias del Sprint

Las evidencias que respaldan el incremento son:

1. Captura del formulario de configuración de tolerancia.
2. Captura de un socio con tolerancia configurada.
3. Evidencia de un socio con tolerancia NULL.
4. Evidencia de validación de tolerancia negativa.
5. Captura de la consulta de alertas.
6. Captura del panel de socios en mora.
7. Captura del panel mostrando al Socio A.
8. Captura del resumen de socios en alerta.
9. Evidencia del resultado de un socio con saldo igual a su tolerancia.
10. Evidencia de un socio con tolerancia NULL que no aparece en alertas.
11. Captura de la consulta SQL de alertas.
12. Evidencia de la recepción de correos enviados mediante Brevo.
13. Captura del proceso de invitación y activación de un socio.
14. Captura del espacio privado del socio.
15. Historial de commits del repositorio GitHub.

## 13. Organización Scrum personal

Al tratarse de un proyecto individual, se asumieron las responsabilidades de los roles Scrum de la siguiente manera:

| Rol | Responsabilidad |
|---|---|
| Product Owner | Priorizar H5–H8 y verificar que los resultados respondan a la necesidad de cobranza. |
| Scrum Master | Organizar las actividades, revisar el avance e identificar impedimentos. |
| Developer | Implementar las funcionalidades, consultas SQL, interfaz y pruebas. |
| Revisor cruzado | Solicitar observaciones al docente o a un compañero cuando corresponda. |

### 13.1 Seguimiento del trabajo

El trabajo se organizó de acuerdo con las dependencias funcionales:

1. Configuración y persistencia de la tolerancia individual (H5).
2. Consulta de alertas y cálculo de brecha (H6).
3. Construcción del panel ordenado por brecha (H7).
4. Construcción del resumen de mora (H8).
5. Validación integral con el dataset dorado.
6. Integración de funcionalidades complementarias y preparación de evidencias.

## 14. Riesgos e impedimentos considerados

| Riesgo o impedimento | Tratamiento aplicado |
|---|---|
| Confundir una tolerancia NULL con cero. | Mantener la diferencia entre un umbral no configurado y un umbral igual a cero. |
| Generar alertas cuando el saldo es igual a la tolerancia. | Aplicar una comparación estricta mayor que. |
| Mostrar resultados diferentes entre el panel y el resumen. | Utilizar la misma fuente SQL de alertas. |
| Depender de la fecha actual del equipo para las pruebas. | Mantener una fecha de corte fija para el dataset de demostración. |
| Modificar manualmente el saldo. | Calcularlo desde las cuotas y los pagos registrados. |
| Que un fallo de correo altere los indicadores. | Mantener las notificaciones separadas de las consultas de mora. |
| Acceso de un socio a información ajena. | Aplicar autorización y filtrar las consultas por la cuenta autenticada. |

## 15. Resultado y cierre del Sprint

El Sprint 2 permitió completar el patrón Saldo–Umbral–Alerta del sistema de información.

La secretaria puede configurar la tolerancia individual de los socios, consultar quiénes superaron ese límite, conocer la brecha de cada caso y visualizar un resumen de la situación general de mora.

La validación con el dataset dorado confirmó los tres escenarios previstos:

- Un socio que supera la tolerancia genera una alerta.
- Un socio cuyo saldo es igual a la tolerancia no genera una alerta.
- Un socio con tolerancia NULL no genera una alerta.

En el escenario de demostración, el panel identifica únicamente al Socio A, con tres cuotas vencidas e impagas, una tolerancia de una cuota y una brecha de dos cuotas. El resumen presenta un socio en alerta y una brecha total de dos cuotas.

También se completaron funcionalidades complementarias de correo electrónico mediante Brevo y el espacio privado del socio, ampliando las capacidades del producto.

**Estado del Sprint:** H5, H6, H7 y H8 implementadas y verificadas mediante el dataset dorado. Las funcionalidades complementarias de correo e ingreso privado del socio también fueron probadas satisfactoriamente.

## 16. Conclusión general

Con la finalización de este Sprint, el sistema cumple el objetivo principal del proyecto: proporcionar información verificable para responder a la pregunta:

**¿A qué socios debo gestionar HOY el cobro de cuotas?**

La respuesta se obtiene mediante el cálculo del saldo derivado, su comparación con la tolerancia individual y la generación de alertas ordenadas según la brecha.

El sistema no almacena manualmente los indicadores ni toma la decisión final de cobranza. Proporciona información consistente para que la secretaria pueda priorizar y realizar la gestión correspondiente.