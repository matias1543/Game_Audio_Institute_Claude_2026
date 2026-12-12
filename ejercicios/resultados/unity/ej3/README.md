# Resolución — Ejercicio 3: Doppler y reverb

[Ver consigna](../../../consignas/unity/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Conclusiones esperables:**
* Doppler 0: el auto pasa sin cambio de pitch → suena artificial a alta velocidad
* Doppler 1: realista; puede ser exagerado si la velocidad del juego es irreal
* Doppler 3: caricaturesco, útil en juegos arcade
* La elección depende del estilo; en juegos realistas suele bajarse (0,3–0,7) porque las velocidades de juego son exageradas

**Reverb Zone:** `Min Distance` define dónde la reverb es total, `Max Distance` dónde se desvanece. El preset *Cave* tiene decay largo. Con el pasillo entero dentro del radio mínimo, la reverb es constante adentro y desaparece al salir.

## Cómo se llega

1. Hacé el objeto que se mueve con el loop
2. Probá los 3 valores de Doppler
3. Armá la cueva y la Reverb Zone
4. Verificá entrando y saliendo

## Errores frecuentes

* Probar Doppler con un objeto lento
* Reverb Zone más grande que la cueva
* Conclusiones sin relación con el estilo del juego

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Doppler probado en 3 valores | 3 |
| Conclusión justificada | 3 |
| Reverb Zone funcionando solo adentro | 3 |
| Video | 1 |
