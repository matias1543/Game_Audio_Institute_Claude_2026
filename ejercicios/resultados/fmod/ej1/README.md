# Resolución — Ejercicio 1: Integración

[Ver consigna](../../../consignas/fmod/ej1.md)

**Pasos:**
1. FMOD Studio: crear proyecto, *Edit > Preferences > Build*: plataforma Desktop
2. Unity: importar `fmodstudio*.unitypackage` → *FMOD > Setup Wizard*
   * *Linking*: **FMOD Studio Project** → elegir el `.fspro`
   * *Listener*: reemplazar el Audio Listener
   * *Unity Audio*: deshabilitar
   * *Source Control*: agregar al `.gitignore` las carpetas que sugiere
3. En FMOD Studio: *New Event > 2D Timeline* `Test`, arrastrar un audio, asignar al banco `Master`, *Build* (`F7`)
4. En Unity: componente **Studio Event Emitter**, Play Event: `Object Start`, Event: `event:/Test`

**Verificar:** el Setup Wizard muestra todo en verde.
