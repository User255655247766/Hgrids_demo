using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;





[ExecuteInEditMode]
public class LineRendererPool : MonoBehaviour
{
    public static LineRendererPool Instance;
    public GameObject lineRendererPrefab; 
    private Queue<LineRenderer> pool = new Queue<LineRenderer>(); 

    private void OnEnable()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.Log("Ensure this script is attached to only one object.");
        }
    }

    private void OnDisable()
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }

    public LineRenderer GetLineRenderer()
    {
        if(pool.Count > 0)
        {
            LineRenderer lineRenderer = pool.Dequeue();
            // if (lineRenderer.gameObject == null)
            // {
            //     ClearAllLineRenderers();
            // }
            lineRenderer.gameObject.SetActive(true);
            return lineRenderer;
        }
        else
        {
            GameObject obj = Instantiate(lineRendererPrefab);
            
            return obj.GetComponent<LineRenderer>();
        }
    }
    
    public void ReturnLineRenderer(LineRenderer lineRenderer)
    {
        lineRenderer.gameObject.SetActive(false);
        pool.Enqueue(lineRenderer);
    }

    [Button("Clear Pool")]
    public void ClearAllLineRenderers()
    {
        if (pool.Count == 0)
        {
            Debug.Log("No LineRenderer in the pool");
            return;
        }
        while (pool.Count > 0)
        {
            LineRenderer lr = pool.Dequeue();
            if (lr != null)
            {
                DestroyImmediate(lr.gameObject);
            }
        }
        pool.Clear();
        Debug.Log("Clear All Grids LineRenderers Finished!");
    }
}

