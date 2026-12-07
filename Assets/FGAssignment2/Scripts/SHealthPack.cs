            using UnityEngine;
using HealthSystem.Components;

public class SHealthPack : MonoBehaviour
{
    [SerializeField]
    HealthComponent healthComponent;
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "healPickup")
        {
            if (healthComponent.currentHealth < 75)
            {
                healthComponent.currentHealth = healthComponent.currentHealth + 25;
                Destroy(other.gameObject);
            }
        }
    }
}
