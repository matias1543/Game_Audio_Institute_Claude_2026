# Resolución — Ejercicio 2: Asset list

[Ver consigna](../../../consignas/industria/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Ejemplo de filas:**

| nombre_archivo | categoria | descripcion | evento_del_juego | 2D_3D | loop | variaciones | estado |
|---|---|---|---|---|---|---|---|
| sfx_player_footstep_stone_01 | SFX | Paso en piedra | Animación caminar | 3D | no | 8 | pendiente |
| amb_castle_hall_loop | AMB | Bed de salón grande | Entrar al salón | 2D | sí | 1 | pendiente |
| sfx_door_wood_open_01 | SFX | Puerta de madera abriéndose | Interactuar con puerta | 3D | no | 3 | pendiente |
| mus_castle_explore_layer_pads | MUS | Capa de pads | Siempre en zona castillo | 2D | sí | 1 | pendiente |
| ui_inventory_open_01 | UI | Abrir inventario | Tecla I | 2D | no | 1 | pendiente |

**Criterio:** coherencia de nombres, que los loops estén marcados, que los sonidos frecuentes tengan más variaciones y que cada fila tenga un evento claro que lo dispara.

### Respuesta de referencia

**Planilla de referencia de 30 filas** (un castillo de un juego de acción; `estado` = pendiente en todas):

| nombre_archivo | cat. | descripción | evento | 2D/3D | loop | var. |
|---|---|---|---|---|---|---|
| sfx_player_footstep_stone_01 | SFX | Paso en piedra | Animación caminar | 3D | no | 8 |
| sfx_player_footstep_wood_01 | SFX | Paso en madera | Animación caminar | 3D | no | 8 |
| sfx_player_footstep_carpet_01 | SFX | Paso en alfombra | Animación caminar | 3D | no | 6 |
| sfx_player_jump_01 | SFX | Impulso del salto | Saltar | 3D | no | 4 |
| sfx_player_land_stone_01 | SFX | Aterrizaje en piedra | Tocar el piso | 3D | no | 4 |
| sfx_player_sword_swing_01 | SFX | Corte en el aire | Atacar | 3D | no | 6 |
| sfx_player_sword_hit_armor_01 | SFX | Golpe en armadura | Golpe conectado | 3D | no | 6 |
| sfx_player_hurt_01 | VO | Quejido | Recibir daño | 3D | no | 5 |
| sfx_player_cloth_01 | SFX | Ropa en movimiento | Animación correr | 3D | no | 6 |
| sfx_enemy_knight_footstep_01 | SFX | Paso con armadura | Animación enemigo | 3D | no | 6 |
| sfx_enemy_knight_attack_01 | SFX | Golpe de maza | Ataque enemigo | 3D | no | 4 |
| vo_enemy_knight_alert_01 | VO | Grito de alerta | Detecta al jugador | 3D | no | 3 |
| vo_enemy_knight_death_01 | VO | Muerte | Muere | 3D | no | 3 |
| sfx_door_wood_open_01 | SFX | Puerta de madera | Interactuar | 3D | no | 3 |
| sfx_door_wood_close_01 | SFX | Cierre de puerta | Interactuar | 3D | no | 3 |
| sfx_gate_iron_open_loop | SFX | Rastrillo subiendo | Palanca | 3D | sí | 1 |
| sfx_lever_pull_01 | SFX | Palanca | Interactuar | 3D | no | 2 |
| sfx_chest_open_01 | SFX | Cofre | Interactuar | 3D | no | 2 |
| sfx_torch_fire_loop | SFX | Antorcha | Siempre | 3D | sí | 1 |
| sfx_chandelier_creak_01 | SFX | Candelabro crujiendo | Aleatorio | 3D | no | 4 |
| amb_castle_hall_loop | AMB | Bed de salón | Entrar al salón | 2D | sí | 1 |
| amb_castle_corridor_loop | AMB | Bed de pasillo | Entrar al pasillo | 2D | sí | 1 |
| amb_castle_wind_gust_01 | AMB | Ráfaga por ventanas | Aleatorio | 3D | no | 5 |
| amb_castle_drip_01 | AMB | Gota en charco | Aleatorio en sótano | 3D | no | 6 |
| mus_castle_explore_layer_pads | MUS | Capa de pads | Siempre en zona | 2D | sí | 1 |
| mus_castle_explore_layer_perc | MUS | Capa de percusión | Peligro cerca | 2D | sí | 1 |
| mus_castle_combat_loop | MUS | Loop de combate | Empieza combate | 2D | sí | 1 |
| mus_stinger_discovery_01 | MUS | Stinger de hallazgo | Abrir cofre | 2D | no | 1 |
| ui_inventory_open_01 | UI | Abrir inventario | Tecla I | 2D | no | 1 |
| ui_item_pickup_01 | UI | Recoger objeto | Recolectar | 2D | no | 2 |

## Cómo se llega

1. Recorré el nivel y anotá todo lo que suena
2. Asigná nombres con la nomenclatura
3. Completá columna por columna
4. Revisá variaciones de los sonidos frecuentes

## Errores frecuentes

* Nombres sin patrón
* Loops sin marcar
* Sonidos frecuentes con una sola variación

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 30 sonidos | 3 |
| Nomenclatura coherente | 3 |
| Columnas completas | 2 |
| Variaciones según frecuencia | 2 |
