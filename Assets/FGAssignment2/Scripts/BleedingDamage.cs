using HealthSystem.Components;
using System.Collections;
using UnityEngine;

public class BleedingDamage : MonoBehaviour
{
    HealthComponent currentlyOverlapped;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<HealthComponent>(out HealthComponent component))
        {
            currentlyOverlapped = component;
            StartCoroutine(bleedingDamage());
        }
    }

    IEnumerator bleedingDamage()
    {
        while (currentlyOverlapped != null)
        {
            currentlyOverlapped.Damage(0.1f);
            yield return new WaitForSeconds(0.5f);
        }
    }
}
