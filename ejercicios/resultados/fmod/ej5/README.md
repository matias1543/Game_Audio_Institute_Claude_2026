# Resolución — Ejercicio 5: Mezcla y VCAs

[Ver consigna](../../../consignas/fmod/ej5.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. En FMOD: grupos, retorno con reverb, VCAs, snapshot `Underwater` y sidechain de la voz sobre la música
2. En Unity: obtener cada VCA por su ruta y conectarla a un slider
3. Al entrar al agua: iniciar el snapshot; al salir: detenerlo
4. Verificar el ducking con una voz sonando sobre la música

**Decisiones para justificar en tu entrega**
* ¿Por qué VCAs y no el volumen de los buses para las opciones del jugador?
* ¿Snapshot Overriding o Blending para el agua?

**Pseudocódigo**
```
al iniciar: obtener las VCA por ruta (vca:/Music, ...)
al mover un slider: vca.fijarVolumen(valor)
al entrar al agua: snapshot = crear Underwater; iniciar
al salir: detener snapshot con fade; liberar
```

**Fragmento clave**
```csharp
FMODUnity.RuntimeManager.GetVCA("vca:/Music").setVolume(valor);
```

### Ruta sin código

Los buses, VCAs, el snapshot y el sidechain se configuran **sin código en FMOD Studio**. El snapshot del agua se puede activar con un **Studio Event Emitter** que reproduzca el snapshot desde un trigger; los sliders se conectan con un grafo de **Visual Scripting**.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`MezclaFMOD.cs`](MezclaFMOD.cs).

**En FMOD:**
* Mixer: grupos `Music`, `SFX`, `Ambience`, `UI`, `Voice`; *return* `Reverb` con *FMOD Reverb*
* VCAs: clic derecho en el panel VCA > *New VCA*; asignar los buses
* Snapshot `Underwater` (Overriding): Lowpass en SFX y Ambience a ~600 Hz, send a Reverb +6 dB
* Sidechain: en `Music`, efecto **Compressor** con sidechain; en `Voice`, efecto **Sidechain** que lo alimenta (ratio 3:1, threshold según el nivel de las voces)
* Trigger de agua en Unity: llamar a `EntrarAgua()` / `SalirAgua()` desde `OnTriggerEnter/Exit`

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Armá el mixer y probalo en FMOD
3. Conectá VCAs y snapshot desde Unity
4. Probá el ducking con una voz

## Errores frecuentes

* Sliders lineales sobre volúmenes en dB
* Snapshot que no se detiene
* Ducking demasiado fuerte

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Buses y retorno | 2 |
| 4 VCAs con sliders | 3 |
| Snapshot Underwater | 3 |
| Ducking | 2 |
