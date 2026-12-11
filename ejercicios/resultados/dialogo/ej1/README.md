# Resolución — Ejercicio 1: Planilla de diálogo

[Ver consigna](../../../consignas/dialogo/ej1.md)

**Ejemplo de filas:**

| line_id | personaje | texto | contexto | intención | tipo | procesamiento |
|---|---|---|---|---|---|---|
| VO_SHOP_MERCHANT_001 | Mercader | "¡Bienvenido, viajero! Mirá sin apuro." | Primera visita | Entusiasta | Diálogo | — |
| VO_GUARD_ALERT_01 | Guardia | "¿Quién anda ahí?" | Escucha un ruido | Tenso | Bark | — |
| VO_GUARD_SEARCH_03 | Guardia | "Sé que estás cerca…" | Buscando al jugador | Amenazante, bajo | Bark | — |
| VO_GUARD_COMBAT_02 | Guardia | "¡Refuerzos, acá!" | En combate | Gritando | Bark | Radio (si llama por handy) |

**Criterio:** los barks de cada categoría tienen que poder sonar en **cualquier orden** sin contradecirse.
