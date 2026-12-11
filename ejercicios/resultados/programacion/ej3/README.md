# Resolución — Ejercicio 3: Impactos físicos

[Ver consigna](../../../consignas/programacion/ej3.md)

Ver [`ImpactoFisico.cs`](ImpactoFisico.cs).

**Notas:** `InverseLerp` convierte la velocidad a un valor 0–1; la potencia 0,7 hace la curva más natural. El tiempo mínimo entre golpes evita que un objeto apoyado dispare decenas de sonidos por rebotes mínimos. Para más materiales, conviene un `ScriptableObject` por material (ver teoría).
