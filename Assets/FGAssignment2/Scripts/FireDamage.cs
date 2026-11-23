using HealthSystem.Components;
using System.Collections;
using UnityEngine;

public class FireDamage : MonoBehaviour
{
    HealthComponent currentlyOverlapped;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<HealthComponent>(out HealthComponent component))
        {
            currentlyOverlapped = component;
            StartCoroutine(DamageOverTime());
        }
    }

    IEnumerator DamageOverTime()
    {
        while (currentlyOverlapped != null)
        {
            currentlyOverlapped.Damage(0.1f);
            yield return new WaitForSeconds(0.5f);
        }
    }

}
