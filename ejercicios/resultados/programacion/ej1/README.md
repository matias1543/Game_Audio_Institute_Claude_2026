# Resolución — Ejercicio 1: Radio interactiva

[Ver consigna](../../../consignas/programacion/ej1.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Separar responsabilidades: ¿cuántas Audio Sources necesitás? Pista: si el clic y la música usan la misma fuente, el clic corta la música
2. Guardar el estado (prendida o apagada) en una variable booleana
3. Leer la tecla en `Update` y alternar el estado
4. Al prender: reproducir el clic y **después** la música (¿cómo se demora un sonido sin bloquear el juego?)
5. Bonus: una lista de clips y un índice que avanza o retrocede con módulo para dar la vuelta

**Decisiones para justificar en tu entrega**
* ¿Por qué dos fuentes y no una?
* ¿La música vuelve a empezar desde el principio o desde un punto al azar, como una radio real?

**Pseudocódigo**
```
al presionar R:
    prendida = no prendida
    reproducir clic (fuente de efectos)
    si prendida: reproducir música con una demora corta (fuente de música)
    si no: detener música
al presionar + o -:
    índice = (índice ± 1 + cantidad) módulo cantidad
    cambiar el clip de la fuente de música y reproducir
```

**Fragmento clave**
```csharp
musica.clip = estaciones[indice];
musica.PlayDelayed(0.15f); // deja escuchar el clic antes
```

### Ruta sin código

En **Visual Scripting**: un grafo con *On Keyboard Input (R)* → *Toggle* (variable booleana) → *Branch* → *Audio Source: Play* / *Stop*. La demora se resuelve con *Wait For Seconds* en un *Coroutine* o con *Play Delayed*.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`Radio.cs`](Radio.cs).

**Notas:** se usan **dos fuentes** (una para la música, otra para clics) para que el clic no corte la música. `PlayDelayed` deja escuchar el clic antes. El bonus usa `musica.time` para empezar en un punto al azar, como una radio real.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Probá prender y apagar
3. Agregá las estaciones
4. Revisá que el clic no corte la música

## Errores frecuentes

* Una sola fuente para clic y música
* Bloquear el juego para esperar el clic

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Prender y apagar | 3 |
| Clic y música en orden | 3 |
| Estaciones | 2 |
| Fuentes separadas | 2 |
