using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Slider slider;
    public Image fill;

    float targetHealth;
    public float speed = 5f;

    void Update()
    {
        slider.value = Mathf.Lerp(slider.value, targetHealth, Time.deltaTime * speed);
    }

    public void SetMaxHealth(float health)
    {
        slider.maxValue = health;
        slider.value = health;
        targetHealth = health;
    }

    public void SetHealth(float health)
    {
        targetHealth = health;

        float ratio = health / slider.maxValue;

        if (ratio > 0.6f)
            fill.color = Color.green;
        else if (ratio > 0.3f)
            fill.color = Color.yellow;
        else
            fill.color = Color.red;
    }
}