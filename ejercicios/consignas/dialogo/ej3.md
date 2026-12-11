# Ejercicio 3: Sistema de barks en Unity

Programar un `BarkManager` en Unity que:
* Reciba pedidos de bark por **categoría** (`Alerta`, `Busqueda`, `Combate`)
* No repita la última línea de cada categoría
* Tenga **cooldown** por categoría (ej. 4 s)
* Respete **prioridad**: una línea de historia interrumpe un bark, un bark no interrumpe una línea de historia
* Muestre el **subtítulo** con el nombre del personaje mientras suena
