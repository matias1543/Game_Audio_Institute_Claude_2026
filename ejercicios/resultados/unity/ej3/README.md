# Resolución — Ejercicio 3: Doppler y reverb

[Ver consigna](../../../consignas/unity/ej3.md)

**Conclusiones esperables:**
* Doppler 0: el auto pasa sin cambio de pitch → suena artificial a alta velocidad
* Doppler 1: realista; puede ser exagerado si la velocidad del juego es irreal
* Doppler 3: caricaturesco, útil en juegos arcade
* La elección depende del estilo; en juegos realistas suele bajarse (0,3–0,7) porque las velocidades de juego son exageradas

**Reverb Zone:** `Min Distance` define dónde la reverb es total, `Max Distance` dónde se desvanece. El preset *Cave* tiene decay largo. Con el pasillo entero dentro del radio mínimo, la reverb es constante adentro y desaparece al salir.
