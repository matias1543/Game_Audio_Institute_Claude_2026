# Resolución — Ejercicio 5: Remezcla vertical nativa

[Ver consigna](../../../consignas/programacion/ej5.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Preparar 4 stems con la **misma duración exacta** y cortados en el compás
2. Una Audio Source por stem, todas en loop
3. Iniciarlas en el **mismo instante de audio** (no en el mismo frame)
4. Definir qué capas suenan en cada nivel de intensidad (una tabla)
5. Hacer los fundidos cambiando solo el volumen: las fuentes nunca se detienen

**Decisiones para justificar en tu entrega**
* ¿Por qué `Play()` en el mismo `Start` no garantiza la sincronía y `PlayScheduled` sí?
* ¿Por qué conviene no detener nunca las fuentes?

**Pseudocódigo**
```
al iniciar:
    t = tiempo de audio actual + 0.2 s
    para cada stem: reproducir programado en t
cada frame:
    para cada capa i:
        objetivo = 1 si i <= intensidad, si no 0
        volumen[i] = acercar(volumen[i], objetivo, velocidad * dt)
al presionar 1..4: intensidad = tecla - 1
```

**Fragmento clave**
```csharp
double inicio = AudioSettings.dspTime + 0.2;
foreach (var capa in capas) capa.PlayScheduled(inicio);
```

### Ruta sin código

En **Visual Scripting**: *Audio Source: Play Scheduled* con *Get DSP Time + 0.2* en el *On Start*, y un *Move Towards* sobre el volumen de cada fuente. La alternativa más práctica es hacer la remezcla vertical **en el middleware** (GA07 y GA09), donde no hace falta programar la sincronía.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`MusicaVertical.cs`](MusicaVertical.cs).

**Notas:** `PlayScheduled` con 0,2 s de margen garantiza que las 4 fuentes empiecen en la misma muestra. Las fuentes nunca se detienen: solo cambia el volumen, así siguen sincronizadas. `MoveTowards` produce un fade lineal de 1 s.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Iniciá los stems con `PlayScheduled`
3. Hacé la tabla de capas por intensidad
4. Implementá los fundidos

## Errores frecuentes

* Iniciar con `Play` (se desfasan)
* Stems de duraciones distintas
* Cortar capas sin fundido

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Inicio sincronizado | 3 |
| Intensidad 0 a 3 | 3 |
| Fundidos de 1 s | 3 |
| Video | 1 |
