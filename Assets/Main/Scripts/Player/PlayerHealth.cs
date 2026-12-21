using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public TMP_Text healthText;

    public bool IsDead { get; private set; } = false;

    void Start()
    {
        currentHealth = maxHealth;
        IsDead = false;
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        currentHealth -= amount;
        if (currentHealth < 0f) currentHealth = 0f;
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
        UpdateUI();
    }

    void UpdateUI()
    {
        if (healthText != null)
            healthText.text = "Current Health: " + Mathf.CeilToInt(currentHealth);
    }
}