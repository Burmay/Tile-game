using NUnit.Framework;
using UnityEngine;

public class Hex : MonoBehaviour
{
    
    [SerializeField] public Vector2Int Index = new Vector2Int(0, 0);
    [SerializeField] public int Rotation = 0; // Rotation step (0-5)
    [SerializeField] public float ColorRandom = 0f; // random value (0-1)
    [SerializeField] public Vector2 OffsetRandom;
    [SerializeField] public int MattIndex = 0;
    

}
