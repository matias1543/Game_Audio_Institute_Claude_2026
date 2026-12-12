# Resolución — Ejercicio 5: Pasos con animación

[Ver consigna](../../../consignas/unity/ej5.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Encontrar los cuadros donde cada pie toca el piso
2. Agregar un Animation Event en cada apoyo, que llame a una función del personaje
3. La función elige uno de al menos 6 clips sin repetir y varía el pitch ±5 %
4. Resolver el caso de blend entre caminar y correr (dos animaciones que disparan eventos a la vez)

**Decisiones para justificar en tu entrega**
* ¿Dónde se agregan los eventos si el clip es de solo lectura (Mixamo, Starter Assets)?
* ¿Cómo evitás pasos dobles cuando el Animator mezcla dos animaciones?

**Pseudocódigo**
```
al recibir el evento de paso (con su peso de animación):
    si el peso es bajo (animación que se está desvaneciendo): salir
    clip = al azar distinto del anterior
    pitch = 1 ± 0.05 al azar
    reproducir
```

**Fragmento clave**
```csharp
public void Paso(AnimationEvent e)
{
    if (e.animatorClipInfo.weight < 0.5f) return; // solo la animación dominante
    // elegir clip, variar el pitch y reproducir
}
```

### Ruta sin código

Los Animation Events se agregan **sin código** en el editor. Para la función que reproduce: un **Audio Random Container** (GA04) con 6 clips, pitch aleatorio y sin repetición, disparado desde el evento con un grafo mínimo de **Visual Scripting** (*Custom Event* → *Play*).

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`PasosAnimacion.cs`](PasosAnimacion.cs).

**Notas:**
* En los clips de Mixamo/Starter Assets importados, los eventos se agregan en la pestaña **Animation > Events** del modelo (no en la ventana Animation, porque el clip es de solo lectura)
* Si el Animator hace *blend* entre caminar y correr, ambos clips disparan eventos: usar `PasoConPeso` (función con parámetro `AnimationEvent`) para sonar solo el dominante
* Los Starter Assets ya traen un sistema de pasos (`OnFootstep`): se puede reemplazar por este

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Marcá los apoyos del pie cuadro a cuadro
3. Agregá los eventos y la función de pasos
4. Probá caminar y correr

## Errores frecuentes

* Pasos dobles con el blend
* Repetir el mismo clip
* Eventos desfasados del apoyo

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Eventos en cada apoyo | 3 |
| 6 variaciones sin repetición | 3 |
| Pitch ±5 % | 2 |
| Sin pasos dobles | 2 |
