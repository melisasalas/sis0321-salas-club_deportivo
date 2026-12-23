# Matriz decisión–indicador–fuente
## Sistema de gestión de cuotas en mora — Club Deportivo

**Proyecto:** P-07  
**Asignatura:** SIS-0321 · Sistemas de Información II  
**Patrón de apoyo a decisiones:** Saldo – Umbral – Alerta (SUA)  
**Responsable de la decisión:** Secretaria  
**Frecuencia de consulta:** Diaria  

---

## 1. Propósito

La matriz decisión–indicador–fuente identifica las decisiones operativas que debe apoyar el sistema, los indicadores necesarios para responderlas, sus fórmulas de cálculo y las fuentes de información que los proporcionan.

El objetivo principal del DSS es responder la pregunta:

> **¿A qué socios debo gestionar HOY el cobro de cuotas?**

El sistema transforma los registros de socios, cuotas y pagos en información útil para la gestión de cobranza. Los indicadores se calculan a partir de los datos persistidos en PostgreSQL y de las vistas SQL correspondientes.

El sistema proporciona información de apoyo. La decisión final de contactar al socio y gestionar el cobro corresponde a la secretaria.

## 2. Matriz de decisión–indicador–fuente

| Decisión | Frecuencia | Responsable | Indicador | Fórmula o criterio | Fuente |
|---|---|---|---|---|---|
| ¿A qué socios debo gestionar el cobro? | Diaria | Secretaria | Socios que superaron la tolerancia | `cuotas_vencidas_impagas > cuotas_tolerancia` | `v_alertas_mora` |
| ¿Cuántas cuotas vencidas e impagas tiene cada socio? | Diaria | Secretaria | Saldo de cuotas vencidas impagas | Conteo de cuotas vencidas que no tienen un pago asociado | `v_saldo_socios` |
| ¿Cuánto supera cada socio su tolerancia? | Diaria | Secretaria | Brecha de mora | `cuotas_vencidas_impagas - cuotas_tolerancia` | `v_alertas_mora` |
| ¿Cuál es la situación general de mora del club? | Diaria | Secretaria | Cantidad de socios en alerta y brecha total | `COUNT(socios_en_alerta)` y `SUM(brecha)` | `v_resumen_mora` |
| ¿Qué socios deben revisarse primero? | Diaria | Secretaria | Prioridad de gestión según brecha | Orden descendente por brecha de mora | `v_alertas_mora` |
| ¿La tolerancia de un socio está configurada? | Cuando se registra o actualiza un socio | Secretaria | Valor de tolerancia individual | Valor entero configurado o `NULL` | Tabla `Socios` |
| ¿Una cuota ya fue pagada? | Cada vez que se registra o consulta un pago | Secretaria | Existencia de un pago asociado a la cuota | Existencia de un registro en `Pagos` para la cuota | Tablas `Cuotas` y `Pagos` |

## 3. Definición de los indicadores

### 3.1. Saldo de cuotas vencidas e impagas

Representa la cantidad de cuotas de un socio cuyo vencimiento es anterior o igual a la fecha de corte y que no tienen un pago asociado.

**Fórmula conceptual:**

```text
Saldo = COUNT(cuotas vencidas sin pago asociado)
```

**Condiciones:**
- La fecha de vencimiento debe ser menor o igual a la fecha de corte.
- La cuota no debe tener un pago asociado.
- El saldo se calcula desde los registros de `Cuotas` y `Pagos`.
- El saldo no se almacena como un campo editable.

**Fuente:** `v_saldo_socios`.

### 3.2. Tolerancia individual

Representa la cantidad máxima de cuotas vencidas e impagas que el socio puede mantener antes de generar una alerta.

**Fuente:** atributo de tolerancia de la entidad `Socio`, persistido en la tabla `Socios`.

**Condiciones:**
- La tolerancia puede ser un número entero no negativo.
- Puede permanecer en `NULL` cuando todavía no se haya configurado.
- Una tolerancia `NULL` no genera una alerta.

### 3.3. Alerta de mora

Identifica a los socios cuyo saldo de cuotas vencidas e impagas supera estrictamente su tolerancia.

**Regla:**

```text
Si cuotas_vencidas_impagas > cuotas_tolerancia:
    Generar alerta
En caso contrario:
    No generar alerta
```

**Fuente:** `v_alertas_mora`.

La comparación es estricta: si el saldo es igual a la tolerancia, no se genera una alerta.

### 3.4. Brecha de mora

Indica cuántas cuotas vencidas e impagas exceden la tolerancia configurada.

**Fórmula:**

```text
Brecha = cuotas_vencidas_impagas - cuotas_tolerancia
```

La brecha se interpreta para los socios que superaron la tolerancia. Los socios sin alerta no deben considerarse casos positivos de brecha.

**Fuente:** `v_alertas_mora`.

### 3.5. Resumen general de mora

Presenta una visión consolidada de la situación de mora del club.

