# Resolución — Ejercicio 3: Wwise en Unreal

[Ver consigna](../../../consignas/unreal/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Pasos:**
1. Audiokinetic Launcher > Unreal > *Integrate Wwise in Project* (con el proyecto cerrado)
2. Reutilizar el proyecto de Wwise de GA07 (o copiar sus Work Units)
3. En Unreal: *Wwise Browser* → arrastrar eventos al Content Browser (se crean `AkAudioEvent`)
4. Pasos: Anim Notify **AkEvent** / *Post Event* con `Set Switch` (Surface) antes, usando el mismo trace del ejercicio 2
5. Vida: `Set RTPC Value` (`PlayerHealth`) en el evento de daño
6. Estado: `Set State` (`GameState`) al empezar/terminar combate
7. Interior: `AkSpatialAudioVolume` cubriendo la habitación (Enable Room, Enable Surface Reflectors), `AkAcousticPortal` en la puerta
8. Play → Wwise *Remote > Connect* → Profiler

## Cómo se llega

1. Integrá Wwise en una copia
2. Reutilizá el proyecto de Wwise
3. Implementá switch, RTPC, state y música
4. Agregá room y portal y conectá el Profiler

## Errores frecuentes

* Integrar en el proyecto original
* Setear el switch después de postear el evento
* Portal mal ubicado

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Integración | 2 |
| Switch, RTPC y State | 3 |
| Música interactiva | 2 |
| Room y portal | 2 |
| Profiler conectado | 1 |
