using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    private bool pause = false;
    [Header("[Références]")]
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private GameObject gyroCalibrationCanvas;
    [SerializeField] private TankController playerTankController; //TEMP? PLAYER WHO PAUSED
    [SerializeField] Slider sensiSlider;

    //public float gyroSensivity = 1f;
    public Vector2 gyroOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sensiSlider.onValueChanged.AddListener(ChangeGyroSensivity);
        ChangeGyroSensivity(sensiSlider.value);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TogglePause()
    {
        pause = !pause;
        Time.timeScale = pause?0 : 1;
        pauseCanvas.SetActive(pause);
    }

    public void GyroCalibration()
    {
        InputManager.CalibrateGyro();
    }

    public void ChangeGyroSensivity(float gyroSensivity)
    {
        InputManager.SetGyroSensitivity(gyroSensivity);
    }
}
