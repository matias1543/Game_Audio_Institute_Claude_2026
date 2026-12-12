# Resolución — Ejercicio 4: FMOD en Unreal

[Ver consigna](../../../consignas/unreal/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Pasos:** copiar `FMODStudio` (versión que coincida con el motor) en `Plugins/`, *Project Settings > FMOD Studio > Bank Output Directory* apuntando a los bancos de la plataforma Desktop.

* Ambiente: arrastrar un **FMOD Ambient Sound** al nivel con `event:/Amb/Swamp`
* Motor: `FMOD Audio Component` en el vehículo; en Event Tick: `Set Parameter` (`RPM`) con el valor del movimiento del vehículo
* Música: `Play Event 2D` al iniciar el nivel; `Set Global Parameter by Name` para la intensidad

**Comparación esperable:** FMOD es más rápido de armar para música y para personas con perfil de DAW; Wwise ofrece Spatial Audio más completo, mejor profiler y más control de memoria. Ambos resuelven el ejercicio.

## Cómo se llega

1. Copiá el plugin en una copia del proyecto
2. Configurá la carpeta de bancos
3. Implementá ambiente, motor y música
4. Compará con Wwise

## Errores frecuentes

* Versión del plugin que no coincide con el motor
* Bancos no encontrados
* Comparación sin ejemplos

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Integración | 2 |
| Ambiente | 2 |
| Motor con parámetro | 2 |
| Música con parámetro global | 2 |
| Comparación argumentada | 2 |
