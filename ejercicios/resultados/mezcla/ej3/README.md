# Resolución — Ejercicio 3: QA y bug reports

[Ver consigna](../../../consignas/mezcla/ej3.md)

**Ejemplo:**
```
Título: [AUDIO] La música de combate no vuelve a exploración si el enemigo muere en el agua
Build: 0.3.1 (PC, Editor)
Severidad: Media
Pasos:
  1. Entrar en combate con el lobo cerca del lago
  2. Llevarlo al agua y matarlo ahí
Resultado esperado: transición a música de exploración en el próximo compás
Resultado actual: la música de combate sigue en loop hasta reiniciar el nivel
Frecuencia: 4/5
Adjuntos: video_bug_musica.mp4, captura del Profiler (State GameState = Combat)
```
**Criterio:** pasos reproducibles, un solo problema por reporte, severidad justificada.
