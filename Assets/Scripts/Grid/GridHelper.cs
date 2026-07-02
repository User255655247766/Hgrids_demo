using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

[System.Serializable]
public class GridInfo
{
    [ReadOnly]
    public int id;
    public int sceneId;

    [ReadOnly]
    public int q;
    [ReadOnly]
    public int r;
    [ReadOnly]
    public int s;
    [ReadOnly]
    public int heightOrder;
    public bool hadConfiguration = false;

    [Header("中心点")]
    public Vector3 centerPos;
    
    
    public List<Vector3> vertices = new List<Vector3>();

    [Header("行动点数")]
    public float movePrice = 1;

    public bool walkable = true;
    
    public bool slopLimit = false;
    
    public bool obstacleLimit = false;
    
    public bool dynamicLimit = false;
}

[ExecuteInEditMode]
public class GridHelper : MonoBehaviour
{
    public GridInfo info = new GridInfo();

    [Header("邻居数组")]
    public List<GridHelper> neighborGrids = new List<GridHelper>();

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    
    [Button("Register Grid")]
    public void RegisterGrid()
    {

    }

    
    public void UnregisterGrid()
    {

    }

}

