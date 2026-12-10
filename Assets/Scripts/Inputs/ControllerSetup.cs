using UnityEngine;

[RequireComponent (typeof(ControllerSettings))]
public class ControllerSetup : MonoBehaviour
{
    private ControllerSettings _settings;
    [SerializeField] private GameObject _touchOnly;
    [SerializeField] private GameObject _joystickAndButton;
    [SerializeField] private GameObject _joystickShooter;
    [SerializeField] private GameObject _joystickShooterDynamic;
    [SerializeField] private GameObject _joystickShooterRelative;

    private void Awake()
    {
        _settings = GetComponent<ControllerSettings>(); 
        ApplyControlerMode(_settings.ControllerMode);
    }

    public void OverrideControlerMode(ControllerMode mode)
    {
        //_settings._controllerMode = mode; im lazy its playtest use
        ApplyControlerMode(mode);
    }

    private void ApplyControlerMode(ControllerMode mode)
    {
        
        _touchOnly.SetActive(false);
        _joystickAndButton.SetActive(false);
        _joystickShooter.SetActive(false);
        _joystickShooterDynamic.SetActive(false);
        _joystickShooterRelative.SetActive(false);

        switch (mode)
        {
            case ControllerMode.TouchOnly: _touchOnly.SetActive(true); break;
            case ControllerMode.JoystickAndButton: _joystickAndButton.SetActive(true); break;
            case ControllerMode.JoystickShooter: _joystickShooter.SetActive(true); break;
            case ControllerMode.JoystickShooterDynamic: _joystickShooterDynamic.SetActive(true); break;
            case ControllerMode.JoystickShooterRelative: _joystickShooterRelative.SetActive(true); break;
        }
    }
}

