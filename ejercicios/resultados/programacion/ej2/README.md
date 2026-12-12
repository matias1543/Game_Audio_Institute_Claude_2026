# Resolución — Ejercicio 2: Zonas de ambiente

[Ver consigna](../../../consignas/programacion/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Cada zona es un collider en modo trigger con su propio ambiente (loop 2D)
2. Detectar al jugador con `CompareTag("Player")` en `OnTriggerEnter` y `OnTriggerExit`
3. Saber cuál es la zona activa: cuando entrás a una, la anterior tiene que bajar
4. Hacer el fade a lo largo del tiempo (corrutina o `Mathf.MoveTowards` en `Update`)
5. Probar el caso límite: salir de una zona y entrar a otra muy rápido

**Decisiones para justificar en tu entrega**
* ¿Cómo se entera una zona de que el jugador entró a otra? (variable compartida, un gestor, eventos)
* ¿Qué pasa si arranca un fade mientras otro todavía está en curso?

**Pseudocódigo**
```
al entrar el jugador a esta zona:
    si hay otra zona activa: que haga fade a 0
    zona activa = esta
    fade de este ambiente hasta el volumen objetivo en 2 s
al salir el jugador:
    si esta es la activa: zona activa = ninguna; fade a 0
fade(destino):
    detener el fade anterior de esta zona
    mientras pasa el tiempo: volumen = interpolar(inicio, destino, t / duración)
```

**Fragmento clave**
```csharp
ambiente.volume = Mathf.Lerp(inicio, destino, t / duracionFade);
```

### Ruta sin código

En **Visual Scripting**: *On Trigger Enter* → comparar el tag → *Set Variable* (zona activa, en una variable de escena) → un *Timer* o un *Lerp* sobre el volumen. Otra opción, con muy poca lógica: un **Audio Mixer** con un snapshot por zona (Bosque, Cueva) y un grafo que, al entrar al trigger, llama a *Transition To* con 2 segundos (ver GA05, Audio Mixer y snapshots).

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`ZonaAmbiente.cs`](ZonaAmbiente.cs).

**Notas:** la variable `static zonaActual` hace que todas las zonas compartan cuál está activa, así al entrar a una se apaga la otra. Si las zonas se superponen, la última en la que se entró gana. Se detiene la corrutina anterior antes de empezar otra para evitar dos fades peleando por el mismo volumen.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Armá las dos zonas
3. Implementá el fade
4. Probá entrar y salir rápido

## Errores frecuentes

* Fade que se cruza con otro
* Detectar cualquier objeto en lugar del jugador

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Zonas con trigger | 2 |
| Detección del jugador | 2 |
| Fades de 2 s | 4 |
| Casos límite | 2 |
