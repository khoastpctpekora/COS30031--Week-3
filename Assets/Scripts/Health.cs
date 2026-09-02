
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
          
        }
    }
}
