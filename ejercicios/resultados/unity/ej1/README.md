# Resolución — Ejercicio 1: Escenario de prueba

[Ver consigna](../../../consignas/unity/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Checklist:**
* Escena `TestAudio` en `Assets/Scenes/`
* El **Audio Listener** está solo en la cámara del controlador en primera persona. Si se importa una cámara extra (de la Starter Assets o la Main Camera por defecto), eliminar su Audio Listener o la cámara
* Objetos con nombre claro (`Fuente_Agua`, `Radio`, `Fogata`, `Maquina`)
* Carpeta `Assets/Audio/{SFX,AMB,MUS,UI}`

**Error típico:** el mensaje *"There are 2 audio listeners in the scene"* en la consola.

## Cómo se llega

1. Creá el proyecto y la escena
2. Agregá el controlador y los objetos
3. Organizá las carpetas
4. Revisá la consola por avisos de listeners

## Errores frecuentes

* Dos Audio Listeners
* Objetos sin nombre claro
* Carpetas fuera de `Assets/Audio`

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Escena con controlador y 4 objetos | 4 |
| Un solo Audio Listener | 3 |
| Carpetas organizadas | 3 |
