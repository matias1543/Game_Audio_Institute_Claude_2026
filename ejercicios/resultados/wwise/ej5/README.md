# Resolución — Ejercicio 5: Música interactiva

[Ver consigna](../../../consignas/wwise/ej5.md)

**Estructura de referencia:**
```
Music_Forest (Music Switch Container — State: GameState)
├── Exploration (Playlist: Random Step continuo)
│   ├── Seg_Explore_A
│   └── Seg_Explore_B
└── Combat (Playlist: Random Step continuo)
    ├── Seg_Combat_A
    └── Seg_Combat_B
```
* Cada segmento con **Entry Cue** después de la anacrusa y **Exit Cue** antes de la cola (pre-entry y post-exit con la reverb)
* **Transition Matrix**:
  * Exploration → Combat: Exit source at **Next Bar**, *Use transition segment* `Seg_Trans_ToCombat`, fade out de origen 0,5 s
  * Combat → Exploration: Exit at **Next Bar**, fade out 2 compases (según tempo, ej. 4 s a 120 BPM 4/4), fade in del destino desde *Entry Cue*
* Stinger: Trigger `Found_Item`; en el Switch Container pestaña *Stingers*: segmento `Stg_Discovery`, Play at **Next Beat**, *Don't play this stinger again for* 2 s
* En Unity: `AkSoundEngine.PostTrigger("Found_Item", gameObject)` o un campo `AK.Wwise.Trigger` con `.Post(gameObject)`
