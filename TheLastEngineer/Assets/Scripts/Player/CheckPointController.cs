using System.Collections;
using UnityEngine;

public class CheckPointController : MonoBehaviour
{
    [SerializeField] private Renderer _vfxRenderer;
    [SerializeField] private float _transitionDuration = 0.5f;
    
    [SerializeField] private Color _enabledMainColor;
    [SerializeField] private Color _enabledSecColor;
    [ColorUsageAttribute(true, true)]
    [SerializeField] private Color _enabledFresnelColor;

    [SerializeField] private GameObject _objectToActivate;

    [Header("Room camera")]
    [Tooltip("Optional. Camera of the room this checkpoint is in; it becomes the live camera when the player respawns here.")]
    [SerializeField] private Unity.Cinemachine.CinemachineCamera _roomCamera;
    [SerializeField, Min(RoomCameraSwitcher.InactivePriority)] private int _roomCameraPriority = RoomCameraSwitcher.DefaultActivePriority;

    private SkinnedMeshRenderer _renderer = default;
    private Light _light = default;
    private AudioSource _source = default;
    private bool _enabled = true;

    private void Awake()
    {
        _renderer = GetComponentInChildren<SkinnedMeshRenderer>();
        _light = GetComponentInChildren<Light>();
        _source = GetComponent<AudioSource>();
    }


    private IEnumerator SetMaterialsCoroutine()
    {
        _enabled = false;
        _source.Play();

        float elapsed = 0f;

        Color vfxColor = _vfxRenderer.material.GetColor("_Color");

        Color[] startMain = new Color[_renderer.materials.Length];
        Color[] startSec = new Color[_renderer.materials.Length];
        Color[] startFresnel = new Color[_renderer.materials.Length];

        for (int i = 0; i < _renderer.materials.Length; i++)
        {
            startMain[i] = _renderer.materials[i].GetColor("_Color");
            startSec[i] = _renderer.materials[i].GetColor("_SecColor");
            startFresnel[i] = _renderer.materials[i].GetColor("_FresnelColor");
        }

        while (elapsed < _transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _transitionDuration;

            Color vfxNewColor = Color.Lerp(vfxColor, _enabledFresnelColor, t);
            Color newLightColor = Color.Lerp(_light.color, _enabledMainColor, t);

            _vfxRenderer.material.SetColor("_Color", vfxNewColor);
            _light.color = newLightColor;

            foreach (var material in _renderer.materials)
            {
                int idx = System.Array.IndexOf(_renderer.materials, material);

                Color newMainColor = Color.Lerp(startMain[idx], _enabledMainColor, t);
                Color newSecColor = Color.Lerp(startSec[idx], _enabledSecColor, t);
                Color newFresnelColor = Color.Lerp(startFresnel[idx], _enabledFresnelColor, t);

                material.SetColor("_Color", newMainColor);
                material.SetColor("_SecColor", newSecColor);
                material.SetColor("_FresnelColor", newFresnelColor);
            }

            yield return null;
        }

        foreach (var material in _renderer.materials)
        {
            material.SetColor("_Color", _enabledMainColor);
            material.SetColor("_SecColor", _enabledSecColor);
            material.SetColor("_FresnelColor", _enabledFresnelColor);
        }
    }

    private void OnTriggerEnter(Collider coll)
    {
        if (coll.TryGetComponent(out PlayerController player) && _enabled)
        {
            GetComponentInChildren<ParticleSystem>().Play();
            // The camera looks along this checkpoint's forward (root transform) on respawn.
            player.SetCheckPoint(_renderer.transform.position, _roomCamera, _roomCameraPriority, transform.forward);
            StartCoroutine(SetMaterialsCoroutine());

            if (_objectToActivate != null)
                _objectToActivate.SetActive(true);
        }
    }
}
