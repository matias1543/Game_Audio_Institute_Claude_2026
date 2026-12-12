# Resolución — Ejercicio 3: Sistema de barks en Unity

[Ver consigna](../../../consignas/dialogo/ej3.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

### Guía de resolución

**Pasos**
1. Definir las categorías y, para cada una, su lista de líneas (clip + subtítulo)
2. Guardar por categoría la última línea y el momento del último bark
3. Al pedir un bark: verificar cooldown y prioridad antes de reproducir
4. Elegir una línea distinta de la última
5. Mostrar el subtítulo con el nombre del personaje mientras suena y ocultarlo al terminar

**Decisiones para justificar en tu entrega**
* ¿Dónde se resuelve la prioridad: en el que pide o en el gestor?
* ¿Un gestor por personaje o uno global? ¿Qué pasa si dos guardias quieren hablar a la vez?

**Pseudocódigo**
```
pedir bark(categoría):
    si está en cooldown: salir
    si está sonando una línea de historia: salir
    línea = al azar distinta de la última de esa categoría
    reproducir; mostrar subtítulo "Nombre: texto"
    marcar último uso de la categoría
pedir línea de historia:
    interrumpir el bark si suena; reproducir; mostrar subtítulo
```

**Fragmento clave**
```csharp
if (Time.time - ultimoUso[categoria] < cooldown) return;
if (sonandoHistoria) return;
```

### Ruta sin código

Wwise (**Dialogue Events**) y FMOD (**Programmer Instruments** y **Audio Tables**) resuelven la selección de líneas y la prioridad (con límites de instancias y prioridades de voz) sin código. Los subtítulos se pueden mostrar con un grafo de **Visual Scripting** que escuche el evento de inicio y fin.

### Resolución completa

<details>
<summary>Configuración e implementación completa (abrir después de intentarlo)</summary>

Ver [`BarkManager.cs`](BarkManager.cs).

**Uso desde un enemigo:**
```csharp
[SerializeField] private BarkManager barks;
void AlDetectarRuido() => barks.PedirBark(CategoriaVoz.Alerta);
```
**Notas:** el cooldown es por categoría; la prioridad se resuelve antes de reproducir. En un juego con muchos personajes, cada uno tendría su propio `BarkManager` y habría un coordinador global para que dos guardias no hablen a la vez.

</details>

## Cómo se llega

1. Seguí los pasos de la guía de resolución
2. Probá primero la no repetición con una sola categoría
3. Agregá el cooldown y después la prioridad
4. Mostrá el subtítulo y ocultalo al terminar

## Errores frecuentes

* Repetir la última línea
* Barks que interrumpen la historia
* Subtítulo que queda en pantalla

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| Pedido por categoría | 2 |
| Sin repetición | 2 |
| Cooldown | 2 |
| Prioridad | 2 |
| Subtítulo con nombre | 2 |
