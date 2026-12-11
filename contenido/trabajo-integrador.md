# Trabajo Integrador

* En esta etapa integramos todo lo visto: diseño sonoro, música adaptativa, middleware, motor y trabajo en equipo
* Tiene dos partes: **minijuegos de práctica** y un **videojuego original** en equipo interdisciplinario

## Parte 1: minijuegos de práctica

* Antes del proyecto final, hacemos el audio completo de **dos minijuegos** cortos (pueden ser proyectos de ejemplo de Unity o Unreal, o *game jams* existentes con licencia abierta)
* Por cada minijuego:
  * Asset list completa
  * Todos los SFX, ambientes, UI y música
  * Implementación con **Wwise** (minijuego 1) y **FMOD** (minijuego 2)
  * Video de gameplay de 1 a 2 minutos con el audio final

## Parte 2: videojuego original

* Se forman equipos con perfiles de **Programación, Game Art, Game Design, Testing** y **Audio**
* El equipo de audio es responsable de toda la identidad sonora del juego

### Entregables de audio

1. **Documento de diseño de audio (Audio Design Document)**
   * Identidad sonora y referencias
   * Mapa musical (zonas, estados, transiciones)
   * Estructura de mezcla (buses, snapshots/states, prioridades)
   * Lista de eventos y parámetros que tiene que llamar programación
2. **Asset list** en planilla con estado de cada sonido
3. **Proyecto de middleware** (Wwise o FMOD) ordenado y con nomenclatura consistente
4. **Implementación** en el motor, versionada en Git (con LFS)
5. **Build jugable** del juego
6. **Video de portfolio** (gameplay con audio final, 2 a 3 minutos) y un **breakdown** donde explicás tus decisiones

### Etapas

| Semana | Hito |
|---|---|
| 1 | Formación de equipos, concepto, referencias sonoras |
| 2 | Audio Design Document y asset list |
| 3 | Prototipo jugable con audio temporal (*placeholders*) |
| 4 | Producción de assets e implementación |
| 5 | Música adaptativa y mezcla |
| 6 | Testing, corrección de errores y optimización |
| 7 | Mezcla final, loudness, build y video |
| 8 | Presentación y devolución |

### Checklist antes de entregar

* [ ] No hay sonidos que se repitan de forma evidente
* [ ] No hay sonidos que queden sonando cuando no deberían (loops colgados)
* [ ] Las transiciones de música son cuantizadas y sin cortes
* [ ] Los diálogos y la información de gameplay se entienden siempre
* [ ] El menú de opciones tiene sliders de volumen (Master, Música, SFX, Voces)
* [ ] La mezcla está en un rango de loudness razonable (referencia: ≈ −24 LUFS en PC/consola, ≈ −18 LUFS en mobile)
* [ ] El proyecto compila y el build funciona en otra computadora
* [ ] El repositorio no contiene carpetas generadas (`Library/`, `Intermediate/`, `Saved/`, `GeneratedSoundBanks/` si se regeneran)

### Testing de audio

* Jugar el juego **completo** al menos una vez solo escuchando
* Probar casos extremos: muchos enemigos a la vez, pausar en medio de una transición, morir durante un stinger
* Revisar el **profiler** (Wwise/FMOD/Unreal Insights): cantidad de voces, memoria, CPU
* Probar en **auriculares, parlantes de notebook y monitores**

### Preparación para publicación

* Configurar compresión por plataforma
* Revisar el peso total del audio en el build
* Créditos de librerías y licencias de sonidos usados
* Página del juego (itch.io, Steam) con video y capturas

## Postmortem

* Al terminar, cada equipo escribe un **postmortem**: un análisis honesto del proyecto

```
1. Qué salió bien (3 a 5 puntos)
2. Qué salió mal (3 a 5 puntos)
3. Qué aprendimos
4. Qué haríamos distinto
5. Números: cantidad de assets, eventos, horas, tamaño del audio en el build
```

* Los criterios de evaluación están en [evaluación y rúbricas](evaluacion.md)

## Seminarios

Dos seminarios extracurriculares para complementar la formación:

1. **Audio inmersivo y VR**: binaural, ambisonics, Steam Audio y Meta XR Audio SDK; diseño para experiencias en primera persona
2. **Industria y portfolio**: cómo armar un reel de Game Audio, cómo presentarse a estudios, freelance vs. relación de dependencia, game jams como experiencia (Global Game Jam, Ludum Dare)

## Salida laboral y portfolio

### Perfiles

* Game Audio Designer / Sound Designer para videojuegos
* Audio Implementer / Technical Sound Designer
* Audio Programmer
* Compositor/a de música adaptativa
* Especialista en audio espacial e inmersivo (VR/AR)
* Dialogue / VO Designer

### Portfolio

* **Rediseños de sonido** (*sound replacement*): tomar un video de gameplay, quitarle el audio y hacerlo de cero. Es la pieza más pedida
* **Proyectos implementados**: mostrar el proyecto de Wwise/FMOD y el motor, no solo el resultado
* **Breakdowns**: video o texto explicando decisiones (capas, lógica, mezcla)
* **Game jams**: demuestran trabajo en equipo y entregas reales
* Certificaciones oficiales gratuitas: **Wwise 101 / 201 / 251 / 301** (Audiokinetic) y cursos oficiales de FMOD

### Lecturas para seguir
* Libro: *The Game Audio Strategy Guide* — Gina Zdanowicz & Spencer Bambrick
* Libro: *Game Audio Implementation* — Richard Stevens & Dave Raybould
* [GDC Vault — Audio](https://gdcvault.com/)
* [Game Audio Network Guild (G.A.N.G.)](https://www.audiogang.org/)
