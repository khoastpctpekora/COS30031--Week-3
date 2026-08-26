// Assets/Scripts/DamageZone.cs — gắn vào DamageZone GameObject (Collider2D có
// Is Trigger ON, Layer = Hazard). Player cần Tag = "Player" và component Health.
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damagePerTick = 10;
    [SerializeField] private float secondsBetweenTicks = 1f;
    private float _nextTickAt;

    // OnTriggerStay2D chạy ~50 lần/giây. 10 damage mỗi lần giết player 100 máu
    // trong 1/5 giây. Vì vậy dùng timer: chỉ gây damage khi đã tới hạn.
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
