# Resolución — Ejercicio 3: Secuenciador y Quartz

[Ver consigna](../../../consignas/metasounds/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

**Grafo:**
```
Input BPM (Float, 120), Input Intensidad (Int 0–2)
On Play → Trigger Repeat (Period = 60 / BPM / 4)  ← semicorcheas
       → Trigger Counter (Reset at 16) → Value (Int 0..15)
Bombo: Trigger Sequence / Array Get(patrón_bombo[step]) → Wave Player (kick)
Hi-hat: igual con patrón_hh, ganancia = Intensidad >= 1
Bajo: Array Get(notas_bajo[step]) → MIDI to Frequency → Oscilador Saw → Filtro → Envolvente AD, ganancia = Intensidad >= 2
Suma → Out Stereo
```
**Quartz (Blueprint):** `Get Quartz Subsystem` → `Create New Clock` (120 BPM, 4/4) → `Start Clock`. Al tomar el objeto: `Audio Component.Play Quantized` (Quantization Boundary: *Bar*). Para que el secuenciador y Quartz queden alineados, iniciar el MetaSound también con `Play Quantized` en el primer compás.

## Cómo se llega

1. Armá el reloj de semicorcheas
2. Agregá el contador de 16 pasos
3. Sumá capas según Intensidad
4. Agregá el stinger con Quartz

## Errores frecuentes

* Período mal calculado (60 / BPM es una negra)
* Capas que entran fuera de tiempo
* Stinger sin cuantizar

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Secuenciador de 16 pasos a 120 BPM | 3 |
| Capas por intensidad | 3 |
| Stinger con Quartz | 3 |
| Prueba | 1 |
