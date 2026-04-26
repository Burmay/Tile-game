/*

using System.Collections.Generic;
using UnityEngine;

public class TestLauncher : MonoBehaviour
{
    [SerializeField] TestNode _firstNode;
    [SerializeField] SurfaceType _selectedType;

    private Dictionary<int, TestNode> _result;

    private void Awake()
    {
        _result = new();
        _firstNode.GetClosedNodesBySurfaceType(_selectedType, _result);

        foreach (var node in _result.Values)
        {
            Debug.Log($"ID = {node.ID} by type {_selectedType}");
        }
    }
}
*/