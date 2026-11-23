using UnityEngine;
using HealthSystem.Components;

public class Landmine : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<HealthComponent>(out HealthComponent component))
        {
            component.Damage(100);
            Destroy(gameObject);
        }
    }
}
