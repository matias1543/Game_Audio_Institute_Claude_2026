# Resolución — Ejercicio 4: Síntesis de UI

[Ver consigna](../../../consignas/fundamentos/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Ejemplos de resolución (Vital):**

| Sonido | Síntesis | Parámetros clave |
|---|---|---|
| Confirmar | Sustractiva | 2 osc. sine/triangle a una 5ª; envolvente A 0 ms, D 120 ms, S 0; pitch envelope sube +7 st |
| Cancelar | Sustractiva | Mismo patch, pitch envelope baja −5 st, filtro LP que se cierra |
| Error | FM / sustractiva | Saw con LP en 1,5 kHz, dos notas en tritono (o semitono) repetidas, ataque seco |
| Notificación | FM | Portadora sine + moduladora ratio 3,5 → timbre de campana; decay 600 ms; reverb corta |
| Subir de nivel | Sustractiva + arpegiador | Arpegio mayor ascendente rápido, filtro que se abre, cola con delay |

**Criterio:** todos deben pertenecer a la misma familia (mismos osciladores/filtro base) y diferenciarse por **dirección del pitch** y **ritmo**, no solo por el timbre.

## Cómo se llega

1. Empezá por un patch base y guardalo
2. Para cada sonido, decidí la dirección del pitch (sube = positivo, baja = negativo)
3. Cambiá ritmo y pitch antes que el timbre
4. Escuchá los cinco seguidos para comprobar que son una familia

## Errores frecuentes

* Cinco timbres sin relación entre sí
* Sonidos demasiado largos para una interfaz
* Error que suena igual de agradable que confirmar

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 5 sonidos funcionando | 3 |
| Documentación de síntesis y parámetros | 3 |
| Coherencia de familia | 2 |
| Gestos que comunican la función | 2 |
