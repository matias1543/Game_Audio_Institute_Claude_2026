using FMOD.Studio;
using FMODUnity;
using UnityEngine;

// Ejercicio 4 (FMOD): música adaptativa.
// En FMOD: event:/Music/Bosque (2D) con:
//  - Parámetro local "Intensidad" (0–3): automatiza el volumen de las capas
//  - Parámetro local "Combate" (labeled: No, Si): transition markers cuantizados
//    a la sección de combate (y de vuelta) con transition timeline
//  - Parámetro local "Stinger" (discreto 0–3): cada valor activa un instrumento
//    cuantizado en una pista de stingers; se vuelve a 0 después de dispararlo
public class MusicaFMOD : MonoBehaviour
{
    [SerializeField] private EventReference musicaEvento;
    private EventInstance musica;

    void Start()
    {
        musica = RuntimeManager.CreateInstance(musicaEvento);
        musica.start();
    }

    public void SetIntensidad(float valor) => musica.setParameterByName("Intensidad", valor);

    public void SetCombate(bool enCombate) =>
        musica.setParameterByNameWithLabel("Combate", enCombate ? "Si" : "No");

    public void DispararStinger(int tipo)
    {
        musica.setParameterByName("Stinger", tipo);
        Invoke(nameof(ResetStinger), 0.1f);
    }

    private void ResetStinger() => musica.setParameterByName("Stinger", 0);

    void Update()
    {
        // Teclas de prueba
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetIntensidad(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetIntensidad(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetIntensidad(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SetIntensidad(3);
        if (Input.GetKeyDown(KeyCode.C)) SetCombate(true);
        if (Input.GetKeyDown(KeyCode.V)) SetCombate(false);
        if (Input.GetKeyDown(KeyCode.T)) DispararStinger(1);
    }

    void OnDestroy()
    {
        musica.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        musica.release();
    }
}
