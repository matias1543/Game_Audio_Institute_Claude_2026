# Resolución — Ejercicio 1: Plan de mezcla

[Ver consigna](../../../consignas/mezcla/ej1.md)

**Ejemplo (juego de carreras):**
```
Master
├── Music (Menu, Race, Replay)
├── Vehicles
│   ├── Player_Engine
│   ├── Player_Tyres
│   └── Opponents
├── Impacts
├── Ambience (público, viento, entorno)
├── Announcer (Voice)
├── UI
└── Reverb (túnel, ciudad)
```
| Estado | Cambios |
|---|---|
| Menú | Música alta, vehículos silenciados |
| Carrera | Motor del jugador al frente, música −6 dB |
| Pausa | Todo −10 dB y LPF excepto UI y música de pausa |
| Foto-finish | Cámara lenta: pitch −, reverb +, música corta |
| Repetición | Mezcla "cinematográfica": más público y música, sin locutor |

* Prioridades: motor del jugador > locutor > impactos > oponentes > ambiente
* Límites: oponentes 6 voces (los más cercanos), impactos 4, neumáticos 8
* Ducking: locutor → música −6 dB y ambiente −3 dB (ataque 50 ms, release 400 ms)
