# Resolución — Ejercicio 4: Mixer y opciones

[Ver consigna](../../../consignas/programacion/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Crear el Audio Mixer con los grupos y rutear cada fuente a su grupo
2. Exponer el parámetro de volumen de cada grupo y darle un nombre claro
3. Crear los sliders y conectar su valor al parámetro expuesto
4. Convertir el valor lineal del slider (0 a 1) a decibeles
5. Crear los snapshots y pasar de uno a otro con una transición al tocar `Esc`
6. Guardar los valores para la próxima vez que se abra el juego

**Decisiones para justificar en tu entrega**
* ¿Por qué el slider no puede llegar a 0 exacto? (logaritmo de 0)
* ¿Qué grupos baja el snapshot de pausa y cuáles no? (la interfaz tiene que seguir sonando)

**Pseudocódigo**
```
al mover un slider (valor 0..1):
    dB = 20 * log10(máximo(valor, 0.0001))
    mixer.fijar(parámetro del grupo, dB)
    guardar valor
al presionar Esc:
    pausado = no pausado
    snapshot (Pausa o Normal).transición(0.3 s)
```

**Fragmento clave**
```csharp
mixer.SetFloat("VolMusic", Mathf.Log10(Mathf.Max(valor, 0.0001f)) * 20f);
```

### Ruta sin código

El mixer, los grupos, los parámetros expuestos y los snapshots se configuran **sin código** en el editor. Para conectar los sliders: en **Visual Scripting**, *On Value Changed* del slider → *Log* → *Multiply 20* → *Audio Mixer: Set Float*; y *On Keyboard Input (Esc)* → *Audio Mixer Snapshot: Transition To*.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`OpcionesAudio.cs`](OpcionesAudio.cs).

**Configuración del mixer:**
* Grupos `Music`, `SFX`, `Ambience`, `UI` hijos de `Master`
* Clic derecho en *Volume* de cada grupo > *Expose to script*; renombrar en *Exposed Parameters* (`VolMusic`, etc.)
* Snapshot `Pausa`: Music −8 dB, Lowpass Simple en Music y SFX a ~800 Hz

**Notas:** el mínimo del slider es 0,0001 (= −80 dB) para evitar `log10(0)`. `PlayerPrefs` recuerda los valores.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Armá el mixer y los parámetros expuestos
3. Conectá los sliders con conversión a dB
4. Agregá los snapshots

## Errores frecuentes

* Slider lineal directo a dB
* Fuentes sin grupo
* Transición instantánea

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Grupos y ruteo | 2 |
| Parámetros expuestos | 2 |
| Sliders en dB | 3 |
| Snapshots con transición | 3 |
