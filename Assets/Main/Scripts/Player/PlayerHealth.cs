using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public TMP_Text healthText;
    public Image damageEffect;

    public bool IsDead { get; private set; } = false;

    private float flashAlpha = 0f;
    private float flashDecaySpeed = 2.5f;
    private float flashOnHitAlpha = 0.18f;

    void Start()
    {
        currentHealth = maxHealth;
        IsDead = false;
        if (damageEffect != null)
        {
            Color c = damageEffect.color;
            c.a = 0f;
            damageEffect.color = c;
        }
        UpdateUI();
    }

    void Update()
    {
        if (damageEffect != null && flashAlpha > 0f)
        {
            flashAlpha -= Time.deltaTime * flashDecaySpeed;
            if (flashAlpha < 0f) flashAlpha = 0f;

            Color c = damageEffect.color;
            c.a = flashAlpha;
            damageEffect.color = c;
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        currentHealth -= amount;
        if (currentHealth < 0f) currentHealth = 0f;

        flashAlpha = flashOnHitAlpha;
        if (damageEffect != null)
        {
            Color c = damageEffect.color;
            c.a = flashAlpha;
            damageEffect.color = c;
        }

        UpdateUI();

        if (currentHealth <= 0f)
        {
            IsDead = true;
            PlayersDeath.Instance.OnPlayerDied();
        }
    }

    public void ResetHealth()
    {
        IsDead = false;
        currentHealth = maxHealth;
        flashAlpha = 0f;
        if (damageEffect != null)
        {
            Color c = damageEffect.color;
            c.a = 0f;
            damageEffect.color = c;
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        if (healthText != null)
            healthText.text = "Current Health: " + Mathf.CeilToInt(currentHealth);
    }
}