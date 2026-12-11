# Resolución — Ejercicio 6: Git

[Ver consigna](../../../consignas/programacion/ej6.md)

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
