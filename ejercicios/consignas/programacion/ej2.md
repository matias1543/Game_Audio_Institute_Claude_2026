# Ejercicio 2: Zonas de ambiente

* Crear 2 zonas con `BoxCollider` en modo trigger: **Bosque** y **Cueva**
* Cada zona tiene su ambiente (loop 2D estéreo)
* Al entrar a una zona, el ambiente de la otra hace **fade out** y el nuevo **fade in** en 2 segundos (usar una corrutina o `Mathf.MoveTowards` en `Update`)
* Usar `CompareTag("Player")`
