using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla el shader "UI/Glitch" en un Image / RawImage.
/// Pensado para sistemas de diálogo: interferencia leve constante,
/// picos aleatorios y picos manuales (ej. al cambiar de personaje).
/// Usa tiempo sin escalar, así que funciona aunque pauses el juego (timeScale = 0).
/// </summary>
[RequireComponent(typeof(Graphic))]
public class UIGlitchEffect : MonoBehaviour
{
    [Tooltip("Material creado con el shader UI/Glitch. Se usa una copia por instancia.")]
    [SerializeField] private Material glitchMaterial;

    [Header("Interferencia constante")]
    [Range(0f, 1f)] public float idleIntensity = 0.05f;

    [Header("Picos aleatorios")]
    public bool randomBursts = true;
    [Tooltip("Segundos entre picos (mín, máx)")]
    public Vector2 burstInterval = new Vector2(1.5f, 4f);
    [Tooltip("Duración de cada pico (mín, máx)")]
    public Vector2 burstDuration = new Vector2(0.05f, 0.25f);
    [Range(0f, 1f)] public float burstIntensity = 0.7f;

    private static readonly int IntensityID = Shader.PropertyToID("_Intensity");
    private static readonly int TimeID      = Shader.PropertyToID("_GlitchTime");

    private Graphic graphic;
    private Material instanceMat;
    private float randomBurstValue;
    private float manualBurstValue;
    private Coroutine randomRoutine;
    private Coroutine manualRoutine;

    private void Awake()
    {
        graphic = GetComponent<Graphic>();

        if (glitchMaterial == null)
        {
            Debug.LogError($"[UIGlitchEffect] Falta asignar el material en {name}", this);
            enabled = false;
            return;
        }

        // Copia para no modificar el asset ni afectar a otras imágenes
        instanceMat = new Material(glitchMaterial);
        graphic.material = instanceMat;
    }

    private void OnEnable()
    {
        if (randomBursts) randomRoutine = StartCoroutine(RandomBurstLoop());
    }

    private void OnDisable()
    {
        if (randomRoutine != null) StopCoroutine(randomRoutine);
        if (manualRoutine != null) StopCoroutine(manualRoutine);
        randomBurstValue = manualBurstValue = 0f;
    }

    private void OnDestroy()
    {
        if (instanceMat != null) Destroy(instanceMat);
    }

    private void Update()
    {
        if (instanceMat == null) return;

        float intensity = Mathf.Max(idleIntensity, randomBurstValue, manualBurstValue);
        instanceMat.SetFloat(IntensityID, intensity);
        instanceMat.SetFloat(TimeID, Time.unscaledTime);
    }

    // ---------- API pública para el sistema de diálogo ----------

    /// <summary>Dispara un pico de interferencia que se desvanece.</summary>
    public void Glitch(float duration = 0.3f, float intensity = 1f)
    {
        if (!isActiveAndEnabled) return;
        if (manualRoutine != null) StopCoroutine(manualRoutine);
        manualRoutine = StartCoroutine(BurstRoutine(duration, intensity, v => manualBurstValue = v));
    }

    /// <summary>Cambia la interferencia constante (ej. señal mala = 0.3).</summary>
    public void SetIdleIntensity(float value) => idleIntensity = Mathf.Clamp01(value);

    // ---------- Internos ----------

    private IEnumerator RandomBurstLoop()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(Random.Range(burstInterval.x, burstInterval.y));
            float d = Random.Range(burstDuration.x, burstDuration.y);
            yield return BurstRoutine(d, burstIntensity, v => randomBurstValue = v);
        }
    }

    private IEnumerator BurstRoutine(float duration, float intensity, System.Action<float> setter)
    {
        float t = 0f;
        while (t < duration)
        {
            // Empieza fuerte y se apaga hacia el final
            setter(intensity * (1f - t / duration));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        setter(0f);
    }
}
