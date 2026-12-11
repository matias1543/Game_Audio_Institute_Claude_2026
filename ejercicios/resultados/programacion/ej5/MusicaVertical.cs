using UnityEngine;

// Ejercicio 5 (Programación): remezcla vertical nativa con fundidos.
// Asignar 4 AudioSources (2D) con los stems: 0 pads, 1 bajo, 2 percusión, 3 melodía.
// Todos los stems deben tener exactamente la misma duración.
public class MusicaVertical : MonoBehaviour
{
    [SerializeField] private AudioSource[] capas = new AudioSource[4];
    [SerializeField] private float duracionFade = 1f;
    [Range(0, 3)] [SerializeField] private int intensidad = 0;

    private float[] objetivo;

    void Start()
    {
        objetivo = new float[capas.Length];
        double inicio = AudioSettings.dspTime + 0.2; // margen para que todas arranquen juntas

        for (int i = 0; i < capas.Length; i++)
        {
            capas[i].loop = true;
            capas[i].playOnAwake = false;
            capas[i].volume = 0f;
            capas[i].PlayScheduled(inicio);
        }
        SetIntensidad(intensidad);
        for (int i = 0; i < capas.Length; i++) capas[i].volume = objetivo[i]; // sin fade al inicio
    }

    public void SetIntensidad(int nivel)
    {
        intensidad = Mathf.Clamp(nivel, 0, capas.Length - 1);
        for (int i = 0; i < capas.Length; i++)
            objetivo[i] = i <= intensidad ? 1f : 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetIntensidad(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetIntensidad(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetIntensidad(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SetIntensidad(3);

        float paso = Time.deltaTime / duracionFade;
        for (int i = 0; i < capas.Length; i++)
            capas[i].volume = Mathf.MoveTowards(capas[i].volume, objetivo[i], paso);
    }
}
