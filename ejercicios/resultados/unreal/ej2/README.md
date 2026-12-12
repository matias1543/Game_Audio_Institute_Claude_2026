# Resolución — Ejercicio 2: Pasos con Anim Notify y Physical Materials

[Ver consigna](../../../consignas/unreal/ej2.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Definir los Surface Types y crear los Physical Materials
2. Asignarlos a los materiales de los pisos
3. Crear un Anim Notify propio que, al dispararse, trace una línea hacia abajo desde el pie
4. Leer el Surface Type del resultado y elegir el sonido
5. Agregar el notify en cada apoyo de las animaciones

**Decisiones para justificar en tu entrega**
* ¿Line trace simple o complejo? ¿Por qué conviene el simple?
* ¿El sonido por superficie se elige en el notify o en un asset de datos (tabla o mapa)?

**Pseudocódigo**
```
al recibir el notify (con el nombre del hueso del pie):
    origen = posición del hueso; destino = origen - 50 cm en Z
    si la línea choca: superficie = surface type del hit
    sonido = tabla[superficie] o sonido por defecto
    reproducir sonido en la posición del impacto
```

**Fragmento clave**
```cpp
EPhysicalSurface Superficie = UPhysicalMaterial::DetermineSurfaceType(Hit.PhysMaterial.Get());
```

### Ruta sin código

La **versión con Blueprints** está descripta en la resolución completa: un Blueprint de `AnimNotify` con *Received_Notify* → *Line Trace By Channel* → *Get Surface Type* → *Switch on EPhysicalSurface* → *Play Sound at Location*. Es la ruta recomendada si no programás.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Versión C++: [`AnimNotify_Paso.h`](AnimNotify_Paso.h) y [`AnimNotify_Paso.cpp`](AnimNotify_Paso.cpp). Agregar `"PhysicsCore"` a los módulos del `.Build.cs`.

**Configuración:**
* *Project Settings > Physics > Physical Surface*: `SurfaceType1` = Grass, `SurfaceType2` = Wood, `SurfaceType3` = Metal
* Crear `PM_Grass`, `PM_Wood`, `PM_Metal` (Physical Material) con su Surface Type
* Asignarlos en los materiales de los pisos (*Phys Material*) o en el override del componente
* En las animaciones: *Add Notify > Paso por superficie* en cada apoyo, con `Hueso` = `foot_l` o `foot_r`

**Versión Blueprint:** crear un Blueprint de `AnimNotify`, sobreescribir `Received_Notify`: `Get Socket Location` → `Line Trace By Channel` (Trace Complex desactivado) → `Break Hit Result` → `Get Surface Type` → `Switch on EPhysicalSurface` → `Play Sound at Location`.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Asigná los Physical Materials a los pisos
3. Creá el notify con el trace
4. Probá las 3 superficies

## Errores frecuentes

* Trace que empieza dentro del piso
* Superficie sin asignar (suena siempre la por defecto)
* Notify en un solo pie

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| 3 Physical Materials | 2 |
| Notify con trace | 3 |
| Sonido por superficie | 3 |
| Video | 2 |
