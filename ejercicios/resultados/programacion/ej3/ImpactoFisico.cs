using UnityEngine;

// Ejercicio 3 (Programación): impactos físicos según velocidad y material.
// Poner en cada caja (con Rigidbody y Collider). Los objetos de metal llevan el tag "Metal".
[RequireComponent(typeof(Rigidbody))]
public class ImpactoFisico : MonoBehaviour
{
    [SerializeField] private AudioSource fuente;           // 3D
    [SerializeField] private AudioClip[] golpesMadera;
    [SerializeField] private AudioClip[] golpesMetal;

    [SerializeField] private float velocidadMinima = 0.5f;  // debajo de esto no suena
    [SerializeField] private float velocidadMaxima = 10f;   // a esta velocidad, volumen 1
    [SerializeField] private float tiempoEntreGolpes = 0.08f;

    private int ultimoMadera = -1, ultimoMetal = -1;
    private float ultimoGolpe;

    private void OnCollisionEnter(Collision choque)
    {
        float fuerza = choque.relativeVelocity.magnitude;
        if (fuerza < velocidadMinima) return;
        if (Time.time - ultimoGolpe < tiempoEntreGolpes) return; // evita rebotes duplicados
        ultimoGolpe = Time.time;

        bool esMetal = choque.collider.CompareTag("Metal");
        AudioClip clip = esMetal
            ? ElegirSinRepetir(golpesMetal, ref ultimoMetal)
            : ElegirSinRepetir(golpesMadera, ref ultimoMadera);

        float volumen = Mathf.InverseLerp(velocidadMinima, velocidadMaxima, fuerza);
        // Curva: golpes suaves bajan más rápido (más natural que lineal)
        volumen = Mathf.Pow(volumen, 0.7f);

        fuente.pitch = Random.Range(0.94f, 1.06f);
        fuente.PlayOneShot(clip, volumen);
    }

    private static AudioClip ElegirSinRepetir(AudioClip[] clips, ref int ultimo)
    {
        if (clips.Length == 1) return clips[0];
        int i;
        do { i = Random.Range(0, clips.Length); } while (i == ultimo);
        ultimo = i;
        return clips[i];
    }
}
