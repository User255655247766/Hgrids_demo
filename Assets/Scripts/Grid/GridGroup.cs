using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using System.Runtime.CompilerServices;
using System.IO;
using UnityEditor.MPE;


[ExecuteInEditMode]
public class GridGroup : MonoBehaviour
{
    public static GridGroup Instance;

    [Title("Settings")]
    public bool showGrid = false;
    private bool lastShowGrid = false;

    public bool showEdge = false;
    private bool lastShowEdge = false;

    public bool showHelper = false;
    private bool lastshowHelper = false;

    [Title("Config")]
    [PropertyOrder(1)]
    public bool onlySaveWalkableGrids = true;

    [HideInInspector]
    public bool isInit= false;


    [Title("Search")]
    public int q;
    public int r;
    public int heightOrder = 0;
    [Title("Grids")]
    [HorizontalGroup("Start")]
    public float startX;
    [HorizontalGroup("Start")]
    [Title("")]

    public float startZ;
    [HorizontalGroup("End")]
    public int endX;
    [HorizontalGroup("End")]
    public int endZ;

    [Range(10.0f, 90.0f)]
    public float SlopeAngle = 45.0f;
    public GameObject gridModel;
    private float tanSlopeAngle
    {
        get
        {
            return Mathf.Tan(Mathf.Deg2Rad * SlopeAngle);
        }
    }
    [MinValue(0.1f), MaxValue(10.0f)]
    public float hexsize = 0.6f;
    public float RayHeight = 100f;

    [Range(0.0f, 1.0f)]
    public float MaxHeightDiff = 0.3f;
    public List<GridHelper> allgrids = new List<GridHelper>();
    public List<Transform> scenes = new List<Transform>();
    public List<Transform> gridsParents = new List<Transform>();
    public List<Transform> linesParents = new List<Transform>();


    private Dictionary<Vector3, GridHelper> gridDic = new Dictionary<Vector3, GridHelper>();


    private List<GridHelper> edgeGrids = new List<GridHelper>();
    private List<LineRenderer> edgeRenderer = new List<LineRenderer>();
    private List<LineRenderer> gridRenderer = new List<LineRenderer>();


