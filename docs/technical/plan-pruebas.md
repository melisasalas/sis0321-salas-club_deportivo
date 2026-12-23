# Plan de pruebas y evidencias

## Dataset dorado
Fecha de corte SQL: 21/12/2026. A: 3 cuotas impagas, tolerancia 1, alerta y brecha 2. B: 1 cuota, tolerancia 1, sin alerta. C: 4 cuotas, tolerancia NULL, sin alerta. Resumen esperado: 1 socio, brecha total 2.

Conservar las ocho cuotas originales impagas para reproducir la prueba. La cuota adicional de enero de 2027 pagada anticipadamente no altera el corte de diciembre de 2026.

## Casos y estado reportado
| ID | Prueba | Resultado esperado | Estado |
|---|---|---|---|
| CP-01 | Login autorizado | Acceso correcto | Confirmado |
| CP-02 | Acceso con rol no autorizado | Denegado | Verificar evidencia |
| CP-03 | Registrar socio | Guardado | Confirmado |
| CP-04 | Emitir cuota | Guardada | Confirmado |
| CP-05 | Duplicar cuota socio/período | Rechazo | Restricción implementada; capturar evidencia |
| CP-06 | Registrar pago | Guardado | Confirmado |
| CP-07 | Pagar cuota ya pagada | Rechazo | Validación/índice implementados |
| CP-08 | Consultar saldo | Derivado | Confirmado |
| CP-09 | Socio A | Alerta, brecha 2 | Confirmado visualmente |
| CP-10 | Socio B | Sin alerta por igualdad | Confirmado visualmente |
| CP-11 | Socio C | Sin alerta por NULL | Confirmado visualmente |
| CP-12 | Resumen | 1 socio, brecha 2 | Confirmado visualmente |
| CP-13 | Mi espacio | Solo datos propios | Confirmado |
| CP-14 | Invitación socio | Correo/activación/login | Confirmado para A |
| CP-15 | Notificación mora | Correo real | Confirmado |
| CP-16 | Reenvío exitoso | Bloqueo duplicado | Implementado; capturar evidencia |

## Capturas para la entrega
1. Login.
2. Gestión de socios y tolerancias (datos ficticios).
3. Emisión de cuotas.
4. Historial de pagos.
5. Vista de saldos.
6. Panel de mora con A.
7. Resumen 1 socio / brecha 2.
8. Alertas.
9. Mi espacio.
10. Notificaciones con estado Enviado.
11. Correo recibido, ocultando direcciones privadas.

## Verificación final
Ejecutar `dotnet build`. No alterar los registros dorados durante las capturas.
