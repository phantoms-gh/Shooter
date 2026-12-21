using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwap : MonoBehaviour
{
    public GameObject pistolObject;
    public GameObject shotgunObject;
    public Transform pistolMuzzle;
    public Transform shotgunMuzzle;
    public Animator pistolAnimator;
    public Animator shotgunAnimator;
    public ShootingSystem shooting;

    private bool isPistol = false;

    void Start()
    {
        if (shooting == null) shooting = GetComponent<ShootingSystem>();

        isPistol = false;
        if (pistolObject != null) pistolObject.SetActive(false);
        if (shotgunObject != null) shotgunObject.SetActive(true);
        if (shooting != null)
        {
            shooting.weaponAnimator = shotgunAnimator;
            shooting.SetWeapon(false);
            shooting.SetMuzzle(shotgunMuzzle);
            if (shotgunAnimator != null && shotgunAnimator.runtimeAnimatorController != null)
                shotgunAnimator.CrossFadeInFixedTime("Shotgun_Idle", 0.05f);
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (shooting != null && shooting.isReloading) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SelectShotgun();

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SelectPistol();

        if (Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (scroll > 0.1f || scroll < -0.1f)
            {
                if (isPistol) SelectShotgun();
                else SelectPistol();
            }
        }
    }

    void SelectPistol()
    {
        isPistol = true;
        if (pistolObject != null) pistolObject.SetActive(true);
        if (shotgunObject != null) shotgunObject.SetActive(false);
        if (shooting != null)
        {
            shooting.weaponAnimator = pistolAnimator;
            shooting.SetWeapon(true);
            shooting.SetMuzzle(pistolMuzzle);
            shooting.PlayEquip();
        }
    }

    void SelectShotgun()
    {
        isPistol = false;
        if (pistolObject != null) pistolObject.SetActive(false);
        if (shotgunObject != null) shotgunObject.SetActive(true);
        if (shooting != null)
        {
            shooting.weaponAnimator = shotgunAnimator;
            shooting.SetWeapon(false);
            shooting.SetMuzzle(shotgunMuzzle);
            shooting.PlayEquip();
        }
    }
}