    void OnEnable()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        if (Application.isPlaying)
        {
            LoadConfigTable();
        }
    }

    void Update()
    {
        if (showGrid != lastShowGrid)
        {
            UpdateGridOutLine();
            lastShowGrid = showGrid;
        }
    }

    void OnValidate()
    {
        if (!Application.isPlaying && showGrid != lastShowGrid)
        {
            UpdateGridOutLine();
            lastShowGrid = showGrid;
        }
        if (!Application.isPlaying && showEdge != lastShowEdge)
        {
            UpdateEdgeOutLine();
            lastShowEdge = showEdge;
        }
        if (!Application.isPlaying && showHelper != lastshowHelper)
        {
            ShowHelperLine();
            lastshowHelper = showHelper;
        }
    }
    private void UpdateGridOutLine()
    {
        Vector3 offset = new Vector3(0, 0.1f, 0);
        gridRenderer.RemoveAll(lr => lr == null);
        Material outLineMaterial = Resources.Load<Material>("Material/LinesMaterial");
        // Material walkMaterial = Resources.Load<Material>("Material/walkableMaterial");
        // Material unwalkMaterial = Resources.Load<Material>("Material/unwalkableMaterial");

        // if (outLineMaterial == null || walkMaterial == null || unwalkMaterial == null)
        // {
        //     Debug.Log("Material缺失");
        //     return;

        // }
        if (outLineMaterial == null)
        {
            Debug.Log("Material缺失");
            return;
        }
        if (showGrid)
        {
            if (allgrids.Count == 0)
            {
                Debug.Log("失败,没有网格存在");
                return;
            }

            foreach (GridHelper grid in allgrids)
            {

                GridInfo info = grid.info;
                LineRenderer lr = LineRendererPool.Instance.GetLineRenderer();
                if (lr == null)
                {
                    Debug.LogError("无法获取LineRenderer");
                    continue;
                }
                //lr.material = grid.info.walkable ? walkMaterial : unwalkMaterial;
                lr.material = outLineMaterial;
                Color color = grid.info.walkable ? new Color(1, 1, 1, 0.2f) : new Color(1, 0, 0, 0.7f);
                lr.startColor = color;
                lr.endColor = color;
                lr.transform.SetParent(linesParents[info.sceneId]);
                lr.positionCount = 6;


                lr.SetPositions(new Vector3[] {
                info.vertices[0] + offset,
                info.vertices[1] + offset, info.vertices[2] + offset,
                info.vertices[3] + offset, info.vertices[4] + offset,
                info.vertices[5] + offset});
                gridRenderer.Add(lr);

            }
        }
        else
        {
            foreach (LineRenderer lr in gridRenderer)
            {
                lr.material = outLineMaterial;
                LineRendererPool.Instance.ReturnLineRenderer(lr);
            }
            gridRenderer.Clear();
        }

    }

    private void UpdateEdgeOutLine()
    {
        Vector3 offset = new Vector3(0, 0.2f, 0);
        edgeRenderer.RemoveAll(lr => lr == null);

        if (showEdge)
        {

            if (edgeGrids.Count == 0)
            {
                Debug.Log("失败,没有网格存在");
                return;
            }
            for (int i = 0; i < edgeGrids.Count; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    GridInfo info = edgeGrids[i].info;
                    if (edgeGrids[i].neighborGrids[j] == null)
                    {
                        int next = (j + 1) % 6;
                        LineRenderer line = LineRendererPool.Instance.GetLineRenderer();
                        line.transform.SetParent(linesParents[info.sceneId]);
                        line.positionCount = 2;
                        Color color = new Color(0, 1, 0, 0.5f);
                        line.startColor = color;
                        line.endColor = color;

                        line.SetPositions(new Vector3[]
                        {
                            info.vertices[j]+offset,
                            info.vertices[next]+offset
                        });
                        edgeRenderer.Add(line);
                    }

                }
            }
        }
        else
        {
            foreach (LineRenderer lr in edgeRenderer)
            {
                LineRendererPool.Instance.ReturnLineRenderer(lr);
            }
            edgeRenderer.Clear();
        }
    }

    private void ShowHelperLine()
    {
        foreach (GridHelper gh in allgrids)
        {
            Transform helper = gh.gameObject.transform;
            if (helper != null)
            {
                helper.gameObject.SetActive(showHelper);
            }
        }
    }
    public GridHelper SearchGrid(int q, int r, int heightOrder)
    {
        Vector3 index = new Vector3(q, r, heightOrder);
        if (gridDic.ContainsKey(index))
        {
            return gridDic[index];
        }
        
        return null;
    }
    [HorizontalGroup("Grids", Width = 0.5f)]
    [PropertyOrder(0)]
    [Button("扫描并生成网格")]
    [ProgressBar(0, 100)]
    public void Generate()
    {
        if (allgrids.Count != 0)
        {
            Debug.Log("生成网格失败,还有网格在地图中");
            return;
        }
        Vector3 RayPos = new Vector3(startX, RayHeight, startZ);
        q = -1;
        r = -1;

        int id = 0;
        float progress = 0.0f;

        int totalGrids = endX * endZ;
        for (int i = 0; i < endZ; i++)
        {
            RayPos.x = startX + (i % 2 == 1 ? (hexsize * 0.5f * Mathf.Sqrt(3)) : 0);
            RayPos.z = startZ + i * hexsize * 1.5f;

            q = -(i / 2) - 1;
            r++;
            for (int j = 0; j < endX; j++)
            {
                q++;
                RayPos.x += hexsize * Mathf.Sqrt(3);

                List<GridInfo> tileInfo = new List<GridInfo>();
                bool ignoreBrige = false;


                GridInfo gridInfo = GetGridInfo(RayPos, ref ignoreBrige);

                if (gridInfo != null)
                {
                    gridInfo.id = id++;
                    tileInfo.Add(gridInfo);
                    if (ignoreBrige == true)
                    {
                        GridInfo gridInfo2 = GetGridInfo(RayPos, ref ignoreBrige);
                        if (gridInfo2 != null)
                        {
                            gridInfo2.id = id++;
                            tileInfo.Add(gridInfo2);
                        }
                    }
                }

                for (int k = 0; k < tileInfo.Count; k++)
                {
                    if (LimitSlope(tileInfo[k]))
                    {
                        tileInfo[k].walkable = false;
                        tileInfo[k].slopLimit = true;
                    }

                    GameObject grid = Instantiate(gridModel, tileInfo[k].centerPos, Quaternion.identity);
                    grid.layer = LayerMask.NameToLayer("Grid");

                    grid.GetComponent<MeshCollider>().enabled = false;
                    grid.name = string.Format("grid_{0}_{1}_{2}", q, r, k);
                    grid.transform.SetParent(gridsParents[tileInfo[k].sceneId], true);
                    GridHelper helper = grid.AddComponent<GridHelper>();
                    helper.info = tileInfo[k];
                    helper.info.q = q;
                    helper.info.r = r;
                    helper.info.s = -q - r;
                    helper.info.heightOrder = k;

                    allgrids.Add(helper);
                    gridDic.Add(new Vector3(q, r, k), helper);
                }
                progress = (i * endX + j + 1) / (float)totalGrids * 50f;
                EditorUtility.DisplayProgressBar("Scanning Scene", $"Processing Scanning Grid ({i},{j})", progress);
            }
        }


        Vector3[] dirs = new Vector3[] {
            new Vector3(-1, 1, 0),
        Vector3.left,
        Vector3.down,
        new Vector3(1, -1, 0),
        Vector3.right,
        Vector3.up  };
        foreach (Vector3 key in gridDic.Keys)
        {
            gridDic[key].GetComponent<MeshCollider>().enabled = true;

            GridInfo info = gridDic[key].info;
            bool OnEdge = false;
            for (int i = 0; i < 6; i++)
            {
                if (gridDic.ContainsKey(key + dirs[i]) && Mathf.Abs(info.centerPos.y - gridDic[key + dirs[i]].info.centerPos.y) < 2 * MaxHeightDiff)
                {
                    gridDic[key].neighborGrids.Add(gridDic[key + dirs[i]]);

                }
                else if (gridDic.ContainsKey(key + dirs[i] + Vector3.forward) && Mathf.Abs(info.centerPos.y - gridDic[key + dirs[i] + Vector3.forward].info.centerPos.y) < MaxHeightDiff)
                {
                    gridDic[key].neighborGrids.Add(gridDic[key + dirs[i] + Vector3.forward]);
                }
                else if (gridDic.ContainsKey(key + dirs[i] + Vector3.back) && Mathf.Abs(info.centerPos.y - gridDic[key + dirs[i] + Vector3.back].info.centerPos.y) < MaxHeightDiff)
                {
                    gridDic[key].neighborGrids.Add(gridDic[key + dirs[i] + Vector3.back]);
                }
                else
                {
                    gridDic[key].neighborGrids.Add(null);
                    OnEdge = true;
                }

                if (OnEdge)
                {
                    edgeGrids.Add(gridDic[key]);
                }

            }
            progress = 50 + info.id / (float)gridDic.Count * 50f;
            EditorUtility.DisplayCancelableProgressBar("扫描场景", $"建立网格邻居（{info.q},{info.r},{info.heightOrder})", progress);

        }
        Debug.Log($"扫描成功! 你创建了{allgrids.Count}个网格在场景中");
        EditorUtility.ClearProgressBar();
    }




    private bool LimitSlope(GridInfo info)
    {
        Vector3 center = info.centerPos;
        float height = 0;
        float distance_near = Mathf.Sqrt(3) * hexsize;
        float distance_far = 2 * hexsize;

        for (int i = 0; i < 6; i++)
        {
            height = Mathf.Abs(center.y - info.vertices[i].y);

            if (height / hexsize > SlopeAngle && height > MaxHeightDiff)
            {
                return true;
            }
            int next = (i + 1) % 6;
            height = Mathf.Abs(info.vertices[i].y - info.vertices[next].y);
            if (height / hexsize > tanSlopeAngle && height > MaxHeightDiff)
            {
                return true;
            }

        }

        for (int i = 0; i < 3; i++)
        {

            for (int j = 2; j <= 4; j++)
            {
                int n = (i + j) % 6;
                height = Mathf.Abs(info.vertices[i].y - info.vertices[n].y);
                float distOnXZ = (j == 3) ? distance_far : distance_near;
                if (height / distOnXZ > tanSlopeAngle && height > MaxHeightDiff)
                {

                    return true;

                }
            }
        }




        return false;
    }


    [HorizontalGroup("Grids", Width = 0.5f)]
    [PropertyOrder(0)]
    [Button("清理网格")]
    public void Clear()
    {
        allgrids.Clear();
        gridDic.Clear();
        edgeGrids.Clear();
        foreach (Transform parent in gridsParents)
        {
            while (parent.childCount > 0)
            {
                DestroyImmediate(parent.GetChild(0).gameObject);
            }
        }
        Debug.Log("Clear Grids Finished!");
    }
    private GridInfo GetGridInfo(Vector3 RayPos, ref bool ignoreBrige)
    {
        GridInfo gridInfo = new GridInfo();
        int layermask = ignoreBrige ? ~(1 << LayerMask.NameToLayer("Bridge")) : -1;
        for (int k = 0; k <= 6; k++)
        {
            Vector3 rays = RayPos;
            RaycastHit hitInfo;
            float angle = (Mathf.PI / 3 * k) + Mathf.PI / 6;
            if (k > 0)
            {
                rays = RayPos + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * hexsize;
            }
            if (Physics.Raycast(rays, Vector3.down, out hitInfo, 150, layermask))
            {
                if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
                {
                    gridInfo.walkable = false;
                    gridInfo.obstacleLimit = true;
                }

                if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Bridge"))
                {
                    ignoreBrige = true;
                }
                if (k == 0)
                {
                    gridInfo.centerPos = hitInfo.point + new Vector3(0, 0.02f, 0);

                    for (int i = 0; i < scenes.Count; i++)
                    {
                        if (hitInfo.transform.parent == scenes[i])
                        {
                            gridInfo.sceneId = i;
                        }
                    }
                }
                else
                {
                    gridInfo.vertices.Add(hitInfo.point + new Vector3(0, 0.02f, 0));
                }
            }
            else
            {
                return null;
            }
        }

        return gridInfo;
    }







    [HorizontalGroup("设置")]
    [Button("添加碰撞体")]
    public void AddCollider()
    {
        MeshFilter[] allMeshFilters = GetComponentsInChildren<MeshFilter>(true); // true表示包含未激活的对象

        int addedCount = 0;
        foreach (MeshFilter mf in allMeshFilters)
        {
            GameObject obj = mf.gameObject;
            if (obj.GetComponent<Collider>() == null)
            {
                obj.AddComponent<MeshCollider>();
                addedCount++;
            }
        }
        Debug.Log($"操作完成，检查了 {allMeshFilters.Length} 个Mesh，新增了 {addedCount} 个碰撞体。");

    }



    [HorizontalGroup("Config", Width = 0.5f)]
    [PropertyOrder(1)]
    [Button("Save")]
    public void SaveToTables()
    {
        GridsConfigTable table = new GridsConfigTable();
        foreach (GridHelper hp in allgrids)
        {
            hp.info.hadConfiguration = true;
            if (onlySaveWalkableGrids && !hp.info.slopLimit && !hp.info.obstacleLimit)
            {
                table.gridInfos.Add(hp.info);
            }
            else if (!onlySaveWalkableGrids)
            {
                table.gridInfos.Add(hp.info);

            }
        }
        JsonManager.Instance.SaveData(table, "Grid/GridMapConfigTable", PathType.Streaming, JsonType.JsonUtility);
        if (File.Exists(Application.streamingAssetsPath + "/Grid/GridMapConfigTable.json"))
        {
            if (onlySaveWalkableGrids)
            {
                Debug.Log($"成功存储了{table.gridInfos.Count}个可行走的gridInfos");
            }
            else
            {
                Debug.Log($"成功存储了{table.gridInfos.Count}个gridInfos");

            }
        }
        table.gridInfos.Clear();
        table.gridInfos = null;
        table = null;
    }

    [HorizontalGroup("Config", Width = 0.5f)]
    [PropertyOrder(1)]
    [Button("Load")]
    public void LoadConfigTable()
    {

        if (allgrids.Count != 0)
        {

            Clear();

            showGrid = false;
            showEdge = false;
            LineRendererPool.Instance.ClearAllLineRenderers();
        }


        GridsConfigTable table = new GridsConfigTable();
        table = JsonManager.Instance.LoadData<GridsConfigTable>("Grid/GridMapConfigTable",
            PathType.Streaming, JsonType.JsonUtility);

        GameObject tile = gridModel;
        float progress = 0.0f;
        for (int i = 0; i < table.gridInfos.Count; i++)
        {
            GridInfo info = table.gridInfos[i];


            GameObject grid = Instantiate(tile, info.centerPos, Quaternion.identity);
            grid.layer = LayerMask.NameToLayer("Grid");

            grid.name = string.Format("grid_{0}_{1}_{2}", info.q, info.r, info.heightOrder);
            grid.transform.SetParent(gridsParents[info.sceneId], true);
            GridHelper helper = grid.AddComponent<GridHelper>();

            helper.info = info;
            helper.info.q = info.q;
            helper.info.r = info.r;
            helper.info.s = -info.q - info.r;
            helper.info.heightOrder = info.heightOrder;
            helper.info.walkable = info.walkable;
            helper.info.dynamicLimit = info.dynamicLimit;
            allgrids.Add(helper);


            gridDic.Add(new Vector3(info.q, info.r, info.heightOrder), helper);


            progress = i / (float)table.gridInfos.Count * 50f;
            EditorUtility.DisplayProgressBar("Loading GridMap", $"加载网格 ({info.q},{info.r},{info.heightOrder})", progress);
        }

        Vector3[] dirs = new Vector3[] {
            new Vector3(-1, 1, 0), Vector3.left, Vector3.down,
            new Vector3(1, -1, 0), Vector3.right, Vector3.up};
        foreach (Vector3 key in gridDic.Keys)
        {


            GridInfo info = gridDic[key].info;
            bool onEdge = false;
            for (int i = 0; i < 6; i++)
            {

                if (gridDic.ContainsKey(key + dirs[i]))
                {
                    gridDic[key].neighborGrids.Add(gridDic[key + dirs[i]]);
                }
                else if (gridDic.ContainsKey(key + dirs[i] + Vector3.forward)
                    && Mathf.Abs(info.centerPos.y - gridDic[key + dirs[i] + Vector3.forward].info.centerPos.y) < 0.3f)
                {
                    gridDic[key].neighborGrids.Add(gridDic[key + dirs[i] + Vector3.forward]);
                }
                else if (gridDic.ContainsKey(key + dirs[i] + Vector3.back)
                    && Mathf.Abs(info.centerPos.y - gridDic[key + dirs[i] + Vector3.back].info.centerPos.y) < 0.3f)
                {
                    gridDic[key].neighborGrids.Add(gridDic[key + dirs[i] + Vector3.back]);
                }

                else
                {
                    gridDic[key].neighborGrids.Add(null);
                    onEdge = true;
                }
                if (onEdge)
                {
                    edgeGrids.Add(gridDic[key]);
                }
            }

            progress = 50 + info.id / (float)gridDic.Count * 50f;
            EditorUtility.DisplayProgressBar("Loading GridMap", $"创建邻居({info.q},{info.r},{info.heightOrder})", progress);
        }
        EditorUtility.ClearProgressBar();

        if (allgrids.Count != 0)
        {
            Debug.Log($"成功加载了 {allgrids.Count} 网格");
        }
        table.gridInfos.Clear();
        table.gridInfos = null;
        table = null;

        isInit = true;
    }
    [HorizontalGroup("设置")]
    [PropertyOrder(2)]
    [Button("清除所有对象的collider")]
    public void ResetAllCollider()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform cd = transform.GetChild(i);
            for (int j = 0; j < cd.childCount; j++)
            {
                Collider collider = cd.GetChild(j).GetComponent<MeshCollider>();
                if (collider != null)
                    DestroyImmediate(collider);
            }
        }
        Debug.Log("清除成功-Collider");
    }

    [HorizontalGroup("设置")]
    [PropertyOrder(2)]
    [Button("清除所有对象的layer")]
    public void ResetAllLayer()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform cd = transform.GetChild(i);
            for (int j = 0; j < cd.childCount; j++)
            {
                cd.GetChild(j).gameObject.layer=0;
                
            }
        }
    Debug.Log("清除成功-layer");

    }
    }


public class GridsConfigTable
{
    public List<GridInfo> gridInfos = new List<GridInfo>();

}

