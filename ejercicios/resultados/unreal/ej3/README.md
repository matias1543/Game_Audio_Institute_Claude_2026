# Resolución — Ejercicio 3: Wwise en Unreal

[Ver consigna](../../../consignas/unreal/ej3.md)

**Pasos:**
1. Audiokinetic Launcher > Unreal > *Integrate Wwise in Project* (con el proyecto cerrado)
2. Reutilizar el proyecto de Wwise del módulo anterior (o copiar sus Work Units)
3. En Unreal: *Wwise Browser* → arrastrar eventos al Content Browser (se crean `AkAudioEvent`)
4. Pasos: Anim Notify **AkEvent** / *Post Event* con `Set Switch` (Surface) antes, usando el mismo trace del ejercicio 2
5. Vida: `Set RTPC Value` (`PlayerHealth`) en el evento de daño
6. Estado: `Set State` (`GameState`) al empezar/terminar combate
7. Interior: `AkSpatialAudioVolume` cubriendo la habitación (Enable Room, Enable Surface Reflectors), `AkAcousticPortal` en la puerta
8. Play → Wwise *Remote > Connect* → Profiler
