using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class HexMap : MonoBehaviour
{
    [SerializeField] float hexRadius = 1f;
    [SerializeField] private GameObject startHex;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private Material hexMaterial;

    public Dictionary<Vector2Int, GameObject> AllHexes = new Dictionary<Vector2Int, GameObject>();
    public Dictionary<Vector2Int, GameObject> BorderSpaces = new Dictionary<Vector2Int, GameObject>();

    // LOGIC Creating new hex
    public void PlacingNewHex(Vector2Int index, GameObject hex)
    {
        //Debug.Log(index);
        hex = startHex;

        if (BorderSpaces.ContainsKey(index))
        {
            Object.Destroy(BorderSpaces[index]);
            BorderSpaces.Remove(index);
        }

        HexInstantiation(hex, index);
        MapButtonsInstantiation(index);
    }

    // Creating a mapbuttons
    public void MapButtonsInstantiation(Vector2Int index)
    {
        for (int i = 0; i < 6; i++)
        {
            Vector2Int borderIndex = FindNeighbourIndex(index, i);

            //Free space checker
            if (AllHexes.ContainsKey(borderIndex)) continue;
            if (BorderSpaces.ContainsKey(borderIndex))
            {
                //update info about sides
                continue;
            }


            Vector3 pos = HexIndexToPosition(borderIndex);

            var button = Instantiate(buttonPrefab, pos, Quaternion.identity, this.transform);
            button.name = $"Button {borderIndex}";

            BorderSpaces.Add(borderIndex, button);
            button.GetComponent<MapButton>().Index = borderIndex;

        }

    }


    // Convertion hex index to positions
    public Vector3 HexIndexToPosition(Vector2Int hexIndex)
    {
        float hexOuterRadius = hexRadius;
        float hexInnerRadius = hexRadius * 0.866025404f;

        float x = hexIndex[0] * hexOuterRadius * 1.5f;
        float z = hexIndex[1] * hexInnerRadius * 2 - hexIndex[0] * hexInnerRadius;

        return new Vector3(x, 0, z);
    }

    //Finding neighbour index for the current side
    public Vector2Int FindNeighbourIndex(Vector2Int index, int sideIndex)
    {
        Vector2Int direction = SidesDirections.direction[sideIndex];
        return index + direction;
    }

    

    // Creating a Hex GameObject
    public void HexInstantiation(GameObject hex, Vector2Int index)
    {

        Vector3 pos = HexIndexToPosition(index);

        int randomRotation = hex.GetComponent<HexData>().Rotation;
        Quaternion hexRotation = Quaternion.Euler(0, 60 * randomRotation, 0);

        var newHex = Instantiate(hex, pos, hexRotation, this.transform);
        newHex.name = $"HEX {index}";


        newHex.GetComponent<HexData>().Index = index;
        AllHexes.Add(index, hex);

        MaterialRandomiser(newHex);        
    }

 
    public void MaterialRandomiser (GameObject hex)
    {
        Renderer rend = hex.GetComponent<Renderer>();
        rend.material = new Material(rend.sharedMaterial);

        float colorRandom = hex.GetComponent<HexData>().ColorRandom;
        rend.material.SetFloat("_ColorRandom", colorRandom);

        Vector2 randomOffset = hex.GetComponent<HexData>().OffsetRandom;
        rend.material.SetVector("_NoiseGrassRandom", randomOffset);
    }

    private void Start()
    {
        PlacingNewHex(new Vector2Int(0, 0), startHex);
    }

}
