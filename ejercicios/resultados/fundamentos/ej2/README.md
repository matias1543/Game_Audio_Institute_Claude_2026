# Resolución — Ejercicio 2: Reaper para game audio

[Ver consigna](../../../consignas/fundamentos/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Pasos clave:**
* *File > Project settings*: Project sample rate 48000, *Render* 24 bit
* SWS: instalar desde sws-extension.org; ReaPack: copiar el archivo a la carpeta `UserPlugins` (*Options > Show REAPER resource path*) y reiniciar
* Crear regiones: seleccionar cada item y usar la acción *SWS: Create regions from selected items (name by active take)* → las regiones toman el nombre del item. Renombrar los items antes con la nomenclatura (`sfx_impact_wood_01`…)
* *File > Render*:
  * Source: **Region render matrix** (marcar Master en todas las regiones) o *Master mix* + Bounds: *All project regions*
  * File name: `$region`
  * WAV 24 bit PCM, 48000 Hz, canales según el material
* Template: dejar el proyecto vacío con las pistas típicas (SFX_Capa1…4, Referencia de video, Bus) y guardarlo como template

**Errores comunes:** regiones superpuestas (exportan dos sonidos en un archivo), olvidar la cola (*Tail* en el render) y exportar a 44.1 kHz por la configuración del dispositivo.

## Cómo se llega

1. Configurá el proyecto antes de importar nada
2. Instalá SWS y ReaPack y reiniciá Reaper
3. Nombrá los items con la nomenclatura y creá las regiones desde los items
4. Exportá una vez con `$region` y revisá la carpeta

## Errores frecuentes

* Regiones superpuestas
* Exportar sin la cola
* Nombres con espacios o mayúsculas mezcladas

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Proyecto en 48 kHz / 24 bit | 2 |
| SWS y ReaPack instalados | 1 |
| 10 regiones con nomenclatura | 3 |
| Exportación en una pasada | 3 |
| Template guardado | 1 |
