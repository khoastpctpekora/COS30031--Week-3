
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (!other.CompareTag("Player"))
        {
            return;
        }
        other.GetComponent<Score>()?.Add(value);
        Destroy(gameObject);
    }
}
