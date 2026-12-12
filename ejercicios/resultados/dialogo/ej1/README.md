# Resolución — Ejercicio 1: Planilla de diálogo

[Ver consigna](../../../consignas/dialogo/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Ejemplo de filas:**

| line_id | personaje | texto | contexto | intención | tipo | procesamiento |
|---|---|---|---|---|---|---|
| VO_SHOP_MERCHANT_001 | Mercader | "¡Bienvenido, viajero! Mirá sin apuro." | Primera visita | Entusiasta | Diálogo | — |
| VO_GUARD_ALERT_01 | Guardia | "¿Quién anda ahí?" | Escucha un ruido | Tenso | Bark | — |
| VO_GUARD_SEARCH_03 | Guardia | "Sé que estás cerca…" | Buscando al jugador | Amenazante, bajo | Bark | — |
| VO_GUARD_COMBAT_02 | Guardia | "¡Refuerzos, acá!" | En combate | Gritando | Bark | Radio (si llama por handy) |

**Criterio:** los barks de cada categoría tienen que poder sonar en **cualquier orden** sin contradecirse.

### Respuesta de referencia

**Planilla completa de referencia:**

| line_id | personaje | texto | contexto | intención | tipo |
|---|---|---|---|---|---|
| VO_SHOP_MERCHANT_001 | Mercader | "¡Bienvenido, viajero! Mirá sin apuro." | Primera visita | Entusiasta | Diálogo |
| VO_SHOP_PLAYER_002 | Jugador | "Busco algo para el frío." | Responde | Práctico | Diálogo |
| VO_SHOP_MERCHANT_003 | Mercader | "¿Frío? Tengo una capa de lana de oveja de montaña." | Muestra la capa | Vendedor | Diálogo |
| VO_SHOP_PLAYER_004 | Jugador | "¿Cuánto?" | — | Desconfiado | Diálogo |
| VO_SHOP_MERCHANT_005 | Mercader | "Treinta monedas. Para vos, veinticinco." | Baja el precio enseguida | Cómplice | Diálogo |
| VO_SHOP_PLAYER_006 | Jugador | "¿Por qué tan barata?" | — | Sospecha | Diálogo |
| VO_SHOP_MERCHANT_007 | Mercader | "Digamos que su dueño anterior ya no la necesita." | Mira hacia otro lado | Incómodo | Diálogo |
| VO_SHOP_PLAYER_008 | Jugador | "La llevo." | Compra | Decidido | Diálogo |
| VO_SHOP_MERCHANT_009 | Mercader | "Sabia elección. Y si alguien pregunta…" | Baja la voz | Susurro | Diálogo |
| VO_SHOP_MERCHANT_010 | Mercader | "…nunca estuviste acá." | Cierre | Susurro, amenaza leve | Diálogo |
| VO_GUARD_ALERT_01 | Guardia | "¿Quién anda ahí?" | Escucha un ruido | Tenso | Bark |
| VO_GUARD_ALERT_02 | Guardia | "¿Escuchaste eso?" | Escucha un ruido | Inquieto | Bark |
| VO_GUARD_ALERT_03 | Guardia | "Algo se movió." | Ve una sombra | Alerta | Bark |
| VO_GUARD_ALERT_04 | Guardia | "Mostrate." | Escucha un ruido | Firme | Bark |
| VO_GUARD_ALERT_05 | Guardia | "Hmm… voy a revisar." | Ruido leve | Desconfiado | Bark |
| VO_GUARD_SEARCH_01 | Guardia | "Sé que estás cerca…" | Buscando | Amenazante, bajo | Bark |
| VO_GUARD_SEARCH_02 | Guardia | "No podés esconderte para siempre." | Buscando | Provocador | Bark |
| VO_GUARD_SEARCH_03 | Guardia | "Revisen detrás de las cajas." | Buscando con otros | Ordena | Bark |
| VO_GUARD_SEARCH_04 | Guardia | "Acá no está." | Revisa un lugar | Frustrado | Bark |
| VO_GUARD_SEARCH_05 | Guardia | "Seguro fue una rata." | Abandona la búsqueda | Aliviado | Bark |
| VO_GUARD_COMBAT_01 | Guardia | "¡Ahí está!" | Ve al jugador | Grito | Bark |
| VO_GUARD_COMBAT_02 | Guardia | "¡Refuerzos, acá!" | En combate | Grito | Bark |
| VO_GUARD_COMBAT_03 | Guardia | "¡No lo dejen escapar!" | En combate | Grito | Bark |
| VO_GUARD_COMBAT_04 | Guardia | "¡Rodéenlo!" | En combate | Ordena | Bark |
| VO_GUARD_COMBAT_05 | Guardia | "¡Rendite!" | En combate | Amenaza | Bark |

Revisión del orden: el bark SEARCH_05 ("seguro fue una rata") cierra la búsqueda, así que el sistema no debe elegirlo si la búsqueda sigue: va en una categoría propia de **fin de búsqueda** o se marca como último.

## Cómo se llega

1. Escribí la escena completa primero
2. Armá la planilla con todas las columnas
3. Escribí los barks por categoría y leelos en orden aleatorio
4. Asigná IDs consistentes

## Errores frecuentes

* Barks que se contradicen en otro orden
* Columnas vacías (contexto, intención)
* IDs sin patrón

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Escena de 10 líneas | 2 |
| 15 barks en 3 categorías | 3 |
| Planilla con todas las columnas | 3 |
| IDs y coherencia | 2 |
