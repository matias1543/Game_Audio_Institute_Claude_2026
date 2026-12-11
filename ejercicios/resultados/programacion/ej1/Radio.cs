using System.Collections;
using UnityEngine;

// Ejercicio 1 (Programación): radio interactiva con clic, música y estaciones.
public class Radio : MonoBehaviour
{
    [SerializeField] private AudioSource musica;      // fuente 3D con loop
    [SerializeField] private AudioSource efectos;     // fuente 3D para clics
    [SerializeField] private AudioClip clic;
    [SerializeField] private AudioClip estatica;      // ruido entre estaciones (bonus)
    [SerializeField] private AudioClip[] estaciones;

    private bool encendida;
    private int estacionActual;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            Alternar();

        if (!encendida) return;

        if (Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyDown(KeyCode.Equals))
            CambiarEstacion(+1);
        if (Input.GetKeyDown(KeyCode.KeypadMinus) || Input.GetKeyDown(KeyCode.Minus))
            CambiarEstacion(-1);
    }

    private void Alternar()
    {
        encendida = !encendida;
        efectos.PlayOneShot(clic);

        if (encendida)
        {
            musica.clip = estaciones[estacionActual];
            // pequeño retraso para que el clic se escuche antes que la música
            musica.PlayDelayed(0.08f);
        }
        else
        {
            musica.Stop();
        }
    }

    private void CambiarEstacion(int direccion)
    {
        estacionActual = (estacionActual + direccion + estaciones.Length) % estaciones.Length;
        StopAllCoroutines();
        StartCoroutine(Sintonizar());
    }

    private IEnumerator Sintonizar()
    {
        musica.Stop();
        if (estatica != null)
        {
            efectos.PlayOneShot(estatica, 0.6f);
            yield return new WaitForSeconds(0.4f);
        }
        musica.clip = estaciones[estacionActual];
        // Arranca la nueva estación en un punto al azar, como una radio real
        musica.time = Random.Range(0f, musica.clip.length * 0.8f);
        musica.Play();
    }
}
