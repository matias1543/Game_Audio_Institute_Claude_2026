using UnityEngine;

// Ejercicio 4 (Wwise): RTPC de vida y State de juego.
// En Wwise:
//  - RTPC "PlayerHealth" (0–100, default 100)
//      * Bus SFX: Low-pass filter con curva: 100→30 = 0, 30→0 sube hasta ~60
//      * Loop "Heartbeat": volumen -96 dB en 100–35, sube hasta 0 dB en 0
//  - State Group "GameState": Exploration, Combat, Pause
//      * En Pause: bus SFX -12 dB y Low-pass 50
//  - Eventos: Play_Heartbeat (loop, se inicia una vez)
public class VidaYEstadosWwise : MonoBehaviour
{
    [SerializeField] private AK.Wwise.RTPC vidaRTPC;
    [SerializeField] private AK.Wwise.Event latido;
    [SerializeField] private AK.Wwise.State exploracion, combate, pausa;

    [SerializeField] private float vida = 100f;
    private AK.Wwise.State estadoAntesDePausa;
    private bool pausado;

    void Start()
    {
        latido.Post(gameObject);
        exploracion.SetValue();
        estadoAntesDePausa = exploracion;
        EnviarVida();
    }

    void Update()
    {
        // Teclas de prueba
        if (Input.GetKeyDown(KeyCode.DownArrow)) CambiarVida(-10f);
        if (Input.GetKeyDown(KeyCode.UpArrow))   CambiarVida(+10f);

        if (Input.GetKeyDown(KeyCode.C) && !pausado)
        {
            estadoAntesDePausa = estadoAntesDePausa == combate ? exploracion : combate;
            estadoAntesDePausa.SetValue();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausado = !pausado;
            (pausado ? pausa : estadoAntesDePausa).SetValue();
        }
    }

    private void CambiarVida(float delta)
    {
        vida = Mathf.Clamp(vida + delta, 0f, 100f);
        EnviarVida();
    }

    // RTPC global (sin gameObject) porque afecta a un bus
    private void EnviarVida() => vidaRTPC.SetGlobalValue(vida);

    void OnDestroy() => latido.Stop(gameObject);
}
