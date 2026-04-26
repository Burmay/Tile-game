using UnityEngine;
/*
public class HexGrid : MonoBehaviour
{

    [SerializeField] private int _widht, _height;
    //[SerializeField] private float _tileOffsetX, _tileOffsetZ;
    [SerializeField] private float _hexRadius;
    [SerializeField] private GameObject _tile;




    void hexInstantiation(int x, int z)
    {
        // how can I place this variables outside this function?
        float hexOuterRadius = _hexRadius;
        float hexInnerRadius = _hexRadius * 0.866025404f;
        float _tileOffsetX = hexOuterRadius * 3;
        float _tileOffsetZ = hexInnerRadius;

        // convert to real position
        float posX = (x + z * .5f - z / 2) * _tileOffsetX;
        float posZ = (z) * _tileOffsetZ;

        // centering
        posX = posX - (_widht * .5f) * _tileOffsetX + hexOuterRadius;
        posZ = posZ - (_height * .5f) * _tileOffsetZ + hexInnerRadius;

        var spawnedHex = Instantiate(_tile, new Vector3(posX, 0, posZ), Quaternion.identity, this.transform);
        spawnedHex.name = $"HEX {x} {z}";

    }

    void GenerateGrid()
    {
        for (int x = 0; x < _widht; x++)
        {
            for (int z = 0; z < _height; z++)
            {
                hexInstantiation(x, z);
            }
        }
    }





    void Awake()
    {
        GenerateGrid();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
*/