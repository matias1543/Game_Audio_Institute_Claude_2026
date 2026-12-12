# Resolución — Ejercicio 1: Plan de mezcla

[Ver consigna](../../../consignas/mezcla/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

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

## Cómo se llega

1. Listá todas las fuentes del juego
2. Agrupalas en buses por categoría y por importancia
3. Para cada estado, escribí qué sube, qué baja y qué se filtra
4. Definí prioridades y límites a partir de qué no puede perderse

## Errores frecuentes

* Buses sin jerarquía
* Estados que solo cambian la música
* Ducking que tapa al jugador

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Estructura de buses | 3 |
| 5 estados con cambios concretos | 3 |
| Prioridades y límites | 2 |
| Reglas de ducking | 2 |
