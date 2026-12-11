# Resolución — Ejercicio 3: Secuenciador y Quartz

[Ver consigna](../../../consignas/metasounds/ej3.md)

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
