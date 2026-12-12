# Resolución — Ejercicio 3: Pasos por superficie

[Ver consigna](../../../consignas/wwise/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. En Wwise: Switch Group `Surface`, un Switch Container con un Random Container por superficie y el evento `Play_Footstep`
2. En Unity: el Animation Event llama a una función del personaje
3. La función detecta el piso con un raycast hacia abajo y lee su tag (o su Physic Material)
4. Setear el Switch **antes** de postear el evento
5. Probar en las 3 superficies y en el borde entre dos

**Decisiones para justificar en tu entrega**
* ¿Por qué el Switch se envía antes del evento?
* ¿Tags, Physic Materials o un componente `Superficie` en cada piso? ¿Cuál escala mejor?

**Pseudocódigo**
```
al recibir el evento de paso:
    lanzar un rayo hacia abajo desde un poco arriba del pie
    si choca: superficie = tag del piso (o material)
    si la superficie cambió: fijar el Switch Surface en este objeto
    postear Play_Footstep en este objeto
```

**Fragmento clave**
```csharp
superficieSwitch.SetValue(gameObject);   // AK.Wwise.Switch
evento.Post(gameObject);                 // AK.Wwise.Event
```

### Ruta sin código

La lógica de variación y de superficies se arma **entera en Wwise** (Switch Container). En Unity alcanza con un **AkSwitch** y un **AkEvent** puestos en volúmenes de cada superficie, o con un grafo de Visual Scripting que llame a las acciones de la integración.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`PasosWwise.cs`](PasosWwise.cs).

**Notas:** el Switch se envía **antes** de postear el evento y solo si cambió. El raycast empieza 0,5 m arriba del pie para no empezar dentro del piso. Alternativa sin tags: usar el **Physic Material** del collider o un componente `Superficie` en cada piso.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Armá el switch y el evento en Wwise
3. Programá la detección de superficie
4. Probá las 3 superficies

## Errores frecuentes

* Setear el switch después de postear
* Raycast que se detecta a sí mismo
* Superficie sin tag

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Evento desde el Animation Event | 3 |
| Detección de superficie | 3 |
| Switch antes de postear | 2 |
| Video | 2 |
