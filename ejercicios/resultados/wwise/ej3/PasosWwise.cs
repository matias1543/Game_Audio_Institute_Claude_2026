using UnityEngine;

// Ejercicio 3 (Wwise): pasos por superficie.
// En Wwise: Switch Group "Surface" con Grass, Wood, Metal.
// Evento Play_Footstep -> Switch Container "Footsteps" asignado a Surface.
// En Unity: los pisos llevan el tag "Grass", "Wood" o "Metal".
public class PasosWwise : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event pasoEvento;
    [SerializeField] private AK.Wwise.Switch switchGrass;
    [SerializeField] private AK.Wwise.Switch switchWood;
    [SerializeField] private AK.Wwise.Switch switchMetal;
    [SerializeField] private float distanciaRayo = 1.5f;
    [SerializeField] private LayerMask capasPiso = ~0;

    private AK.Wwise.Switch ultimaSuperficie;

    // Llamado desde el Animation Event "Paso"
    public void Paso()
    {
        AK.Wwise.Switch superficie = DetectarSuperficie();
        if (superficie != null && superficie != ultimaSuperficie)
        {
            superficie.SetValue(gameObject);   // solo se envía si cambió
            ultimaSuperficie = superficie;
        }
        pasoEvento.Post(gameObject);
    }

    private AK.Wwise.Switch DetectarSuperficie()
    {
        Vector3 origen = transform.position + Vector3.up * 0.5f;
        if (Physics.Raycast(origen, Vector3.down, out RaycastHit hit, distanciaRayo, capasPiso,
                            QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.CompareTag("Wood"))  return switchWood;
            if (hit.collider.CompareTag("Metal")) return switchMetal;
            if (hit.collider.CompareTag("Grass")) return switchGrass;
        }
        return switchGrass; // superficie por defecto
    }
}
