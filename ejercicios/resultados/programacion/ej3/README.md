# Resolución — Ejercicio 3: Impactos físicos

[Ver consigna](../../../consignas/programacion/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Escuchar el choque en `OnCollisionEnter` y leer `relativeVelocity.magnitude`
2. Definir un umbral mínimo para ignorar choques suaves
3. Convertir la velocidad a un volumen entre 0 y 1 (rango mínimo y máximo)
4. Elegir el clip al azar **sin repetir** el último
5. Evitar ráfagas: un tiempo mínimo entre golpes del mismo objeto
6. Bonus: elegir el set de sonidos según el tag del otro objeto

**Decisiones para justificar en tu entrega**
* ¿Relación lineal entre velocidad y volumen o una curva? ¿Por qué suena más natural una curva?
* ¿Dónde guardás los sets por material para no llenar el script de listas? (un ScriptableObject por material)

**Pseudocódigo**
```
al chocar:
    v = velocidad relativa
    si v < umbral o pasó poco tiempo desde el último golpe: salir
    volumen = curva(normalizar(v, vMin, vMax))
    set = sonidos según el material del otro objeto
    clip = elegir al azar distinto del último de ese set
    reproducir clip con ese volumen
```

**Fragmento clave**
```csharp
float t = Mathf.InverseLerp(velocidadMinima, velocidadMaxima, v);
fuente.PlayOneShot(clip, Mathf.Pow(t, 0.7f));
```

### Ruta sin código

En **Visual Scripting**: *On Collision Enter* → *Get Relative Velocity* → *Magnitude* → *Branch* (umbral) → *Inverse Lerp* → *Play One Shot*. Para el azar sin repetición, una variable con el último índice y un *While* que vuelve a elegir si sale el mismo. Alternativa: el **Audio Random Container** de Unity resuelve el azar sin repetición sin código (GA04).

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`ImpactoFisico.cs`](ImpactoFisico.cs).

**Notas:** `InverseLerp` convierte la velocidad a un valor 0–1; la potencia 0,7 hace la curva más natural. El tiempo mínimo entre golpes evita que un objeto apoyado dispare decenas de sonidos por rebotes mínimos. Para más materiales, conviene un `ScriptableObject` por material (ver teoría).

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Probá con una caja
3. Agregá el umbral y el volumen proporcional
4. Agregá el random sin repetición y los sets por tag

## Errores frecuentes

* Sonidos en cada roce
* Volumen fijo
* Repetir el mismo clip

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Sonido al chocar | 2 |
| Volumen proporcional | 3 |
| Umbral | 2 |
| Sin repetición | 2 |
| Sets por tag | 1 |
