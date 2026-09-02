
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
