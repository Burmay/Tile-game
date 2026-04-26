using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DetalesSpreader : MonoBehaviour
{
    [SerializeField] public GameObject tree;
    [SerializeField] float consistency = .1f;
    [SerializeField] float heightFilter = -.1f;
    public MeshFilter meshFilter;
    
    public List<Vector3> Points()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        List<Vector3> points = new();

        for (int t = 0; t < triangles.Length; t += 3)
        {
            float r = Random.Range(0f, 1f);
            //Debug.Log(r);
            if (r < consistency)
            {
                Vector3 v1 = vertices[triangles[t]];
                Vector3 v2 = vertices[triangles[t + 1]];
                Vector3 v3 = vertices[triangles[t + 2]];

                Vector3 center = (v1 + v2 + v3) / 3f;

                center = transform.TransformPoint(center);

                if (center[1] > heightFilter)
                {
                    points.Add(center);
                }
            }
        }
        return points;

    }

    public void Spawn()
    {
        foreach (Vector3 p in Points())
        {
            var newTree = Instantiate(tree, p, Quaternion.identity, this.transform);
            
            Renderer rend = newTree.GetComponentInChildren<Renderer>();
            rend.material = new Material(rend.sharedMaterial);
            rend.material.SetInt("_TreeIndex", Random.Range(0, 4));

            float r= Random.Range(.8f, 1f);
            Vector3 randomScale = new Vector3(r, r, r);

            newTree.transform.localScale = randomScale;

        }
    }

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        Points();
        Spawn();
    }

}
