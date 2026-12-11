# Ejercicio 1: Audio nativo y Blueprints

En un proyecto *First Person* de Unreal Engine 5:
* Crear un **Sound Attenuation** reutilizable para ambientes y otro para armas
* Disparo del arma: `Play Sound at Location` con un **Sound Cue** con random y modulator
* Zona de ambiente con `On Component Begin/End Overlap` y `Fade In / Fade Out`
* **Sound Concurrency** para limitar a 5 disparos simultáneos
