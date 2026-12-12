# Resolución — Ejercicio 1: Integración

[Ver consigna](../../../consignas/wwise/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Pasos:**
1. Cerrar Unity, commit
2. Audiokinetic Launcher > Unity > *Integrate Wwise into Project…* > elegir la carpeta del proyecto, versión de Wwise y plataformas
3. Abrir Unity: aparece *Window > Wwise Picker*
4. En la cámara: quitar `Audio Listener`, agregar `AkAudioListener` (y `AkGameObj`)
5. En Wwise: importar el sonido (*Import Audio Files*), clic derecho > *New Event > Play*, renombrar `Play_Test`
6. Generar SoundBanks (con *Auto-Defined SoundBanks* no hace falta asignar banco)
7. En Unity: objeto con `AkEvent`, Trigger On: `Start`, Event: `Play_Test`
8. Play → en Wwise *Remote > Connect* → el Profiler muestra el evento

**Errores comunes:** versión de integración distinta a la de Wwise; olvidar generar bancos ("Event ID not found" en la consola).

## Cómo se llega

1. Cerrá Unity y hacé commit
2. Integrá con el Launcher
3. Reemplazá el listener
4. Creá el evento, generá bancos y probá

## Errores frecuentes

* Integrar con Unity abierto
* No generar los SoundBanks
* Dos listeners

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Integración | 3 |
| Listener reemplazado | 2 |
| Evento sonando | 3 |
| Profiler conectado | 2 |
