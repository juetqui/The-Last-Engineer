using System;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonsManager : MonoBehaviour
{
    public static UIButtonsManager Instance;
    
    [SerializeField] private AudioClip openMenuSound;
    [SerializeField] private AudioClip closeMenuSound;
    [SerializeField] private AudioClip buttonUpSound;
    [SerializeField] private AudioClip buttonDownSound;
    [SerializeField] private AudioClip clickSound;
    
    private AudioSource _audioSource;

    private enum ButtonType
    {
        ButtonUp,
        ButtonDown,
        ButtonClick,
        MenuBtn,
        MenuClose
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;

        _audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        var controls = GetComponentsInChildren<Selectable>(true);

        foreach (var control in controls)
        {
            if (control is not (Button or Slider)) continue;

            if (control.gameObject.GetComponent<DirectionalButtonListener>() == null)
                control.gameObject.AddComponent<DirectionalButtonListener>();
        }
    }

    private AudioClip TargetSound(ButtonType buttonType) => buttonType switch
    {
        ButtonType.MenuBtn => openMenuSound,
        ButtonType.MenuClose => closeMenuSound,
        ButtonType.ButtonUp => buttonUpSound,
        ButtonType.ButtonDown => buttonDownSound,
        ButtonType.ButtonClick => clickSound,
        _ => throw new ArgumentOutOfRangeException(nameof(buttonType), buttonType, null)
    };

    private void PlayTargetSound(ButtonType buttonType)
    {
        var targetSound = TargetSound(buttonType);
        var randPitch = UnityEngine.Random.Range(0.97f, 1.15f);
        
        _audioSource.clip = targetSound;
        _audioSource.pitch = randPitch;
        _audioSource.Play();
    }
    
    public void PlaySoundClick() 
    {
        PlayTargetSound(ButtonType.ButtonClick);
    }

    public void PlaySoundUp() 
    {
        PlayTargetSound(ButtonType.ButtonUp);
    }

    public void PlaySoundDown() 
    {
        PlayTargetSound(ButtonType.ButtonDown);
    }

    public void PlaySoundOpenMenu() 
    {
        PlayTargetSound(ButtonType.MenuBtn);
    }

    public void PlaySoundCloseMenu() 
    {
        PlayTargetSound(ButtonType.MenuClose);
    }
}
