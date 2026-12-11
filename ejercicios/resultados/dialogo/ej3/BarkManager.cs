using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Ejercicio 3 (Diálogo): sistema de barks con prioridad, cooldown y subtítulos.
public enum CategoriaVoz { Historia, Alerta, Busqueda, Combate }

[System.Serializable]
public class LineaVoz
{
    public string id;            // VO_GUARD_ALERT_01
    public string personaje;     // Guardia
    [TextArea] public string texto;
    public AudioClip clip;
}

[System.Serializable]
public class GrupoBarks
{
    public CategoriaVoz categoria;
    public float cooldown = 4f;
    public LineaVoz[] lineas;
    [System.NonSerialized] public int ultima = -1;
    [System.NonSerialized] public float ultimoUso = -999f;
}

public class BarkManager : MonoBehaviour
{
    [SerializeField] private AudioSource fuente;           // ruteada al grupo Dialogue del mixer
    [SerializeField] private TextMeshProUGUI subtitulo;
    [SerializeField] private GrupoBarks[] grupos;

    private readonly Dictionary<CategoriaVoz, GrupoBarks> porCategoria = new();
    private CategoriaVoz? sonando;

    void Awake()
    {
        foreach (var g in grupos) porCategoria[g.categoria] = g;
        subtitulo.text = "";
    }

    /// Pide un bark. Devuelve true si sonó.
    public bool PedirBark(CategoriaVoz categoria)
    {
        if (!porCategoria.TryGetValue(categoria, out var grupo) || grupo.lineas.Length == 0)
            return false;

        // Cooldown por categoría
        if (Time.time - grupo.ultimoUso < grupo.cooldown) return false;

        // Prioridad: un bark nunca interrumpe una línea de historia
        if (fuente.isPlaying && sonando == CategoriaVoz.Historia) return false;

        int i;
        do { i = Random.Range(0, grupo.lineas.Length); }
        while (grupo.lineas.Length > 1 && i == grupo.ultima);

        grupo.ultima = i;
        grupo.ultimoUso = Time.time;
        Reproducir(grupo.lineas[i], categoria);
        return true;
    }

    /// Las líneas de historia siempre suenan e interrumpen barks.
    public void ReproducirHistoria(LineaVoz linea) => Reproducir(linea, CategoriaVoz.Historia);

    private void Reproducir(LineaVoz linea, CategoriaVoz categoria)
    {
        fuente.Stop();
        fuente.clip = linea.clip;
        fuente.Play();
        sonando = categoria;
        subtitulo.text = $"<b>{linea.personaje}:</b> {linea.texto}";
    }

    void Update()
    {
        if (sonando != null && !fuente.isPlaying)
        {
            sonando = null;
            subtitulo.text = "";
        }
    }
}
