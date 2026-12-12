# Resolución — Ejercicio 4: RTPC y States

[Ver consigna](../../../consignas/wwise/ej4.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Crear el RTPC `PlayerHealth` (0–100) y dibujar sus curvas en el bus SFX y en el loop del latido
2. Crear el State Group `GameState` y configurar el estado `Pause` en el bus SFX
3. En Unity: enviar el valor de la vida al RTPC cada vez que cambia (no en cada frame)
4. Cambiar el estado al pausar y al entrar o salir de combate
5. Configurar la voz virtual del latido para que no consuma cuando está en silencio

**Decisiones para justificar en tu entrega**
* ¿Por qué enviar el RTPC solo cuando la vida cambia?
* ¿Qué tiempo de transición entre estados suena natural?

**Pseudocódigo**
```
al cambiar la vida:
    fijar RTPC PlayerHealth = vida (global)
al pausar o reanudar:
    fijar State GameState = Pause o el estado anterior
al empezar o terminar un combate:
    fijar State GameState = Combat o Exploration
```

**Fragmento clave**
```csharp
vidaRtpc.SetGlobalValue(vida);        // AK.Wwise.RTPC
estadoPausa.SetValue();                // AK.Wwise.State
```

### Ruta sin código

Las curvas del RTPC, el latido y los estados se configuran **sin código en Wwise**. En Unity, el envío del valor se puede hacer con un grafo de **Visual Scripting**; para probar sin juego, el **Soundcaster** de Wwise permite mover el RTPC y cambiar estados a mano.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`VidaYEstadosWwise.cs`](VidaYEstadosWwise.cs).

**En Wwise:**
* RTPC `PlayerHealth` (Game Parameter, rango 0–100, default 100)
* En el **bus SFX** > pestaña RTPC: *Low-pass filter* con curva 100→30 = 0 y 0 = 60
* Loop `Heartbeat`: RTPC sobre *Voice Volume*: −96 dB de 100 a 35, 0 dB en 0. Activar **virtual voice** *Continue to play* para que no consuma cuando está a −96
* State Group `GameState`; en el bus SFX, pestaña *States*: `Pause` = Voice Volume −12, Low-pass 50
* *State transition time* de 0,3 s para que el cambio no sea brusco

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Dibujá las curvas del RTPC
3. Configurá el State Group
4. Probá con teclas

## Errores frecuentes

* Enviar el RTPC cada frame
* Curvas que saltan
* State que no se restaura al salir de la pausa

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| RTPC con low pass y latido | 4 |
| State Group | 3 |
| Pausa con −12 dB y filtro | 2 |
| Video | 1 |
