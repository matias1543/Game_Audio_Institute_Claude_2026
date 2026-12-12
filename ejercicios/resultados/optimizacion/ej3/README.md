# Resolución — Ejercicio 3: Adaptación a mobile

[Ver consigna](../../../consignas/optimizacion/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Rediseño típico:** sonidos que dependen de graves (explosiones, golpes pesados, motores) pierden presencia → agregar una capa en 200 Hz–2 kHz (crack, distorsión, armónicos del sub) y reforzar el transiente.

**Código (Unity):**
```csharp
void OnApplicationPause(bool pausa) => AudioListener.pause = pausa;
```
* iOS: *Project Settings > Player > iOS > Mute Other Audio Sources* según el diseño; con FMOD/Wwise configurar la *audio session* para respetar el modo silencio (categoría *Ambient*)
* Android: el foco de audio lo maneja el motor; probar con una llamada entrante y con música de otra app

### Respuesta de referencia

**Ejemplo de evaluación:**

| Sonido | ¿Pierde información? | Rediseño |
|---|---|---|
| Explosión | Sí: solo se escucha un soplido | Capa de crack y distorsión en 300 Hz–2 kHz |
| Golpe pesado | Sí: desaparece el cuerpo | Armónicos del golpe con saturación; transiente más marcado |
| Motor | Sí: queda un zumbido | Capa de rasgueo mecánico en medios |
| Paso en pasto | No | — |
| Disparo | Parcial: pierde peso | Reforzar el transiente |
| Moneda | No | — |
| Aviso de daño | No | — |
| Puerta | No | — |
| Ambiente de cueva | Sí: el drone grave desaparece | Gotas y aire en medios-agudos |
| Rugido del jefe | Parcial | Capa de voz procesada en medios |

## Cómo se llega

1. Escuchá los 10 sonidos en el parlante del celular
2. Anotá qué se pierde en cada uno
3. Rediseñá agregando contenido en medios
4. Agregá la pausa y el respeto del modo silencio y probalos

## Errores frecuentes

* Subir el volumen en lugar de rediseñar
* No probar en un celular real
* Olvidar la pausa al pasar a segundo plano

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 10 sonidos evaluados | 2 |
| Rediseño de los que pierden información | 4 |
| Pausa en segundo plano | 2 |
| Modo silencio | 2 |
