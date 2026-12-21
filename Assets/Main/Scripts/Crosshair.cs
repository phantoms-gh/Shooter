using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    public Image crosshairImage;
    public float baseSize = 6f;
    public float kickSize = 10f;
    public float kickRecover = 10f;

    private float currentSize;

    void Start()
    {
        currentSize = baseSize;
        ApplySize();
    }

    void Update()
    {
        currentSize = Mathf.Lerp(currentSize, baseSize, Time.deltaTime * kickRecover);
        ApplySize();
    }

    public void OnShoot()
    {
        currentSize = kickSize;
    }

    void ApplySize()
    {
        if (crosshairImage == null) return;
        crosshairImage.rectTransform.sizeDelta = new Vector2(currentSize, currentSize);
    }
}