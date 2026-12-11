# Ejercicio 2: Fuentes 3D

En la escena `TestAudio`:

* Agregar un **Audio Source 3D** con loop en cada uno de los 4 objetos
* Cada fuente con distinta atenuación:
  * Agua: Logarithmic, min 2, max 25
  * Radio: Linear, min 1, max 12
  * Fogata: Custom (dibujar la curva)
  * Máquina: Logarithmic con Spread 90°
* Agregar a la fuente de agua un **Audio Low Pass Filter** controlado por la curva de *3D Sound Settings* para que se oscurezca con la distancia

Grabar un video de 1 minuto caminando entre las fuentes.
