using UnityEngine;
using TMPro;
using System.Collections;

public class NPCShootingController : MonoBehaviour
{
    /// <summary>
    /// Allow the npc to shot at the player
    /// NON CLEANED UP SCRIPT -- LOTS OF USELESS PART IN IT
    /// </summary>

    [Header("[REFERENCES]")]
    [SerializeField] private ControllerSettings _settings;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private TMP_Text bulletText;

    [Header("[BULLETS TYPES]")]
    [SerializeField] private GameObject _simpleBullet;

    [Header("[TANK SETTINGS]")]
    [SerializeField] private float _rotationSpeed = 6f;
    [Tooltip("General fire rate for all tap touch")]
    [SerializeField] private float _tapFireRate = 0.3f;
    [SerializeField] private int _bulletTotal;
    [SerializeField] private int _bulletLeft;
    [SerializeField] private float reloadTimer = 0.7f;
    private float timer;

    [Header("-> SubMachine Gun")]
    [SerializeField] private float _subMachineGunfireRate = 0.2f;

    [Header("-> Charge Gun")]
    [SerializeField] private float _maxChargeDuration = 1f;

    private ShooterMode _shooterMode;
    private Bullet _currentBullet;
    private float _chargeDuration;
    private float _nextShotTimer;
    private Vector2 _targetDirection;

    [Header("[AJOUT NPC]")]
    private float shotProbability;
    [SerializeField] private Transform player;

    void Awake()
    {
        _shooterMode = _settings.ShooterMode;
        _targetDirection = transform.up; /* Initialize position */
        _bulletLeft = _bulletTotal;

        StartCoroutine(NPCShoot());
    }

    private void Update()
    {
        _targetDirection = player.position - transform.position;
        //Apply Rotation
        transform.up = Vector3.RotateTowards(transform.up, _targetDirection, _rotationSpeed * Time.deltaTime, 0f);

    }


    // --- General methods --- //

    private void Shoot(float fireRate) // Fire rate guard
    {
        if (Time.time < _nextShotTimer || _bulletLeft <= 0) return;

        SpawnBullet().Launch();
        _bulletLeft--;
        timer -= 0.1f;
        _nextShotTimer = Time.time + fireRate;
    }
    private Bullet SpawnBullet()
    {
        GameObject go = Instantiate(_simpleBullet, _firePoint.position, _firePoint.rotation);
        Physics2D.IgnoreCollision(go.GetComponent<Collider2D>(), gameObject.GetComponent<Collider2D>(), true);
        return go.GetComponent<Bullet>();
    }

    private IEnumerator NPCShoot()
    {
        var wait = new WaitForSeconds(_tapFireRate);
        while (true)
        {
            shotProbability = Roll(_bulletLeft);
            if(shotProbability == 10)
            {
                Shoot(_tapFireRate);
            }
            yield return wait;
        }
    }

    private int Roll(float y)
    {
        float t = Mathf.Clamp01(y / _bulletTotal);           // 0 → 1
        float chanceMax = Mathf.Lerp(0.2f, 1f, t);  // 20 % → 100 %

        if (Random.value < chanceMax)
            return 10;

        return Random.Range(0, 10);                 // 0 à 9 (10 exclu)
    }
}