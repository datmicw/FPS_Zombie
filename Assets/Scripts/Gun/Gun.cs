using System.Collections;
using UnityEngine;
using TMPro;

public class Gun : MonoBehaviour
{
    [Header("Gun Settings")]
    [SerializeField] private float _damage = 20f;
    [SerializeField] private float _range = 100f;
    [SerializeField] private float _fireRate = 10f;

    [Header("Ammo Settings")]
    [SerializeField] private int _maxAmmo = 30;
    [SerializeField] private float _reloadTime = 2f;
    private int _currentAmmo;
    private bool _isReloading = false;

    [Header("Raycast Settings")]
    [SerializeField] private LayerMask hitMask; // Layer "Enemy"

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI ammoText;

    private Camera _fpsCam;
    private float _nextTimeToFire = 0f;

    [Header("References")]
    [SerializeField] private GunADS gunADS;
    [SerializeField] private PlayerLook playerLook;

    [Header("Recoil Settings")]
    [SerializeField] private float cameraRecoilX = 2f;
    [SerializeField] private float cameraRecoilY = 1f;
    [SerializeField] private float gunKickback = 0.1f;

    void Start()
    {
        _currentAmmo = _maxAmmo;
        _fpsCam = Camera.main;
        UpdateAmmoUI();
    }

    void Update()
    {
        if (_isReloading) return;

        if (Input.GetMouseButton(0) && Time.time >= _nextTimeToFire && _currentAmmo > 0)
        {
            _nextTimeToFire = Time.time + 1f / _fireRate;
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R) && _currentAmmo < _maxAmmo)
        {
            StartCoroutine(ReloadCoroutine());
        }
    }

    void Shoot()
    {
        _currentAmmo--;
        UpdateAmmoUI();

        RaycastHit hit;
        if (Physics.Raycast(_fpsCam.transform.position, _fpsCam.transform.forward, out hit, _range, hitMask))
        {
            Debug.Log("🔫 Bắn trúng: " + hit.transform.name);

            // Gây sát thương cho Zombie
            ZombieAI zombie = hit.transform.GetComponent<ZombieAI>();
            if (zombie != null)
            {
                zombie.TakeDamage(_damage);
            }
        }

        // Recoil camera
        if (playerLook != null)
        {
            float recoilY = Random.Range(-cameraRecoilY, cameraRecoilY);
            playerLook.AddRecoil(cameraRecoilX, recoilY);
        }

        // Kickback súng
        if (gunADS != null)
        {
            gunADS.AddRecoilKickback(gunKickback);
        }
    }

    private IEnumerator ReloadCoroutine()
    {
        if (_isReloading || _currentAmmo == _maxAmmo)
            yield break;

        _isReloading = true;
        if (ammoText != null) ammoText.text = "Reloading...";
        Debug.Log("🔁 Reloading...");

        yield return new WaitForSeconds(_reloadTime);

        _currentAmmo = _maxAmmo;
        _isReloading = false;
        UpdateAmmoUI();

        if (gunADS != null)
            gunADS.ForceUpdateADS();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = _currentAmmo + " / " + _maxAmmo;
            ammoText.color = _currentAmmo <= 5 ? Color.red : Color.white;
        }
    }
}
