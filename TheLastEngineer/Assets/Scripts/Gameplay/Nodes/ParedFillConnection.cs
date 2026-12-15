using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class ParedFillConnection : MonoBehaviour
{
    private const float FillTarget = 1f;
    private const float EmptyTarget = -0.1f;

    private static readonly int SliderFillId = Shader.PropertyToID("_SliderFill");
    private static readonly int ColorDefaultId = Shader.PropertyToID("_ColorDefault");
    private static readonly int ColorAltId = Shader.PropertyToID("_ColorAlt");

    [SerializeField] private Connection _connection;

    [Tooltip("Reloj compartido del titileo por nodo incorrecto. Por defecto, el del objeto de la Connection.")]
    [SerializeField] private ConnectionErrorBlink _errorBlink;
    [SerializeField] private float duration = 1.2f;

    [Tooltip("Multiplicador de emision HDR que se aplica a _ColorAlt.")]
    [SerializeField] private float _altEmissionIntensity = 3f;

    [Tooltip("Color de la pared mientras hay un nodo de otro nivel conectado. _ColorAlt lo multiplica por la intensidad de arriba.")]
    [ColorUsage(true, true)]
    [SerializeField] private Color _errorColor = Color.red;

    private CancellationTokenSource _cancelSource = default;
    private Renderer _renderer = default;
    private Material _material = default;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();

        if (_connection == null || _renderer == null)
        {
            Debug.LogError($"[ParedFillConnection] '{name}' is missing its Connection or Renderer reference; disabling.", this);
            enabled = false;
            return;
        }

        _material = _renderer.material;
        ApplyPaletteColors();

        _connection.OnNodeConnected += CheckConnectedNode;

        if (_errorBlink == null) _errorBlink = _connection.GetComponent<ConnectionErrorBlink>();

        if (_errorBlink != null)
        {
            _errorBlink.OnBlinkingChanged += OnErrorBlinkingChanged;
            _errorBlink.OnLevelChanged += ApplyErrorBrightness;
        }
        else
        {
            Debug.LogWarning($"[ParedFillConnection] '{name}' found no ConnectionErrorBlink; a wrong node will not blink.", this);
        }
    }

    private void OnDestroy()
    {
        if (_connection != null) _connection.OnNodeConnected -= CheckConnectedNode;

        if (_errorBlink != null)
        {
            _errorBlink.OnBlinkingChanged -= OnErrorBlinkingChanged;
            _errorBlink.OnLevelChanged -= ApplyErrorBrightness;
        }

        _cancelSource?.Cancel();
        _cancelSource?.Dispose();
        _cancelSource = null;
    }

    private void ApplyPaletteColors()
    {
        Color baseColor = GlitchPalette.Default.ColorFor(_connection.RequiredLevel);
        Color altColor = baseColor * _altEmissionIntensity;
        altColor.a = 1f;

        _material.SetColor(ColorDefaultId, baseColor);
        _material.SetColor(ColorAltId, altColor);
    }

    private void CheckConnectedNode(GlitchState nodeType, bool isConnected)
    {
        if (isConnected) Fill();
        else Empty();
    }

    // Nodo incorrecto: la pared se llena igual y titila en rojo al ritmo del reloj compartido.
    private void OnErrorBlinkingChanged(bool blinking)
    {
        if (blinking)
        {
            Fill();
        }
        else
        {
            ApplyPaletteColors();
            Empty();
        }
    }

    // brightness: 0 = apagado (negro), 1 = rojo; lo publica ConnectionErrorBlink.
    private void ApplyErrorBrightness(float brightness)
    {
        if (_material == null) return;

        Color baseColor = Color.Lerp(Color.black, _errorColor, brightness);
        Color altColor = baseColor * _altEmissionIntensity;
        baseColor.a = 1f;
        altColor.a = 1f;

        _material.SetColor(ColorDefaultId, baseColor);
        _material.SetColor(ColorAltId, altColor);
    }

    public void Fill()
    {
        StartFill(FillTarget);
    }

    public void Empty()
    {
        StartFill(EmptyTarget);
    }

    private void StartFill(float target)
    {
        if (_material == null) return;

        _cancelSource?.Cancel();
        _cancelSource?.Dispose();
        _cancelSource = new CancellationTokenSource();

        _ = AnimateFill(target, _cancelSource.Token);
    }

    private async Task AnimateFill(float target, CancellationToken token)
    {
        float startValue = _material.GetFloat(SliderFillId);
        float time = 0f;

        while (time < duration)
        {
            // El material muere con el objeto: si se destruyo durante el fill, se corta aca.
            if (token.IsCancellationRequested || _material == null) return;

            time += Time.deltaTime;
            float t = time / duration;

            _material.SetFloat(SliderFillId, Mathf.Lerp(startValue, target, t));

            await Task.Yield();
        }

        if (token.IsCancellationRequested || _material == null) return;

        _material.SetFloat(SliderFillId, target);
    }
}
