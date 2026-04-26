/*

using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class TestNode : MonoBehaviour
{
    //[SerializeField] List<TestNode> _conects;
    [SerializeField] int _id;
    [SerializeField] NodeSide[] _sides = new NodeSide[6];
    
    public int ID => _id;

    public void GetClosedNodesBySurfaceType(SurfaceType type, Dictionary<int, TestNode> pastNodes)
    {
        if (pastNodes.ContainsKey(_id)) return;

        pastNodes.Add(_id, this);

        foreach(var side in _sides)
        {
            if(side.SurfaceType == type && side.IsClosed)
            {
                side.Connect.GetClosedNodesBySurfaceType(type, pastNodes);
            }
        }
    }
}

[Serializable]
public class NodeSide
{
    public int SideIndex;
    public TestNode Connect;
    public SurfaceType SurfaceType;
    public bool IsClosed;
}
*/
