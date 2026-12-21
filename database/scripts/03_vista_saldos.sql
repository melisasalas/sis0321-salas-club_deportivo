CREATE OR REPLACE VIEW vw_saldos_socios AS
SELECT
    s."Id" AS socio_id,
    s."Nombre" AS nombre,
    s."Apellido" AS apellido,
    s."Documento" AS documento,

    COUNT(c."Id") FILTER (
        WHERE c."Id" IS NOT NULL
          AND c."FechaVencimiento" < DATE '2026-12-21'
          AND p."Id" IS NULL
    )::integer AS cuotas_vencidas_impagas,

    DATE '2026-12-21' AS fecha_corte

FROM "Socios" s

LEFT JOIN "Cuotas" c
    ON c."SocioId" = s."Id"

LEFT JOIN "Pagos" p
    ON p."CuotaId" = c."Id"

GROUP BY
    s."Id",
    s."Nombre",
    s."Apellido",
    s."Documento";