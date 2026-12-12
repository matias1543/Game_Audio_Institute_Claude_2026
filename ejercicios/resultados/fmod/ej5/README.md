# Resolución — Ejercicio 5: Mezcla y VCAs

[Ver consigna](../../../consignas/fmod/ej5.md)

## Guía de resolución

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

## Ruta sin código

Los buses, VCAs, el snapshot y el sidechain se configuran **sin código en FMOD Studio**. El snapshot del agua se puede activar con un **Studio Event Emitter** que reproduzca el snapshot desde un trigger; los sliders se conectan con un grafo de **Visual Scripting**.

## Resolución completa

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
