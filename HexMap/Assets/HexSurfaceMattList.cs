using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;


public class HexSurfaceMattList : MonoBehaviour
{
    [SerializeField]
    public List<HexSurfaceMatt> MattList = new()
    {
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {0, 0, 0, 0, 0, 0},
            MattTexturePath = null
        },
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {1, 0, 0, 0, 0, 0},
            MattTexturePath = "MattTextures/AT_M_1.png"
        },
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {1, 1, 0, 0, 0, 0},
            MattTexturePath = "MattTextures/AT_M_2.png"
        },
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {1, 1, 1, 0, 0, 0},
            MattTexturePath = "MattTextures/AT_M_3.png"
        },
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {1, 0, 0, 1, 0, 0},
            MattTexturePath = "MattTextures/AT_M_4.png"
        },
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {1, 0, 0, 1, 0, 0},
            MattTexturePath = "MattTextures/AT_M_5.png"
        },
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {1, 0, 0, 0, 1, 0},
            MattTexturePath = "MattTextures/AT_M_6.png"
        },
        new HexSurfaceMatt
        {
            SidesSurfaceMatt = new int[6] {1, 0, 1, 0, 1, 0},
            MattTexturePath = "MattTextures/AT_M_7.png"
        }

    }; 

}
