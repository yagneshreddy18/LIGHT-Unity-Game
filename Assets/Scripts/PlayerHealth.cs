using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100f;
    private float maxHealth;

    public HealthBarUI healthUI;

    [Header("Damage Flash")]
    public Image damageFlashImage;
    public Color damageFlashColor = new Color(1f, 0f, 0f, 0.35f);
    public float damageFlashFadeSpeed = 4.5f;

    private Color damageFlashCurrentColor;

    void Start()
    {
        maxHealth = health;
        healthUI.SetMaxHealth(health);
        LIGHTUIEvents.OnHealthChanged?.Invoke(health, maxHealth);

        if (damageFlashImage != null)
        {
            damageFlashCurrentColor = damageFlashColor;
            damageFlashCurrentColor.a = 0f;
            damageFlashImage.color = damageFlashCurrentColor;
            damageFlashImage.enabled = true;
        }
    }

    void Update()
    {
        if (damageFlashImage == null)
            return;

        damageFlashCurrentColor = Color.Lerp(damageFlashImage.color, new Color(damageFlashColor.r, damageFlashColor.g, damageFlashColor.b, 0f), Time.deltaTime * damageFlashFadeSpeed);
        damageFlashImage.color = damageFlashCurrentColor;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0f, maxHealth);

        healthUI.SetHealth(health);
        LIGHTUIEvents.OnHealthChanged?.Invoke(health, maxHealth);

        if (damageFlashImage != null)
        {
            damageFlashCurrentColor = damageFlashColor;
            damageFlashImage.color = damageFlashCurrentColor;
        }

        if (health <= 0)
        {
            if (GameManager.instance != null)
                GameManager.instance.GameOver();
        }
    }
}
