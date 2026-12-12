# Resolución — Ejercicio 4: Música adaptativa en FMOD

[Ver consigna](../../../consignas/fmod/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. En FMOD: tempo marker, secciones con loop regions, transition regions cuantizadas, transition timeline hacia el combate y pista de stingers
2. En Unity: una sola instancia de la música, que se inicia al cargar el nivel
3. Enviar los parámetros `Intensidad`, `Combate` y `Stinger` desde los eventos del juego
4. Probar los casos límite: entrar y salir del combate muy rápido, stinger durante una transición

**Decisiones para justificar en tu entrega**
* ¿Qué cuantización usar en cada transición (compás o pulso)?
* ¿El stinger es un parámetro o un evento aparte? ¿Qué ventajas tiene cada opción?

**Pseudocódigo**
```
al cargar el nivel: crear e iniciar la instancia de música
al cambiar la intensidad del juego: fijar Intensidad
al empezar o terminar el combate: fijar Combate = Si o No
al ocurrir un momento clave: fijar Stinger = n y después volver a 0
```

**Fragmento clave**
```csharp
musica.setParameterByName("Combate", enCombate ? 1f : 0f);
```

### Ruta sin código

Toda la lógica musical (secciones, transiciones, cuantización, capas y stingers) vive **en FMOD Studio**, sin código. En Unity alcanzan un **Studio Event Emitter** y **Studio Parameter Triggers** en las zonas del nivel.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`MusicaFMOD.cs`](MusicaFMOD.cs).

**En FMOD (evento `event:/Music/Bosque`):**
* Tempo marker 90 BPM 4/4
* Sección Exploración con **Loop Region**; Sección Combate con su Loop Region
* **Transition region** sobre la exploración con condición `Combate = Si`, quantización **Bar**, destino `Combate`, con **transition timeline** (puente de 2 compases)
* Transición de vuelta con condición `Combate = No`
* Capas: pistas con automatización de volumen sobre `Intensidad`
* Pista de stingers: instrumentos con condición `Stinger = 1/2/3` y **Trigger Behavior > Quantization: Beat**

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Armá el evento en FMOD y probalo con los parámetros
3. Conectá desde el juego
4. Probá los casos límite

## Errores frecuentes

* Transiciones sin cuantizar
* Varias instancias de la música
* Stinger que no se reinicia

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Remezcla vertical | 3 |
| Loop regions y transiciones cuantizadas | 3 |
| Transition timeline | 2 |
| Stingers | 2 |
