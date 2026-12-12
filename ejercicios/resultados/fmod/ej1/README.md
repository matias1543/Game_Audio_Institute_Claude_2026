# Resolución — Ejercicio 1: Integración

[Ver consigna](../../../consignas/fmod/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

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

## Cómo se llega

1. Creá el proyecto de FMOD y elegí la plataforma
2. Importá el plugin y seguí el Setup Wizard
3. Creá el evento y construí los bancos
4. Agregá el emisor y probá

## Errores frecuentes

* Olvidar construir los bancos
* Dejar el Audio Listener de Unity
* Ruta del proyecto incorrecta

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Integración sin errores | 4 |
| Listener reemplazado | 2 |
| Evento sonando con emisor | 4 |
