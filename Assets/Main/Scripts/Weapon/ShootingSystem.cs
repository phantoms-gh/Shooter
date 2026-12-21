using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ShootingSystem : MonoBehaviour
{
    [System.Serializable]
    public class WeaponSettings
    {
        public float damage = 20f;
        public float fireRate = 0.2f;
        public int maxAmmo = 12;
        public int pellets = 1;
        public float spread = 0f;
        public float reloadTime = 1.5f;
        public float recoilKick = 3f;
        public float recoilRecover = 8f;
        public float shakeIntensity = 0.05f;
        public float shakeDuration = 0.08f;
        public AudioClip shootSound;
        public AudioClip reloadSound;
        public AudioClip emptySound;
    }

    public WeaponSettings pistol;
    public WeaponSettings shotgun;
    public GameObject bulletPrefab;
    public Transform cameraTransform;
    public Transform muzzlePoint;
    public TMP_Text ammoText;
    public TMP_Text reloadText;
    public AudioSource audioSource;
    public Animator weaponAnimator;

    private WeaponSettings current;
    private int pistolAmmo;
    private int shotgunAmmo;
    private bool isPistol = false;
    private float fireTimer;
    public bool isReloading;
    private float reloadTimer;
    private float currentRecoil;
    private float recoilVelocity;
    private float baseX;

    private float shakeTimer;
    private float shakeIntensity;
    private Vector3 cameraBaseLocalPos;

    private float shootAnimTimer = 0f;
    private bool waitingIdleAfterShoot = false;
    private float equipTimer = 0f;

    private string statePrefix = "Shotgun";

    void Start()
    {
        isPistol = false;
        statePrefix = "Shotgun";
        pistolAmmo = pistol.maxAmmo;
        shotgunAmmo = shotgun.maxAmmo;
        current = shotgun;
        if (cameraTransform != null)
        {
            baseX = cameraTransform.localEulerAngles.x;
            cameraBaseLocalPos = cameraTransform.localPosition;
        }
        UpdateUI();
    }

    public void SetMuzzle(Transform newMuzzle)
    {
        muzzlePoint = newMuzzle;
    }

    public void SetWeapon(bool selectPistol)
    {
        if (isReloading) return;
        isPistol = selectPistol;
        statePrefix = isPistol ? "Pistol" : "Shotgun";
        current = isPistol ? pistol : shotgun;
        UpdateUI();
    }

    public void PlayWeaponState(string shortState)
    {
        if (weaponAnimator == null) return;
        if (!weaponAnimator.isActiveAndEnabled) return;
        if (weaponAnimator.runtimeAnimatorController == null) return;

        string fullState;
        if (shortState == "Idle")
            fullState = statePrefix + "_Idle";
        else
            fullState = statePrefix + shortState;

        if (weaponAnimator.HasState(0, Animator.StringToHash(fullState)))
            weaponAnimator.CrossFadeInFixedTime(fullState, 0.05f);
    }

    public void PlayEquip()
    {
        waitingIdleAfterShoot = false;
        isReloading = false;
        equipTimer = 0.35f;
        PlayWeaponState("Equip");
    }

    void Update()
    {
        if (Mouse.current == null) return;
        if (PlayersDeath.Instance != null && PlayersDeath.Instance.IsGameOver) return;
        if (Time.timeScale == 0f) return;

        if (equipTimer > 0f)
            equipTimer -= Time.deltaTime;

        if (Keyboard.current.rKey.wasPressedThisFrame && !isReloading && GetCurrentAmmo() < current.maxAmmo)
            StartReload();

        if (isReloading)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0f)
            {
                isReloading = false;
                SetCurrentAmmo(current.maxAmmo);
                waitingIdleAfterShoot = false;
                PlayWeaponState("Idle");
                UpdateUI();
            }
        }
        else if (equipTimer <= 0f)
        {
            fireTimer -= Time.deltaTime;

            if (Mouse.current.leftButton.isPressed && fireTimer <= 0f)
            {
                if (GetCurrentAmmo() > 0)
                {
                    Shoot();
                    SetCurrentAmmo(GetCurrentAmmo() - 1);
                    fireTimer = current.fireRate;
                    UpdateUI();
                }
                else
                {
                    if (current.emptySound != null && audioSource != null)
                        audioSource.PlayOneShot(current.emptySound);
                    fireTimer = current.fireRate;
                }
            }
        }

        if (waitingIdleAfterShoot)
        {
            shootAnimTimer -= Time.deltaTime;
            if (shootAnimTimer <= 0f)
            {
                waitingIdleAfterShoot = false;
                if (!isReloading && equipTimer <= 0f)
                    PlayWeaponState("Idle");
            }
        }

        ApplyRecoil();
        ApplyShake();
    }

    int GetCurrentAmmo()
    {
        return isPistol ? pistolAmmo : shotgunAmmo;
    }

    void SetCurrentAmmo(int value)
    {
        if (isPistol) pistolAmmo = value;
        else shotgunAmmo = value;
    }

    void Shoot()
    {
        if (audioSource != null && current.shootSound != null)
            audioSource.PlayOneShot(current.shootSound);

        recoilVelocity += current.recoilKick;
        shakeTimer = current.shakeDuration;
        shakeIntensity = current.shakeIntensity;

        PlayWeaponState("Shoot");
        waitingIdleAfterShoot = true;
        shootAnimTimer = Mathf.Max(current.fireRate, 0.12f);

        SpawnMuzzleFlash();

        for (int i = 0; i < current.pellets; i++)
        {
            Vector3 dir = cameraTransform.forward;
            if (current.spread > 0f)
            {
                dir += cameraTransform.right * Random.Range(-current.spread, current.spread) * 0.01f;
                dir += cameraTransform.up * Random.Range(-current.spread, current.spread) * 0.01f;
                dir.Normalize();
            }

            Ray ray = new Ray(cameraTransform.position, dir);
            Vector3 endPoint = ray.origin + ray.direction * 50f;

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                if (hit.collider.CompareTag("Player"))
                    continue;

                endPoint = hit.point;
                EnemyMovement enemy = hit.collider.GetComponent<EnemyMovement>();
                if (enemy != null)
                    enemy.TakeDamage(current.damage);
            }

            SpawnBulletTrail(ray.origin, endPoint);
        }
    }

    void SpawnBulletTrail(Vector3 start, Vector3 end)
    {
        if (bulletPrefab == null) return;

        Vector3 spawnPos = muzzlePoint != null ? muzzlePoint.position : start;
        Vector3 dir = (end - spawnPos).normalized;

        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.LookRotation(dir));

        TrailRenderer trail = bullet.GetComponent<TrailRenderer>();
        if (trail == null)
        {
            trail = bullet.AddComponent<TrailRenderer>();
            trail.time = 0.08f;
            trail.startWidth = 0.05f;
            trail.endWidth = 0f;
            trail.alignment = LineAlignment.View;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.startColor = Color.yellow;
            trail.endColor = new Color(1f, 0.8f, 0f, 0f);
        }

        BulletMove mover = bullet.AddComponent<BulletMove>();
        mover.target = end;
        mover.speed = 60f;
    }

    void SpawnMuzzleFlash()
    {
        Vector3 pos = muzzlePoint != null
            ? muzzlePoint.position
            : cameraTransform.position + cameraTransform.forward * 0.8f;
        Quaternion rot = muzzlePoint != null ? muzzlePoint.rotation : cameraTransform.rotation;

        GameObject flash = new GameObject("MuzzleFlash");
        flash.transform.position = pos;
        flash.transform.rotation = rot;

        ParticleSystem ps = flash.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.startColor = new Color(1f, 0.85f, 0.3f, 1f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.04f, 0.08f);
        main.maxParticles = 10;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.enabled = true;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 6) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 25f;
        shape.radius = 0.05f;

        var renderer = flash.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = new Material(Shader.Find("Sprites/Default"));
        }

        ps.Play();
        Destroy(flash, 0.15f);
    }

    void StartReload()
    {
        isReloading = true;
        waitingIdleAfterShoot = false;
        reloadTimer = current.reloadTime;
        if (audioSource != null && current.reloadSound != null)
            audioSource.PlayOneShot(current.reloadSound);
        PlayWeaponState("Reload");
        UpdateUI();
    }

    void ApplyRecoil()
    {
        if (cameraTransform == null) return;

        recoilVelocity = Mathf.Lerp(recoilVelocity, 0f, Time.deltaTime * current.recoilRecover);
        currentRecoil += recoilVelocity * Time.deltaTime;
        currentRecoil = Mathf.Lerp(currentRecoil, 0f, Time.deltaTime * current.recoilRecover);

        float angle = cameraTransform.localEulerAngles.x;
        float targetX = baseX - currentRecoil;
        float smoothedX = Mathf.LerpAngle(angle, targetX, Time.deltaTime * 20f);
        cameraTransform.localRotation = Quaternion.Euler(smoothedX, 0f, 0f);
    }

    void ApplyShake()
    {
        if (cameraTransform == null) return;

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            Vector3 offset = Random.insideUnitSphere * shakeIntensity;
            cameraTransform.localPosition = cameraBaseLocalPos + offset;
        }
        else
        {
            cameraTransform.localPosition = Vector3.Lerp(
                cameraTransform.localPosition,
                cameraBaseLocalPos,
                Time.deltaTime * 20f
            );
        }
    }

    void UpdateUI()
    {
        if (ammoText != null)
        {
            string name = isPistol ? "Pistol" : "Shotgun";
            ammoText.text = name + ": " + GetCurrentAmmo() + " / " + current.maxAmmo;
        }

        if (reloadText != null)
            reloadText.text = isReloading ? "Reloading..." : "";
    }
}