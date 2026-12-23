# Requisitos funcionales y no funcionales

## Funcionales
| Código | Requisito |
|---|---|
| RF-01 | Iniciar y cerrar sesión. |
| RF-02 | Gestionar usuarios y roles autorizados. |
| RF-03 | Registrar y gestionar socios. |
| RF-04 | Invitar socios y activar sus cuentas. |
| RF-05 | Emitir cuotas por socio y período. |
| RF-06 | Impedir cuotas duplicadas del mismo socio y período. |
| RF-07 | Registrar pagos asociados a cuotas pendientes. |
| RF-08 | Impedir más de un pago por cuota. |
| RF-09 | Calcular cuotas vencidas impagas desde cuotas y pagos. |
| RF-10 | Consultar saldos derivados. |
| RF-11 | Configurar tolerancia. |
| RF-12 | Detectar socios que superan tolerancia. |
| RF-13 | Mostrar panel ordenado por brecha y resumen. |
| RF-14 | Permitir al socio consultar sus cuotas. |
| RF-15 | Permitir al socio consultar sus pagos. |
| RF-16 | Permitir al socio consultar su saldo y situación. |
| RF-17 | Enviar notificaciones de mora mediante Brevo. |
| RF-18 | Registrar estado y detalle de intentos de notificación. |
| RF-19 | Evitar repetir un envío exitoso para socio y fecha de corte. |
| RF-20 | Recuperar contraseña por correo. |

## No funcionales
| Código | Requisito |
|---|---|
| RNF-01 | Seguridad mediante autenticación y autorización por roles. |
| RNF-02 | Privacidad: el socio solo consulta su información. |
| RNF-03 | Integridad mediante claves, relaciones e índices únicos. |
| RNF-04 | Consistencia: saldo derivado, no editable manualmente. |
| RNF-05 | Usabilidad mediante vistas y mensajes claros. |
| RNF-06 | Mantenibilidad mediante separación MVC, modelos y servicios. |
| RNF-07 | Interoperabilidad con PostgreSQL y Brevo. |
| RNF-08 | Secretos fuera del código versionado. |
| RNF-09 | Trazabilidad de intentos de correo. |

## Aceptación
Las operaciones inválidas se rechazan sin alterar datos; los montos son positivos; los permisos respetan el rol; las alertas aplican comparación estricta.
