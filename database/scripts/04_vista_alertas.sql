CREATE OR REPLACE VIEW vw_alertas_mora AS
SELECT
    s.socio_id,
    s.nombre,
    s.apellido,
    s.documento,
    s.cuotas_vencidas_impagas,
    so."CuotasTolerancia" AS cuotas_tolerancia,
    (
        s.cuotas_vencidas_impagas - so."CuotasTolerancia"
    )::integer AS brecha,
    s.fecha_corte
FROM vw_saldos_socios s
INNER JOIN "Socios" so
    ON so."Id" = s.socio_id
WHERE
    so."CuotasTolerancia" IS NOT NULL
    AND s.cuotas_vencidas_impagas > so."CuotasTolerancia";