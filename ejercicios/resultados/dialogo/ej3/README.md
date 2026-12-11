# Resolución — Ejercicio 3: Sistema de barks en Unity

[Ver consigna](../../../consignas/dialogo/ej3.md)

Ver [`BarkManager.cs`](BarkManager.cs).

**Uso desde un enemigo:**
```csharp
[SerializeField] private BarkManager barks;
void AlDetectarRuido() => barks.PedirBark(CategoriaVoz.Alerta);
```
**Notas:** el cooldown es por categoría; la prioridad se resuelve antes de reproducir. En un juego con muchos personajes, cada uno tendría su propio `BarkManager` y habría un coordinador global para que dos guardias no hablen a la vez.
