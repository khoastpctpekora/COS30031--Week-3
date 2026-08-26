// Assets/Scripts/Health.cs — component từ tuần 2. Gắn vào Player.
// Nếu bạn đã có Health.cs từ tuần 2, DÙNG bản của bạn và bỏ file này đi;
// chỉ cần nó có method TakeDamage(int). Đây là bản tương thích tối thiểu.
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    public int Current { get; private set; }

    private void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        Current = Mathf.Max(0, Current - amount);
        Debug.Log($"Health = {Current}");
        if (Current == 0)
        {
            Debug.Log("Player died");
            // TODO: respawn / reload scene nếu muốn.
        }
    }
}
