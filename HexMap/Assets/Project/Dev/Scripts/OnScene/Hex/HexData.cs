using NUnit.Framework;
using UnityEngine;

public class HexData : MonoBehaviour
{
    public Vector2Int Index = new Vector2Int(0, 0);
    public int Rotation = 0; // Rotation step (0-5)
    public float ColorRandom = 0f; // random value (0-1)
    public Vector2 OffsetRandom;
    public int MattIndex = 0;
}
