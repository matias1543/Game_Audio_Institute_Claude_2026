using UnityEngine;

// Ejercicio 5 (Unity): pasos sincronizados con Animation Events.
// En cada clip de animación (caminar/correr), agregar un Animation Event llamado "Paso"
// en el frame en que cada pie toca el piso.
public class PasosAnimacion : MonoBehaviour
{
    [SerializeField] private AudioSource fuente;      // 3D, mono, en los pies o en la raíz
    [SerializeField] private AudioClip[] pasos;       // al menos 6 variaciones
    [SerializeField] [Range(0f, 0.2f)] private float variacionPitch = 0.05f;
    [SerializeField] [Range(0f, 0.3f)] private float variacionVolumen = 0.1f;

    private int ultimo = -1;

    // Llamado desde el Animation Event "Paso"
    public void Paso()
    {
        if (pasos.Length == 0) return;

        int i;
        do { i = Random.Range(0, pasos.Length); }
        while (pasos.Length > 1 && i == ultimo);
        ultimo = i;

        fuente.pitch = 1f + Random.Range(-variacionPitch, variacionPitch);
        fuente.PlayOneShot(pasos[i], 1f - Random.Range(0f, variacionVolumen));
    }

    // Si el Animator mezcla caminar y correr, los dos clips pueden disparar el evento
    // a la vez. Una solución: recibir el peso del clip y sonar solo si es el dominante:
    public void PasoConPeso(AnimationEvent e)
    {
        if (e.animatorClipInfo.weight < 0.5f) return;
        Paso();
    }
}