**Indicadores:**

```text
Total de socios en alerta = COUNT(socios en alerta)

Brecha total = SUM(brecha de los socios en alerta)
```

**Fuente:** `v_resumen_mora`.

### 3.6. Prioridad de gestión

Permite ordenar los casos de mora de acuerdo con la brecha, de mayor a menor.

**Criterio:**

```sql
ORDER BY brecha DESC
```

Este orden facilita que la secretaria identifique primero los casos que superan en mayor medida la tolerancia configurada.

**Fuente:** `v_alertas_mora`.

## 4. Reglas de decisión del DSS

| Código | Regla | Resultado |
|---|---|---|
| RN-01 | El saldo se calcula desde las cuotas y los pagos. | No se almacena ni modifica manualmente. |
| RN-02 | Una cuota no puede tener más de un pago registrado. | Se rechaza el pago duplicado sin alterar los datos. |
| RN-03 | Las cantidades y fechas deben cumplir las validaciones del sistema. | Se rechazan los datos inválidos. |
| RN-04 | La alerta se genera únicamente cuando el saldo supera estrictamente la tolerancia. | La igualdad no genera alerta. |
| RN-05 | Si la tolerancia es `NULL`, no se genera alerta. | El socio queda fuera de la consulta de alertas hasta configurar su umbral. |

## 5. Fuentes de información

| Fuente | Tipo | Información proporcionada | Uso en el DSS |
|---|---|---|---|
| `Socios` | Tabla de datos | Datos del socio y tolerancia individual | Identificación del socio y umbral de comparación. |
| `Cuotas` | Tabla de eventos | Socio asociado, período y fecha de vencimiento | Determinar las obligaciones emitidas y vencidas. |
| `Pagos` | Tabla de eventos | Cuota asociada y fecha de pago | Determinar qué cuotas ya fueron pagadas. |
| `v_saldo_socios` | Vista SQL | Cantidad de cuotas vencidas e impagas por socio | Obtener el saldo derivado. |
| `v_alertas_mora` | Vista SQL | Socios que superaron su tolerancia y brecha | Identificar y priorizar casos de cobranza. |
| `v_resumen_mora` | Vista SQL | Cantidad de socios en alerta y brecha total | Consultar la situación general de mora. |

Las tablas contienen los datos operativos. Las vistas SQL transforman esos datos en indicadores. De esta manera, el sistema mantiene una única fuente de verdad para los cálculos del DSS.

## 6. Validación mediante el dataset dorado

Para comprobar que las reglas de decisión producen resultados correctos, se utiliza un conjunto de datos de demostración con fecha de corte fija:

**Fecha de corte: 21/12/2026.**

| Socio | Cuotas vencidas impagas | Tolerancia | Comparación | ¿Genera alerta? | Brecha |
|---|---:|---:|---|---|---:|
| A | 3 | 1 | 3 > 1 | Sí | 2 |
| B | 1 | 1 | 1 = 1 | No | No aplica |
| C | 4 | `NULL` | Sin umbral | No | No aplica |

**Resultado esperado:**

- Socios en alerta: **1**.
- Brecha total: **2 cuotas**.
- Socio identificado para gestión: **Socio A**.
- Socio B no genera alerta porque su saldo es igual a la tolerancia.
- Socio C no genera alerta porque su tolerancia está en `NULL`.

El saldo se obtiene a partir de los registros de cuotas y pagos; no se insertan valores de saldo directamente.

## 7. Flujo de apoyo a la decisión

1. La secretaria inicia sesión en el sistema.
2. El sistema consulta los registros de socios, cuotas y pagos.
3. PostgreSQL calcula el saldo derivado mediante la vista correspondiente.
4. Se compara el saldo de cada socio con su tolerancia individual.
5. La vista de alertas identifica a quienes superaron el umbral.
6. El sistema calcula la brecha y permite ordenar los casos de mayor a menor.
7. El resumen presenta la cantidad de socios en alerta y la brecha total.
8. La secretaria analiza los resultados y decide qué gestiones de cobranza realizar.

## 8. Responsabilidad y límites de la decisión

El DSS no realiza automáticamente cobros ni modifica los registros para generar alertas. Su función consiste en proporcionar información verificable, actualizada según los datos registrados y calculada mediante reglas explícitas.

La secretaria conserva la responsabilidad de decidir cuándo y cómo contactar a cada socio.

Los correos electrónicos enviados mediante el servicio de Brevo funcionan como canal de comunicación complementario. No constituyen la fuente oficial para determinar si un socio está en mora. La fuente oficial continúa siendo la información almacenada en PostgreSQL y procesada por las vistas SQL.

## 9. Resultado esperado

La matriz permite relacionar cada decisión operativa con un indicador medible y una fuente de datos identificable. Así, el sistema convierte los registros transaccionales en información útil para responder la pregunta principal del proyecto:

**¿A qué socios debo gestionar HOY el cobro de cuotas?**