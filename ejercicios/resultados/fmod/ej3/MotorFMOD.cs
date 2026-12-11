using FMOD.Studio;
using FMODUnity;
using UnityEngine;

// Ejercicio 3 (FMOD): motor de vehículo con parámetro RPM.
// En FMOD: event:/Vehicle/Engine, 3D, parámetro local continuo "RPM" (0–8000).
// Tres pistas (idle, mid, high) con automatización de volumen en crossfade
// y automatización de pitch en cada capa.
public class MotorFMOD : MonoBehaviour
{
    [SerializeField] private EventReference motorEvento;
    [SerializeField] private float rpmRalenti = 900f;
    [SerializeField] private float rpmMaximo = 8000f;
    [SerializeField] private float respuesta = 3f;   // qué tan rápido sube/baja

    private EventInstance motor;
    private PARAMETER_ID idRPM;
    private float rpmActual;

    void Start()
    {
        motor = RuntimeManager.CreateInstance(motorEvento);
        RuntimeManager.AttachInstanceToGameObject(motor, gameObject);

        // Buscar el ID una vez es más eficiente que usar el nombre cada frame
        motor.getDescription(out EventDescription desc);
        desc.getParameterDescriptionByName("RPM", out PARAMETER_DESCRIPTION p);
        idRPM = p.id;

        rpmActual = rpmRalenti;
        motor.start();
    }

    void Update()
    {
        // Simulación simple: W acelera. En un juego real vendría del sistema del vehículo.
        float acelerador = Input.GetKey(KeyCode.W) ? 1f : 0f;
        float objetivo = Mathf.Lerp(rpmRalenti, rpmMaximo, acelerador);
        rpmActual = Mathf.Lerp(rpmActual, objetivo, Time.deltaTime * respuesta);

        motor.setParameterByID(idRPM, rpmActual);
    }

    void OnDestroy()
    {
        motor.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        motor.release();   // sin esto la instancia queda en memoria
    }
}
