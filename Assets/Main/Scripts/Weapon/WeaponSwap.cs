using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwap : MonoBehaviour
{
    public GameObject pistolObject;
    public GameObject shotgunObject;
    public ShootingSystem shooting;

    private bool isPistol = false;

    void Start()
    {
        if (shooting == null) shooting = GetComponent<ShootingSystem>();
        SelectShotgun();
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
        if (shooting != null) shooting.SetWeapon(true);
    }

    void SelectShotgun()
    {
        isPistol = false;
        if (pistolObject != null) pistolObject.SetActive(false);
        if (shotgunObject != null) shotgunObject.SetActive(true);
        if (shooting != null) shooting.SetWeapon(false);
    }
}