using UnityEngine;
public enum ControllerMode
{
    TouchOnly, /* Finger touch = Tank rotation + Shoot */
    TouchOppose, /* Finger touch = Tank rotation + Shoot | oppose*/
    JoystickAndButton, /* Fixed joystick = Tank rotation | Button = Shoot */
    JoystickShooter, /* Special fixed joystick = Tank rotation + Shoot */
    JoystickShooterDynamic, /* Special dynamic joystick  = Tank rotation + Shoot 
                            Instantiated dynamically on finger position */
    JoystickShooterRelative, /* Special dynamic joystick with relative  = Tank rotation + Shoot 
                            Instantiated relatively on finger position 
                            will first shoot to the direction where pressed */
    JoystickShooterOppose, /* Special dynamic joystick with relative touch reversed  = Tank rotation + Shoot 
                            Instantiated relatively on finger position
                            will first shoot in the oppose direction where pressed */
}

public enum ShooterMode { SubMachineGun, ChargeGun, None }

public class ControllerSettings : MonoBehaviour
{
    [Header("[CONTROLLER SETTINGS]")]
    [Tooltip("Choisir Touch Only pour jouer à la souris")]
    [SerializeField] private ControllerMode _controllerMode;

    [Header("[SHOOTER SETTINGS]")]
    [SerializeField] ShooterMode _shooterMode = ShooterMode.SubMachineGun;

    public ControllerMode ControllerMode => _controllerMode;
    public ShooterMode ShooterMode => _shooterMode;
}
