using System;
using TMPro;
using UnityEngine;

public class SwitchControlerMode : MonoBehaviour
{
    public ControllerSetup controlScript;
    public TextMeshProUGUI textMeshButton;
    private ControllerMode mode; 

    void Start()
    {
        mode = controlScript.gameObject.GetComponent<ControllerSettings>().ControllerMode;
        textMeshButton.text = mode.ToString();
    }
    
    public void Click()
    {
        mode = (ControllerMode)(((int)mode + 1) % Enum.GetValues(typeof(ControllerMode)).Length);
        textMeshButton.text = mode.ToString();
        Debug.Log("switch mode! " + mode);
        controlScript.OverrideControlerMode(mode);
    }
}
