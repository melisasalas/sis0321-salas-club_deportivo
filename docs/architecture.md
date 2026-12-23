# Arquitectura técnica

## Estilo
Aplicación web monolítica organizada mediante ASP.NET Core MVC.

## Capas
- Presentación: Razor Views, Bootstrap y ViewModels.
- Aplicación: controladores MVC, validaciones y coordinación de servicios.
- Seguridad: ASP.NET Core Identity, cookies y roles.
- Datos: EF Core, Npgsql, PostgreSQL y ApplicationDbContext.
- Integración: IEmailService y BrevoEmailService.

## Entidades
Socio, Cuota, Pago, ApplicationUser y NotificacionMora.

## Modelos de lectura
SaldoSocioView y AlertaMoraView representan las vistas SQL `vw_saldos_socios` y `vw_alertas_mora`, configuradas como entidades sin clave y solo lectura.

## Flujo SUA
1. Consultar cuotas del socio.
2. Contar las que vencieron antes de la fecha de corte y no tienen pago.
3. Leer tolerancia.
4. Excluir tolerancia NULL.
5. Comparar saldo > tolerancia.
6. Calcular brecha y mostrar alertas/resumen.

## Flujo de notificación
1. Secretaria/Administrador abre notificaciones.
2. Se consultan alertas.
3. Al seleccionar un socio, se valida nuevamente su alerta y correo.
4. Se verifica que no exista envío exitoso para socio y fecha de corte.
5. Se registra intento y se llama a IEmailService.
6. Se guarda Enviado o Fallido.

## Persistencia
PostgreSQL almacena Identity, socios, cuotas, pagos y notificaciones. Las restricciones únicas protegen la unicidad de cuotas por período y pagos por cuota.
