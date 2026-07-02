// using System;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class GridIteme : MonoBehaviour
// {
//     public pCubeIndex index;
//     public int x, y, z;
//    //A*寻路算法 
//     public float G, H;
//     public float F => G + H;
//     public GridItem parent;
//     public bool isObstacle;
//     public List<GridItem> neighbors;
//     public float DistanceTo(GridIteme other)
//     {
//         float dx = Mathf.Abs(index.x - other.index.x);
//         float dy = Mathf.Abs(index.y - other.index.y);
//         float dz = Mathf.Abs(index.z - other.index.z);
//         return (dx + dy + dz) / 2f;
//     }
    
//     public float GridDistanceTo(GridItem other)
//     {
//         return Vector3.Distance(transform.position, other.transform.position);
//     }

//     public void ResetPathFinding()
//     {
//         G = float.MaxValue;
//         H = float.MinValue;
//         parent = null;
//     }
    
//     public static Vector3 Corner(Vector3 origin, int corner, float radius)
//     {
//         float angle = corner * 60;
//         angle *= Mathf.PI / 180;

//         return new Vector3(origin.x + radius * Mathf.Cos(angle), origin.y, origin.z + radius * Mathf.Sin(angle));

//     }

//     public static void GetHexMesh(float radius, ref Mesh mesh)
//     {
//         mesh = new Mesh();
//         List<Vector3> verts = new List<Vector3>();
//         List<int> tris = new List<int>();
//         List<Vector2> uvs = new List<Vector2>();


//         for (int i = 0; i < 6; i++)
//             verts.Add(Corner(Vector3.zero, i, radius));

//         tris.Add(0); tris.Add(2); tris.Add(1);
//         tris.Add(0); tris.Add(5); tris.Add(2);
//         tris.Add(2); tris.Add(5); tris.Add(3);
//         tris.Add(3); tris.Add(5); tris.Add(4);

//         uvs.Add(new Vector2(0.5f, 1.0f));
//         uvs.Add(new Vector2(1.0f, 0.75f));
//         uvs.Add(new Vector2(1.0f, 0.25f));
//         uvs.Add(new Vector2(0.5f, 0.0f));
//         uvs.Add(new Vector2(0.0f, 0.25f));
//         uvs.Add(new Vector2(0.0f, 0.75f));

//         mesh.vertices = verts.ToArray();
//         mesh.triangles = tris.ToArray();
//         mesh.uv = uvs.ToArray();

//         mesh.name = "Hexmesh";
//         mesh.RecalculateNormals();
//         mesh.RecalculateBounds();

//     }




// }
// [System.Serializable]

//     public struct pCubeIndex
//     {
//         public float x;
//         public float y;
//         public float z;
//   public bool IsValid => x + y + z == 0;
//     public pCubeIndex(float x, float y, float z)
//     {
//         this.x = x;
//         this.y = y;
//         this.z = z;
//     }
//         public override string ToString()
//     {
//         return string.Format("[" + x + "," + y + "," + z + "]");
//     }

       
//     }
