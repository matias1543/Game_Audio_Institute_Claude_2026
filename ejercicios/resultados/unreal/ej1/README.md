# Resolución — Ejercicio 1: Audio nativo y Blueprints

[Ver consigna](../../../consignas/unreal/ej1.md)

**Blueprint de referencia (en el arma / BP_FirstPersonCharacter):**
* `InputAction Fire` → `Play Sound at Location` (Sound: `SC_Pistol`, Location: socket `Muzzle`, Attenuation: `ATT_Weapons`, Concurrency: `CON_Weapons`)
* `SC_Pistol` (Sound Cue): `Wave Player × 6` → `Random (sin repetición)` → `Modulator` (Pitch 0,95–1,05, Volume 0,9–1) → Output
* `ATT_Weapons`: Inner Radius 200, Falloff 4000, Natural Sound, LPF por distancia activado
* `CON_Weapons`: Max Count 5, Resolution Rule *Stop Oldest*
* Zona de ambiente: Actor con `Box Collision` + `Audio Component` (Auto Activate desactivado):
  * `On Component Begin Overlap` (Cast to Player) → `Fade In` 2 s
  * `On Component End Overlap` → `Fade Out` 2 s
