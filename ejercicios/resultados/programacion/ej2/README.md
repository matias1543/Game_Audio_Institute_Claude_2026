# Resolución — Ejercicio 2: Zonas de ambiente

[Ver consigna](../../../consignas/programacion/ej2.md)

Ver [`ZonaAmbiente.cs`](ZonaAmbiente.cs).

**Notas:** la variable `static zonaActual` hace que todas las zonas compartan cuál está activa, así al entrar a una se apaga la otra. Si las zonas se superponen, la última en la que se entró gana. Se detiene la corrutina anterior antes de empezar otra para evitar dos fades peleando por el mismo volumen.
