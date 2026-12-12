# Resolución — Ejercicio 3: Motor con parámetro

[Ver consigna](../../../consignas/fmod/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. En FMOD: evento 3D con parámetro local `RPM` (0–8000) y tres pistas con crossfades y automatización de pitch
2. En Unity: crear la instancia del evento una sola vez y ubicarla en el vehículo
3. Actualizar el parámetro con las RPM del vehículo
4. Detener y **liberar** la instancia al destruir el objeto

**Decisiones para justificar en tu entrega**
* ¿Por qué crear la instancia una vez y no en cada frame?
* ¿Qué pasa si no se libera la instancia? ¿Cómo se ve en el profiler?

**Pseudocódigo**
```
al iniciar: instancia = crear evento Engine; asociarla al vehículo; iniciar
cada frame: fijar parámetro RPM = rpm actual
al destruir: detener la instancia (permitiendo el fade) y liberarla
```

**Fragmento clave**
```csharp
motor.setParameterByID(rpmId, rpm);
// al destruir:
motor.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
motor.release();
```

### Ruta sin código

Las capas, los crossfades y el pitch se arman **sin código en FMOD Studio**. En Unity, un **Studio Event Emitter** con el parámetro expuesto y un grafo mínimo de **Visual Scripting** (o el componente **Studio Parameter Trigger**) actualizan las RPM.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`MotorFMOD.cs`](MotorFMOD.cs).

**En FMOD:** evento 3D, parámetro local `RPM` (0–8000, *Seek speed* ~4000/s para suavizar). Tres pistas: `idle` (vol. 0 dB hasta 1500, fade a −∞ en 2500), `mid` (entra 1500–2500, sale 5000–6000), `high` (entra 5000–6000). Automatización de **pitch** en cada pista para que el loop acompañe las RPM dentro de su rango. `setParameterByID` es más eficiente que por nombre en `Update`.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Armá el evento y probalo en FMOD con el parámetro
3. Conectá desde Unity
4. Verificá que la instancia se libera

## Errores frecuentes

* Crear una instancia por frame
* No liberar la instancia
* Crossfades con huecos

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Evento con 3 capas y crossfades | 3 |
| Parámetro desde Unity | 3 |
| Instancia liberada | 2 |
| Video | 2 |
