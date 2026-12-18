using UnityEngine;

public class TouchOnlyController : MonoBehaviour
{
    [SerializeField] private ShootingController _shooter;
    [SerializeField] private bool _oppose = false;
    private Camera _camera;

    private void Awake() => _camera = Camera.main;

    private void Update()
    {
        Touch[] taps = InputManager.GetClickTaps();
        if (taps.Length > 0)
        {
            AimAt(taps[0].position);
            _shooter.ClickHandler(ClickType.Tap);
            return;
        }

        Touch[] holds = InputManager.GetClickHolds();
        if (holds.Length > 0)
        {
            AimAt(holds[0].position);
            _shooter.ClickHandler(ClickType.Hold);
            return;
        }


        // --- Handle mouse --- //
        if (InputManager.GetClickLifts().Length > 0)
            _shooter.ClickHandler(ClickType.Lift);

        if (Input.GetMouseButtonDown(0))
        {
            AimAt(Input.mousePosition);
            _shooter.ClickHandler(ClickType.Tap);
        }
        else if (Input.GetMouseButton(0))
        {
            AimAt(Input.mousePosition);
            _shooter.ClickHandler(ClickType.Hold);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            _shooter.ClickHandler(ClickType.Lift);
        }
    }

    private void AimAt(Vector2 screenPos)
    {
        Vector2 direction = (_camera.ScreenToWorldPoint(screenPos) - _shooter.transform.position) * (_oppose ? -1 : 1);
        _shooter.SetDirection(direction);
    }
}

