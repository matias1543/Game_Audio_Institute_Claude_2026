using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// Ejercicio 4 (Programación): sliders de volumen + snapshot de pausa.
// Parámetros expuestos en el Audio Mixer: VolMusic, VolSFX, VolAmbience, VolUI
// Snapshots: Normal y Pausa
public class OpcionesAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider sliderMusica, sliderSFX, sliderAmbiente, sliderUI;
    [SerializeField] private AudioMixerSnapshot normal, pausa;
    [SerializeField] private GameObject panelPausa;

    private bool pausado;

    void Start()
    {
        Configurar(sliderMusica,   "VolMusic");
        Configurar(sliderSFX,      "VolSFX");
        Configurar(sliderAmbiente, "VolAmbience");
        Configurar(sliderUI,       "VolUI");
    }

    private void Configurar(Slider slider, string parametro)
    {
        slider.minValue = 0.0001f;   // evita log10(0) = -infinito
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat(parametro, 1f);
        Aplicar(parametro, slider.value);
        slider.onValueChanged.AddListener(v => Aplicar(parametro, v));
    }

    private void Aplicar(string parametro, float valorLineal)
    {
        mixer.SetFloat(parametro, Mathf.Log10(valorLineal) * 20f);
        PlayerPrefs.SetFloat(parametro, valorLineal);   // recordar entre partidas
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausado = !pausado;
            (pausado ? pausa : normal).TransitionTo(0.3f);
            panelPausa.SetActive(pausado);
            Time.timeScale = pausado ? 0f : 1f;
            // Nota: TransitionTo usa tiempo no escalado, así que funciona con timeScale = 0
        }
    }
}
