# Resolución — Ejercicio 3: Rediseño de gameplay

[Ver consigna](../../../consignas/produccion/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Proceso recomendado:**
1. Ver el video completo y hacer un **spotting** (lista de eventos con su tiempo)
2. Ambiente primero (da contexto), después acciones del jugador, enemigos, UI
3. Sincronizar con la imagen cuadro a cuadro (zoom en la línea de tiempo)
4. Mezclar pensando en la jerarquía: jugador > peligro > ambiente
5. Exportar el video con el audio final

**Criterios:** sincronización precisa, ningún momento "vacío", variaciones en sonidos repetidos, coherencia estética.

### Respuesta de referencia

**Ejemplo de spotting** (primeros 15 s de un video de plataformas):

| Tiempo | Evento | Sonido |
|---|---|---|
| 0:00 | Inicio del nivel | `amb_cave_bed_loop` + `amb_cave_drip_*` aleatorio |
| 0:02,10 | Salto | `sfx_player_jump_02` |
| 0:02,62 | Aterriza en piedra | `sfx_player_land_stone_01` |
| 0:04,05 | Golpe a enemigo | `sfx_player_attack_swing_03` + `sfx_hit_flesh_01` |
| 0:04,30 | Enemigo muere | `vo_enemy_bat_death_01` |
| 0:06,00 | Recoge gema | `ui_pickup_gem_01` |
| 0:09,40 | Entra al agua | `sfx_player_water_enter_01` + snapshot con low pass en el ambiente |

La lista completa de un minuto suele tener 40 a 80 eventos.

## Cómo se llega

1. Hacé el spotting con tiempos
2. Ambiente primero
3. Acciones del jugador, enemigos y UI
4. Sincronizá cuadro a cuadro y mezclá por jerarquía

## Errores frecuentes

* Momentos vacíos
* Mismo sonido repetido sin variación
* Todo al mismo volumen

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Spotting completo | 2 |
| Sincronización | 3 |
| Cobertura y variaciones | 2 |
| Mezcla con jerarquía | 2 |
| Lista de sonidos | 1 |
