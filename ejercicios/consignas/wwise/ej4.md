# Ejercicio 4: RTPC y States

* Crear el RTPC `PlayerHealth` (0–100) que:
  * Baje un low pass sobre el bus `SFX` cuando la vida es menor a 30
  * Active un latido de corazón (loop) cuyo volumen suba al bajar la vida
* Crear el State Group `GameState` con `Exploration`, `Combat` y `Pause`
* En `Pause`, bajar el bus de SFX 12 dB y aplicar low pass

Controlar la vida con teclas para probar. Entregar video.
