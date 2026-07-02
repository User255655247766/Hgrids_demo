#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using System;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider))]
public class MeshGenerator :MonoBehaviour
{
    public  float hexSize = 0.6f;
    private Mesh mesh;

#if UNITY_EDITOR
    void OnValidate()
    {

        EditorApplication.delayCall += () =>
        {
            if (this != null)
                GenerateHexagonMesh();
        };
    }
    #endif
    public void Awake()
    {
        GenerateHexagonMesh();
    }
    private  void GenerateHexagonMesh()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        MeshRenderer mr = GetComponent<MeshRenderer>();
        MeshCollider mc = GetComponent<MeshCollider>();

        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();
        if (mr == null) mr = gameObject.AddComponent<MeshRenderer>();
        if (mc == null) mc = gameObject.AddComponent<MeshCollider>();

        mesh = new Mesh();
        mf.mesh = mesh;

        Vector3[] vertices = new Vector3[7];
        int[] triangles = new int[18];


        vertices[0] = Vector3.zero;
        for (int i = 1; i <= 6; i++)
        {
            float angle = (Mathf.PI / 3 * i) + Mathf.PI / 6;
            vertices[i] = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * hexSize;
        }


        for (int i = 0; i < 6; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = (i + 2) % 7 == 0 ? 1 : (i + 2);
            triangles[i * 3 + 2] = i + 1;
        }


        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();


        mc.sharedMesh = null;
        mc.sharedMesh = mesh;
    }

}


