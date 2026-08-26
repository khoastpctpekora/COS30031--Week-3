// Assets/Scripts/Score.cs — viết cùng kiểu với Health ở tuần 2. Gắn vào Player.
// Coin gọi other.GetComponent<Score>()?.Add(value), nên Score nằm trên Player.
using UnityEngine;

public class Score : MonoBehaviour
{
    public int Total { get; private set; }

    public void Add(int amount)
    {
        Total += amount;
        Debug.Log($"Score = {Total}");
    }
}
