# Resolución — Ejercicio 5: Mapa musical

[Ver consigna](../../../consignas/musica/ej5.md)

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
