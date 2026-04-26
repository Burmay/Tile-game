using NUnit.Framework;
using UnityEngine;

public class HexGenerator : MonoBehaviour
{
    [SerializeField] public GameObject HexBase;
    
    public HexSurfaceMattList mattList;

    public GameObject CreateNewHex()
    {
        var newHex = HexBase;
        mattList = new();
        HexData hexDataComp = newHex.GetComponent<HexData>();

       
        hexDataComp.Rotation = Random.Range(0, 6);
        
        hexDataComp.ColorRandom = Random.Range(0f, 1f);
        
        Vector2 randomOffset = new Vector2(
            Random.Range(0f, 100f),
            Random.Range(0f, 100f)
            );

        hexDataComp.OffsetRandom = randomOffset;

        hexDataComp.MattIndex = Random.Range(0, mattList.MattList.Count);
        
        return newHex;
    }

    
}
//Debug.Log(mattList.MattList[2].SidesSurfaceMatt[0]);