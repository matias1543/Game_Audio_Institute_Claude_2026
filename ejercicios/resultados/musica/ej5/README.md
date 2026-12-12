# Resolución — Ejercicio 5: Mapa musical

[Ver consigna](../../../consignas/musica/ej5.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Ejemplo:**
```
Exploración (mus_forest)
  Capas: Intensidad 0..3 (parámetro "Peligro")
  Playlist: intro → [loop_a, loop_b] random
  Eventos:
    - Objeto encontrado → stinger_descubrimiento (Next Beat)
    - Enemigo detecta → stinger_peligro (Next Beat) + Peligro = 2
    - Combate empieza → mus_forest_to_combat (Next Bar) → mus_combat_loop
Combate (mus_combat)
    - Victoria → mus_victory (Next Bar) → Exploración Intensidad 0
    - Derrota → corte con fade 1 s → silencio → menú
```

## Cómo se llega

1. Listá los estados del juego
2. Asigná a cada estado segmentos y capas
3. Definí cada transición: cuándo (beat, compás) y cómo (directa, por segmento, fade)
4. Revisá casos límite (salir del combate enseguida)

## Errores frecuentes

* Estados sin salida
* Transiciones sin cuantización
* No contemplar la derrota o la pausa

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Estados completos | 3 |
| Capas y segmentos por estado | 3 |
| Transiciones con tipo y cuantización | 3 |
| Casos límite | 1 |
