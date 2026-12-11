# Resolución — Ejercicio 4: FMOD en Unreal

[Ver consigna](../../../consignas/unreal/ej4.md)

**Pasos:** copiar `FMODStudio` (versión que coincida con el motor) en `Plugins/`, *Project Settings > FMOD Studio > Bank Output Directory* apuntando a los bancos de la plataforma Desktop.

* Ambiente: arrastrar un **FMOD Ambient Sound** al nivel con `event:/Amb/Swamp`
* Motor: `FMOD Audio Component` en el vehículo; en Event Tick: `Set Parameter` (`RPM`) con el valor del movimiento del vehículo
* Música: `Play Event 2D` al iniciar el nivel; `Set Global Parameter by Name` para la intensidad

**Comparación esperable:** FMOD es más rápido de armar para música y para personas con perfil de DAW; Wwise ofrece Spatial Audio más completo, mejor profiler y más control de memoria. Ambos resuelven el ejercicio.
