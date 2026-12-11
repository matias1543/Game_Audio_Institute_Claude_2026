using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

// Ejercicio 5 (FMOD): VCAs en el menú y snapshot bajo el agua.
// En FMOD:
//  - VCAs: vca:/Music, vca:/SFX, vca:/Ambience, vca:/Voice
//  - Snapshot: snapshot:/Underwater (low pass en SFX y Ambience + send a reverb)
//  - Sidechain: compresor en el bus Music con sidechain desde el bus Voice
public class MezclaFMOD : MonoBehaviour
{
    [SerializeField] private Slider sliderMusica, sliderSFX, sliderAmbiente, sliderVoz;
    [SerializeField] private EventReference snapshotAgua;

    private EventInstance agua;

    void Start()
    {
        Conectar(sliderMusica,   "vca:/Music");
        Conectar(sliderSFX,      "vca:/SFX");
        Conectar(sliderAmbiente, "vca:/Ambience");
        Conectar(sliderVoz,      "vca:/Voice");
    }

    private void Conectar(Slider slider, string ruta)
    {
        VCA vca = RuntimeManager.GetVCA(ruta);
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat(ruta, 1f);
        vca.setVolume(slider.value);   // FMOD aplica su propia curva al volumen lineal
        slider.onValueChanged.AddListener(v =>
        {
            vca.setVolume(v);
            PlayerPrefs.SetFloat(ruta, v);
        });
    }

    // Llamar desde un trigger de agua (o desde la cámara al sumergirse)
    public void EntrarAgua()
    {
        if (agua.isValid()) return;
        agua = RuntimeManager.CreateInstance(snapshotAgua);
        agua.start();
    }

    public void SalirAgua()
    {
        if (!agua.isValid()) return;
        agua.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        agua.release();
        agua.clearHandle();
    }
}
