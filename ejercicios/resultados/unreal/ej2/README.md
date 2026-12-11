# Resolución — Ejercicio 2: Pasos con Anim Notify y Physical Materials

[Ver consigna](../../../consignas/unreal/ej2.md)

Versión C++: [`AnimNotify_Paso.h`](AnimNotify_Paso.h) y [`AnimNotify_Paso.cpp`](AnimNotify_Paso.cpp). Agregar `"PhysicsCore"` a los módulos del `.Build.cs`.

**Configuración:**
* *Project Settings > Physics > Physical Surface*: `SurfaceType1` = Grass, `SurfaceType2` = Wood, `SurfaceType3` = Metal
* Crear `PM_Grass`, `PM_Wood`, `PM_Metal` (Physical Material) con su Surface Type
* Asignarlos en los materiales de los pisos (*Phys Material*) o en el override del componente
* En las animaciones: *Add Notify > Paso por superficie* en cada apoyo, con `Hueso` = `foot_l` o `foot_r`

**Versión Blueprint:** crear un Blueprint de `AnimNotify`, sobreescribir `Received_Notify`: `Get Socket Location` → `Line Trace By Channel` (Trace Complex desactivado) → `Break Hit Result` → `Get Surface Type` → `Switch on EPhysicalSurface` → `Play Sound at Location`.
