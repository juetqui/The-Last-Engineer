using System;
using System.Collections.Generic;
using UnityEngine;

// ExecuteAlways: the sparks preview the color of the required level outside Play Mode too.
[ExecuteAlways]
public class ConnectionPositiveFeedback : MonoBehaviour
{
    private const string EmissionKeyword = "_EMISSION";
    private const int ParticleMaterialIndex = 0;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private Connection _connection;

    // El tono sale de GlitchPalette; solo la transparencia es propia de estas particulas.
    [Range(0f, 1f)]
    [SerializeField] private float _alpha = 0.64f;

    // NonSerialized: a script reload in the Editor skips Awake, so OnEnable must see these as null
    // and rebuild them.
    [NonSerialized] private List<ParticleSystem> _positivePS;
    [NonSerialized] private List<ParticleSystemRenderer> _emissiveRenderers;
    [NonSerialized] private MaterialPropertyBlock _propertyBlock;

    private void Awake()
    {
        if (_connection == null) _connection = GetComponentInParent<Connection>();

        if (_connection == null)
        {
            Debug.LogError($"[ConnectionPositiveFeedback] '{name}' is missing its Connection reference.", this);
            return;
        }

        _connection.OnNodeConnected += playPS;
        CacheParticles();
    }

    private void OnEnable()
    {
        if (_connection == null) return;
        if (_positivePS == null) CacheParticles();

        _connection.OnRequiredLevelChanged += OnRequiredLevelChanged;
        ApplyEmission();
    }

    private void OnDisable()
    {
        if (_connection != null)
            _connection.OnRequiredLevelChanged -= OnRequiredLevelChanged;
    }

    private void OnDestroy()
    {
        if (_connection != null)
            _connection.OnNodeConnected -= playPS;
    }

    private void CacheParticles()
    {
        _positivePS = new List<ParticleSystem>(GetComponentsInChildren<ParticleSystem>());
        _emissiveRenderers = new List<ParticleSystemRenderer>();
        _propertyBlock = new MaterialPropertyBlock();

        foreach (var ps in _positivePS)
        {
            var psRenderer = ps.GetComponent<ParticleSystemRenderer>();
            Material material = psRenderer.sharedMaterial;

            if (material != null && material.IsKeywordEnabled(EmissionKeyword))
                _emissiveRenderers.Add(psRenderer);
        }
    }

    private void OnRequiredLevelChanged()
    {
        ApplyEmission();

        // startColor is serialized: writing it outside Play Mode would dirty the scene or prefab.
        if (Application.isPlaying) ApplyStartColor();
    }

    // The particle shader adds _EmissionColor on top of the particle color, so startColor alone can't
    // change the hue. A property block overrides it per renderer without touching the shared material.
    private void ApplyEmission()
    {
        if (_emissiveRenderers.Count == 0) return;

        Color emission = GlitchPalette.Default.EmissionFor(_connection.RequiredLevel);

        foreach (var psRenderer in _emissiveRenderers)
        {
            psRenderer.GetPropertyBlock(_propertyBlock, ParticleMaterialIndex);
            _propertyBlock.SetColor(EmissionColorId, emission);
            psRenderer.SetPropertyBlock(_propertyBlock, ParticleMaterialIndex);
        }
    }

    private void ApplyStartColor()
    {
        Color color = GlitchPalette.Default.ColorFor(_connection.RequiredLevel);
        color.a = _alpha;

        foreach (var ps in _positivePS)
        {
            ParticleSystem.MainModule module = ps.main;
            module.startColor = color;
        }
    }

    void playPS(GlitchState nodeType, bool connected)
    {
        if (connected && nodeType == _connection.RequiredLevel)
        {
            ApplyStartColor();

            foreach (var ps in _positivePS)
            {
                ps.Play();
            }
        }
        else
        {
            foreach (var ps in _positivePS)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }
}
