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
        Hex hexComp = newHex.GetComponent<Hex>();

       
        hexComp.Rotation = Random.Range(0, 6);
        
        hexComp.ColorRandom = Random.Range(0f, 1f);
        
        Vector2 randomOffset = new Vector2(
            Random.Range(0f, 100f),
            Random.Range(0f, 100f)
            );

        hexComp.OffsetRandom = randomOffset;

        hexComp.MattIndex = Random.Range(0, mattList.MattList.Count);

        
        return newHex;      
        

    }

    
}
//Debug.Log(mattList.MattList[2].SidesSurfaceMatt[0]);