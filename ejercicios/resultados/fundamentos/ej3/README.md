# Resolución — Ejercicio 3: Foley de pasos

[Ver consigna](../../../consignas/fundamentos/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Criterios de una buena resolución:**
* Mic cerca (30–60 cm) y apuntado a la zona del pie, sin clipping (picos −12 a −6 dBFS)
* Calzado constante en toda la sesión
* Room tone grabado para limpiar ruido si hace falta
* Edición: cada paso en su archivo, cortado al inicio del transiente (sin silencio previo), con un fade out corto
* Niveles igualados por superficie (misma sonoridad percibida, no mismo pico)
* Nombres: `sfx_player_walk_grass_01…10`, `sfx_player_run_wood_01…06`, `sfx_player_land_metal_01…03`

**Tip:** grabar caminando en círculo sobre la superficie permite tener pasos homogéneos; si la superficie es chica (una bandeja con grava), "caminar" con las manos con zapatos.

### Respuesta de referencia

**Ejemplo de registro de sesión:**

| Superficie | Mic y distancia | Picos | Tomas grabadas / elegidas | Archivos |
|---|---|---|---|---|
| Pasto | Celular a 40 cm, apuntado al pie | −10 dBFS | 18 / 10 caminar, 10 / 6 correr, 6 / 3 aterrizar | `sfx_player_walk_grass_01…10` |
| Madera (escalera) | Celular a 40 cm | −9 dBFS | 15 / 10, 10 / 6, 5 / 3 | `sfx_player_run_wood_01…06` |
| Grava (bandeja) | Celular a 30 cm | −12 dBFS | 16 / 10, 9 / 6, 6 / 3 | `sfx_player_land_gravel_01…03` |

* Limpieza: reducción de ruido leve con el room tone como perfil; HPF en 60 Hz
* Igualación: medidos con el loudness meter, todos los pasos de caminar a ≈ −24 LUFS momentáneo, correr ≈ 2 dB arriba, aterrizar ≈ 4 dB arriba

## Cómo se llega

1. Elegí 3 superficies con sonido bien distinto (pasto, madera, metal o grava)
2. Grabá un room tone de 10 s antes de empezar
3. Grabá más tomas de las pedidas y elegí las mejores
4. Editá: corte en el transiente, fade out corto, nivel por sonoridad percibida
5. Exportá con la nomenclatura

## Errores frecuentes

* Igualar por pico y no por sonoridad
* Silencio antes del transiente (se siente desincronizado en el juego)
* Cambiar de calzado entre tomas

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Captura limpia sin clipping | 2 |
| 19 pasos por superficie (10 + 6 + 3) | 2 |
| Edición precisa | 2 |
| Niveles homogéneos | 2 |
| Nomenclatura | 2 |
