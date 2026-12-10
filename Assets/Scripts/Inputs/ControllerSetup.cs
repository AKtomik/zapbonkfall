using System.Collections.Generic;
using UnityEngine;

[RequireComponent (typeof(ControllerSettings))]
public class ControllerSetup : MonoBehaviour
{
    private ControllerSettings _settings;
    [SerializeField] private Dictionary<ControllerMode, GameObject> _controlersCanvas;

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
        foreach (GameObject gameObject in _controlersCanvas.Values)
        {
            gameObject.SetActive(false);
        }
        _controlersCanvas[mode].SetActive(true);
    }
}

