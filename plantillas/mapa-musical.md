# Mapa musical — [nombre del juego]

## Piezas
| Pieza | Zona o situación | Tempo / métrica / tonalidad | Duración del loop | Capas | Segmentos |
|---|---|---|---|---|---|

## Estados y transiciones
| Desde | Hacia | Condición en el juego | Cuantización | Transición (directa, fade, puente) | Stinger |
|---|---|---|---|---|---|

## Parámetros
| Parámetro | Rango | Qué controla (capas, filtros, mezcla) |
|---|---|---|

## Diagrama
```
[Exploración] --(enemigo detecta)--> [Tensión] --(combate)--> [Combate]
      ^                                                         |
      +------------------(fin del combate, puente 2 compases)---+
```

## Casos límite a probar
* Entrar y salir del combate muy rápido
* Pausa durante una transición
* Morir durante un stinger
