# Resolución — Ejercicio 6: Git

[Ver consigna](../../../consignas/programacion/ej6.md)

> **Modo examen:** mirá esta resolución **después** de intentar el ejercicio. Es una respuesta de referencia: tu versión puede ser distinta y estar muy bien si cumple los criterios de la autocorrección.

## Respuesta

Archivos de referencia: [`.gitignore`](.gitignore) y [`.gitattributes`](.gitattributes).

**Comandos:**
```bash
cd MiProyecto
git init
git lfs install
# copiar .gitignore y .gitattributes
git add .gitattributes .gitignore
git commit -m "Configuración de Git y LFS"
git add .
git commit -m "Proyecto inicial con escena TestAudio"
git branch -M main
git remote add origin https://github.com/USUARIO/REPO.git
git push -u origin main
```

**Verificar:** `git lfs ls-files` debe listar los `.wav`. En GitHub, la carpeta `Library/` **no** debe aparecer.

## Cómo se llega

1. Creá el repositorio
2. Configurá LFS antes del primer commit con audio
3. Hacé un commit por ejercicio
4. Subilo y pegá el enlace

## Errores frecuentes

* LFS después de commitear audio
* Subir `Library/`
* Mensajes poco descriptivos

## Autocorrección (sobre 10)

| Criterio | Puntos |
|---|---|
| .gitignore de Unity | 2 |
| LFS para audio | 3 |
| 5 commits descriptivos | 3 |
| Subido | 2 |
