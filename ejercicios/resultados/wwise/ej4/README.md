# Resolución — Ejercicio 4: RTPC y States

[Ver consigna](../../../consignas/wwise/ej4.md)

Ver [`VidaYEstadosWwise.cs`](VidaYEstadosWwise.cs).

**En Wwise:**
* RTPC `PlayerHealth` (Game Parameter, rango 0–100, default 100)
* En el **bus SFX** > pestaña RTPC: *Low-pass filter* con curva 100→30 = 0 y 0 = 60
* Loop `Heartbeat`: RTPC sobre *Voice Volume*: −96 dB de 100 a 35, 0 dB en 0. Activar **virtual voice** *Continue to play* para que no consuma cuando está a −96
* State Group `GameState`; en el bus SFX, pestaña *States*: `Pause` = Voice Volume −12, Low-pass 50
* *State transition time* de 0,3 s para que el cambio no sea brusco
