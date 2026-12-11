# Resolución — Ejercicio 2: Reaper para game audio

[Ver consigna](../../../consignas/fundamentos/ej2.md)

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
