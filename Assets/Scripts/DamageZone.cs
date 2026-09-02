
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damagePerTick = 10;
    [SerializeField] private float secondsBetweenTicks = 1f;
    private float _nextTickAt;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < _nextTickAt || !other.CompareTag("Player"))
        {
            return;
        }
        _nextTickAt = Time.time + secondsBetweenTicks;
        other.GetComponent<Health>()?.TakeDamage(damagePerTick);
    }
}
