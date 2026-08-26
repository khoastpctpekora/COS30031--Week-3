// Assets/Scripts/Coin.cs — gắn vào Coin GameObject (Collider2D có Is Trigger ON,
// Layer = Pickup). Player cần Tag = "Player" và một component Score.
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Filtering (Layer Collision Matrix) đã loại phần lớn; dòng này chặn phần
        // còn lại. Dùng CompareTag chứ không phải other.tag == "Player" để tránh
        // cấp phát chuỗi — quan trọng với thứ chạy thường xuyên.
        if (!other.CompareTag("Player"))
        {
            return;
        }
        other.GetComponent<Score>()?.Add(value);
        Destroy(gameObject);
    }
}
