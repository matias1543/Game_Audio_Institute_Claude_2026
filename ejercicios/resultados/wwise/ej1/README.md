# Resolución — Ejercicio 1: Integración

[Ver consigna](../../../consignas/wwise/ej1.md)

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
