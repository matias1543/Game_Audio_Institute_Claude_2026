# Ejercicio 3: Impactos físicos

* Crear 10 cajas con `Rigidbody` que se puedan empujar o tirar
* Al chocar, reproducir un sonido de impacto:
  * Volumen proporcional a `relativeVelocity.magnitude`
  * Elegir el clip con **random sin repetición**
  * Ignorar choques muy suaves
* Bonus: dos sets de sonidos según el `tag` del objeto contra el que choca (madera / metal)
