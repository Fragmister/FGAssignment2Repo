using UnityEngine;
using HealthSystem.Components;
using UnityEngine.UI;
public class HealthUI : MonoBehaviour
{
    [SerializeField]
    HealthComponent healthComponent;
    [SerializeField]
    Image healthBar, delayedBar;



    private void Update()
    {
        float healthpercent = healthComponent.currentHealth / healthComponent.maxHealth;
        healthBar.fillAmount = healthpercent;
        delayedBar.fillAmount = Mathf.Lerp(delayedBar.fillAmount, healthpercent, Time.deltaTime);
    }
}
