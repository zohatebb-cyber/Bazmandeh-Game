
using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    [Header("Weapon Settings")]
    public string weaponName = "Assault Rifle";
    public float damage = 25f;
    public float fireRate = 10f;
    public float range = 150f;

    [Header("Ammo")]
    public int magazineSize = 30;
    public int currentAmmo = 30;
    public int reserveAmmo = 120;

    [Header("Effects")]
    public Camera playerCamera;
    public ParticleSystem muzzleFlash;

    private float nextFireTime;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetButton("Fire1"))
            Shoot();
    }

    public void Shoot()
    {
        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
            return;

        nextFireTime = Time.time + 1f / fireRate;
        currentAmmo--;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            EnemyAI enemy = hit.collider.GetComponentInParent<EnemyAI>();

            if (enemy != null)
                enemy.TakeDamage(damage);
        }
    }

    public void Reload()
    {
        int needed = magazineSize - currentAmmo;
        int amount = Mathf.Min(needed, reserveAmmo);

        currentAmmo += amount;
        reserveAmmo -= amount;
    }
}
