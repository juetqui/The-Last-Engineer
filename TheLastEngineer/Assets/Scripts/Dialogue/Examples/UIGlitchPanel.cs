using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Glitch / estática / interferencia para el panel de fondo del diálogo.
/// Requiere que el Image tenga asignado un material con el shader "UI/GlitchPanel".
///
/// - Pasa al shader la posición de cada vértice dentro del panel (funciona con 9-slice).
/// - Controla la intensidad: interferencia constante + picos aleatorios + picos manuales.
/// - Opcional: hace temblar el texto durante los picos.
/// - Usa tiempo sin escalar (sigue funcionando con Time.timeScale = 0).
/// </summary>
[RequireComponent(typeof(Graphic))]
public class UIGlitchPanel : BaseMeshEffect
{
    private const string ShaderName = "UI/GlitchPanel";

    [Header("Interferencia constante")]
    [Range(0f, 1f)] public float idleIntensity = 0.15f;

    [Header("Picos aleatorios")]
    public bool randomBursts = true;
    [Tooltip("Segundos entre picos (mín, máx)")]
    public Vector2 burstInterval = new Vector2(2f, 5f);
    [Tooltip("Duración de cada pico (mín, máx)")]
    public Vector2 burstDuration = new Vector2(0.08f, 0.3f);
    [Range(0f, 1f)] public float burstIntensity = 0.8f;

    [Header("Temblor del texto durante los picos (opcional)")]
    [Tooltip("RectTransform del texto del diálogo. Dejar vacío para no usarlo.")]
    public RectTransform jitterTarget;
    public float jitterPixels = 4f;
    [Tooltip("Cambios de posición por segundo")]
    public float jitterRate = 20f;

    private static readonly int IntensityID = Shader.PropertyToID("_Intensity");
    private static readonly int TimeID      = Shader.PropertyToID("_GlitchTime");

    private Material instanceMat;
    // Material the Image shipped with, and the one currently in use; instanceMat is a copy of the latter.
    private Material defaultSource;
    private Material currentSource;
    private float randomBurstValue;
    private float manualBurstValue;
    private Coroutine randomRoutine;
    private Coroutine manualRoutine;

    private bool jittering;
    private Vector2 jitterOrigin;
    private float nextJitterTime;

    // ---------- Ciclo de vida ----------

    protected override void Awake()
    {
        base.Awake();
        if (!Application.isPlaying) return;

        Material source = graphic.material;
        defaultSource = currentSource = source;
        if (!UsesGlitchShader(source))
        {
            Debug.LogError($"[UIGlitchPanel] El Image de '{name}' necesita un material con el shader {ShaderName}.", this);
            enabled = false;
            return;
        }

        // Copia propia para no modificar el asset
        instanceMat = new Material(source);
        graphic.material = instanceMat;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        EnsureShaderChannel();
        if (Application.isPlaying && randomBursts)
            randomRoutine = StartCoroutine(RandomBurstLoop());
    }

    protected override void Start()
    {
        base.Start();
        EnsureShaderChannel(); // por si el Canvas no estaba disponible en OnEnable
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (randomRoutine != null) StopCoroutine(randomRoutine);
        if (manualRoutine != null) StopCoroutine(manualRoutine);
        randomBurstValue = manualBurstValue = 0f;
        StopJitter();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (instanceMat != null) Destroy(instanceMat);
    }

    private void Update()
    {
        if (instanceMat == null) return;

        float intensity = Mathf.Max(idleIntensity, randomBurstValue, manualBurstValue);
        instanceMat.SetFloat(IntensityID, intensity);
        instanceMat.SetFloat(TimeID, Time.unscaledTime);

        UpdateJitter();
    }

    // ---------- Datos de vértices para el shader ----------

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;

        Rect r = graphic.rectTransform.rect;
        if (r.width <= 0f || r.height <= 0f) return;

        UIVertex v = default;
        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref v, i);
            v.uv1 = new Vector4(
                (v.position.x - r.xMin) / r.width,
                (v.position.y - r.yMin) / r.height,
                r.width,
                r.height);
            vh.SetUIVertex(v, i);
        }
    }

    private void EnsureShaderChannel()
    {
        Canvas canvas = graphic != null ? graphic.canvas : null;
        if (canvas != null)
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
    }

    // ---------- API pública para el sistema de diálogo ----------

    /// <summary>Dispara un pico de glitch que se desvanece.</summary>
    public void Glitch(float duration = 0.35f, float intensity = 1f)
    {
        if (!isActiveAndEnabled) return;
        if (manualRoutine != null) StopCoroutine(manualRoutine);
        manualRoutine = StartCoroutine(BurstRoutine(duration, intensity, val => manualBurstValue = val));
    }

    /// <summary>Cambia la interferencia constante (ej. señal mala = 0.4).</summary>
    public void SetIdleIntensity(float value) => idleIntensity = Mathf.Clamp01(value);

    /// <summary>Material the Image had when the panel started; the dialogue goes back to it.</summary>
    public Material DefaultSourceMaterial => defaultSource;

    /// <summary>
    /// Swaps the panel's material. A UI/GlitchPanel material gets its own copy and keeps the glitch animated;
    /// any other shader is applied as-is and the glitch pauses until a glitch material comes back.
    /// </summary>
    public void SetSourceMaterial(Material source)
    {
        if (!Application.isPlaying || source == null || source == currentSource) return;

        currentSource = source;
        if (instanceMat != null)
        {
            Destroy(instanceMat);
            instanceMat = null;
        }

        if (UsesGlitchShader(source))
        {
            instanceMat = new Material(source);
            graphic.material = instanceMat;
        }
        else
        {
            graphic.material = source;
            StopJitter();
        }
    }

    private static bool UsesGlitchShader(Material material) =>
        material != null && material.shader != null && material.shader.name == ShaderName;

    // ---------- Internos ----------

    private IEnumerator RandomBurstLoop()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(Random.Range(burstInterval.x, burstInterval.y));
            float d = Random.Range(burstDuration.x, burstDuration.y);
            yield return BurstRoutine(d, burstIntensity, val => randomBurstValue = val);
        }
    }

    private IEnumerator BurstRoutine(float duration, float intensity, System.Action<float> setter)
    {
        float t = 0f;
        while (t < duration)
        {
            setter(intensity * (1f - t / duration));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        setter(0f);
    }

    private void UpdateJitter()
    {
        if (jitterTarget == null) return;

        float burst = Mathf.Max(randomBurstValue, manualBurstValue);
        if (burst > 0.01f)
        {
            if (!jittering)
            {
                jitterOrigin = jitterTarget.anchoredPosition;
                jittering = true;
            }
            if (Time.unscaledTime >= nextJitterTime)
            {
                // Más horizontal que vertical, para que se vea como señal cortada
                Vector2 offset = new Vector2(Random.Range(-1f, 1f), Random.Range(-0.3f, 0.3f));
                jitterTarget.anchoredPosition = jitterOrigin + offset * jitterPixels * burst;
                nextJitterTime = Time.unscaledTime + 1f / Mathf.Max(1f, jitterRate);
            }
        }
        else
        {
            StopJitter();
        }
    }

    private void StopJitter()
    {
        if (!jittering || jitterTarget == null) return;
        jitterTarget.anchoredPosition = jitterOrigin;
        jittering = false;
    }
}
