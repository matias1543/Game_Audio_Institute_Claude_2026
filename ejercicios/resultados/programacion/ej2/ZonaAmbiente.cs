using System.Collections;
using UnityEngine;

// Ejercicio 2 (Programación): zonas de ambiente con crossfade.
// Poner este script en cada zona (BoxCollider con Is Trigger activado).
// El jugador necesita el tag "Player" y un Rigidbody o CharacterController.
[RequireComponent(typeof(Collider))]
public class ZonaAmbiente : MonoBehaviour
{
    [SerializeField] private AudioSource ambiente;   // loop 2D estéreo, Play On Awake desactivado
    [SerializeField] private float volumenObjetivo = 1f;
    [SerializeField] private float duracionFade = 2f;

    // Zona activa compartida por todas las zonas
    private static ZonaAmbiente zonaActual;
    private Coroutine fade;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player") || zonaActual == this) return;

        if (zonaActual != null)
            zonaActual.FadeA(0f);

        zonaActual = this;
        FadeA(volumenObjetivo);
    }

    private void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag("Player") || zonaActual != this) return;
        zonaActual = null;
        FadeA(0f);
    }

    private void FadeA(float destino)
    {
        if (fade != null) StopCoroutine(fade);
        fade = StartCoroutine(Fade(destino));
    }

    private IEnumerator Fade(float destino)
    {
        if (destino > 0f && !ambiente.isPlaying)
        {
            ambiente.volume = 0f;
            ambiente.Play();
        }

        float inicio = ambiente.volume;
        float t = 0f;
        while (t < duracionFade)
        {
            t += Time.deltaTime;
            ambiente.volume = Mathf.Lerp(inicio, destino, t / duracionFade);
            yield return null;
        }
        ambiente.volume = destino;
        if (destino == 0f) ambiente.Stop();
    }
}
