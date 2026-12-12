# Resolución — Ejercicio 4: Audio desde C++

[Ver consigna](../../../consignas/metasounds/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Diseñar el MetaSound de la puerta con las entradas `Velocidad` y `Cerrar`
2. Crear el actor puerta con un componente de audio que use ese MetaSound
3. Exponer una función `Abrir` (o `Alternar`) a Blueprints que fije la entrada `Velocidad` y reproduzca
4. Desde el personaje, detectar la puerta con un line trace al presionar `E` y llamar a la función

**Decisiones para justificar en tu entrega**
* ¿Qué cambia con la velocidad: pitch, duración o ambos?
* ¿Por qué la lógica de interacción va en el personaje y la del sonido en la puerta?

**Pseudocódigo**
```
Puerta.Abrir(velocidad):
    componente de audio.fijar parámetro Velocidad = velocidad
    reproducir
    programar el cierre: disparar Cerrar después de un tiempo según la velocidad
Personaje, al presionar E:
    trazar línea hacia adelante; si choca con una puerta: puerta.Alternar(0.5)
```

**Fragmento clave**
```cpp
Audio->SetFloatParameter(TEXT("Velocidad"), Velocidad);
Audio->Play();
```

### Ruta sin código

Todo se puede hacer con **Blueprints**: un actor puerta con un *Audio Component*, un evento *Abrir* que hace *Set Float Parameter* y *Play*, y en el personaje *Line Trace* → *Cast to Puerta* → *Abrir*. El MetaSound es visual y no requiere programar.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`Puerta.h`](Puerta.h) y [`Puerta.cpp`](Puerta.cpp).

**MetaSound `MS_Puerta`:** inputs `Velocidad` (Float) y `Cerrar` (Trigger).
* Chirrido: Wave Player con Pitch Shift = Map Range(Velocidad → −3..+4 st) y duración/playback rate según Velocidad
* `Cerrar` → Trigger Delay (según Velocidad) → Wave Player del golpe del marco

**Interacción con `E`:** en el personaje, `Line Trace` hacia adelante → Cast a `Puerta` → `Alternar(0.5)`. En el `.Build.cs`: `"Engine"` alcanza para este ejemplo (`UAudioComponent` está en Engine).

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Diseñá el MetaSound y probalo
3. Creá la clase y el componente
4. Conectá la interacción con E

## Errores frecuentes

* Crear un componente nuevo en cada interacción
* Input con otro nombre que el del MetaSound
* Función no expuesta a Blueprints

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| MetaSound con Velocidad | 3 |
| Clase con componente de audio | 3 |
| Función expuesta | 2 |
| Interacción | 2 |
