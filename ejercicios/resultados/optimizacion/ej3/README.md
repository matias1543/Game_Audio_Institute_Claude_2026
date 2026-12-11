# Resolución — Ejercicio 3: Adaptación a mobile

[Ver consigna](../../../consignas/optimizacion/ej3.md)

**Rediseño típico:** sonidos que dependen de graves (explosiones, golpes pesados, motores) pierden presencia → agregar una capa en 200 Hz–2 kHz (crack, distorsión, armónicos del sub) y reforzar el transiente.

**Código (Unity):**
```csharp
void OnApplicationPause(bool pausa) => AudioListener.pause = pausa;
```
* iOS: *Project Settings > Player > iOS > Mute Other Audio Sources* según el diseño; con FMOD/Wwise configurar la *audio session* para respetar el modo silencio (categoría *Ambient*)
* Android: el foco de audio lo maneja el motor; probar con una llamada entrante y con música de otra app
