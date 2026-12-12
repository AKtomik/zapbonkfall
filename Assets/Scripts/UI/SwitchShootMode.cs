using System;
using TMPro;
using UnityEngine;

public class SwitchShootMode : MonoBehaviour
{
    public ShootingController shootingScript;
    public TextMeshProUGUI textMeshButton;
    private ShooterMode mode;

    void Start()
    {
        mode = shootingScript.gameObject.GetComponent<ControllerSettings>().ShooterMode;
        textMeshButton.text = mode.ToString();
    }
    
    public void Click()
    {
        mode = (ShooterMode)(((int)mode + 1) % Enum.GetValues(typeof(ShooterMode)).Length);
        textMeshButton.text = mode.ToString();
        Debug.Log("switch shoot mode! " + mode);
        shootingScript.OverrideShootingMode(mode);
    }
}
