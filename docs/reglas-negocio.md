# Reglas de negocio — Saldo–Umbral–Alerta (SUA)

**Maestro:** Socio. **Eventos:** Cuota y Pago. **Saldo:** cantidad de cuotas vencidas impagas. **Umbral:** `Socio.CuotasTolerancia`.

- **RN-01 Saldo derivado:** se calcula desde cuotas y pagos; no se almacena ni edita manualmente.
- **RN-02 Operación inválida:** se rechaza sin alterar registros ni saldo.
- **RN-03 Cantidades y fechas:** montos mayores que cero; fechas válidas; no aceptar fecha futura de pago.
- **RN-04 Comparación estricta:** alerta solo si `cuotas_vencidas_impagas > CuotasTolerancia`. Brecha = saldo menos tolerancia. La igualdad no alerta.
- **RN-05 Tolerancia NULL:** no genera alerta; no se interpreta como cero.

## Integridad
- Índice único `(SocioId, Periodo)` en Cuota.
- `Pago.CuotaId` único y relación uno a uno.
- Relaciones referenciales con borrado restrictivo.

## Fecha de corte de demostración
Las vistas SQL usan `DATE '2026-12-21'` para reproducir el dataset dorado. 