using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;


public class AstarPathManager : MonoBehaviour
{
    public float heightWeight = 0.5f; 
    public Player character; 
    public Animator animator; 
    public int maxNodesProcessedPerFrame = 500; 
    

    private List<GridHelper> path = new List<GridHelper>(); 
    private List<GridHelper> nearGrids = new List<GridHelper>(); 

    public Transform linesParent; 
    private Material outlineMaterial; 
    private Material reachableMaterial; 
    private Material unreachableMaterial; 
    private List<LineRenderer> pathGridsLineRenderer = new List<LineRenderer>(); 

    
    private class AstarNode : IComparable<AstarNode>
    {
        public GridHelper grid;
        public AstarNode comeFromNode;
        public float g; //从起点到当前节点的实际成本
        public float h; //从当前节点到终点的估计成本
        public float f => g + h; //f就是总成本

        public AstarNode(GridHelper grid, AstarNode comeFromNode, float g, float h)
        {
            this.grid = grid;
            this.comeFromNode = comeFromNode;
            this.g = g;
            this.h = h;
        }

        public int CompareTo(AstarNode other)
        {
            return f.CompareTo(other.f);
        }
    }

    public void Start()
    {
        if (character == null)
        {
            character = this.GetComponent<Player>(); 
        }
        if (animator == null)
        {
            animator = this.GetComponent<Animator>(); 
        }
        
        outlineMaterial = Resources.Load<Material>("Material/LinesMaterial");
        reachableMaterial = Resources.Load<Material>("Material/walkableMaterial");
        unreachableMaterial = Resources.Load<Material>("Material/unwalkableMaterial");
    }

    
  
    public IEnumerator FindPath(GridHelper start, GridHelper end)
    {
        
        MinHeap<AstarNode> openSet = new MinHeap<AstarNode>();
        HashSet<GridHelper> closedSet = new HashSet<GridHelper>(); 

        Dictionary<GridHelper, AstarNode> openSetDic = new Dictionary<GridHelper, AstarNode>(); 

        
        AstarNode startNode = new AstarNode(start, null, 0, HeuristicCostEstimate(start, end));
        openSet.Enqueue(startNode);
        openSetDic.Add(start, startNode);

        int nodesProcessedThisFrame = 0; 
        while (openSet.count > 0)
        {
            
            AstarNode current = openSet.Dequeue();

            
            if(current.grid == end)
            {
                
                path.Clear();
                while (current.grid != start)
                {
                    path.Add(current.grid);
                    current = current.comeFromNode;
                }
                path.Reverse();
                yield break;
            }

            
            openSetDic.Remove(current.grid);
            closedSet.Add(current.grid);

            
            foreach(GridHelper neighbor in current.grid.neighborGrids)
            {
                
                if (neighbor == null || !neighbor.info.walkable || closedSet.Contains(neighbor))
                {
                    continue;
                }
                
                
                float g = current.g + neighbor.info.movePrice + 
                    Mathf.Abs(current.grid.info.centerPos.y - neighbor.info.centerPos.y) * heightWeight;
                
                float h = HeuristicCostEstimate(neighbor, end);

                
                
                if(!openSetDic.ContainsKey(neighbor))
                {
                    
                    AstarNode neighborNode = new AstarNode(neighbor, current, g, h);
                    openSet.Enqueue(neighborNode);
                    openSetDic.Add(neighbor, neighborNode);
                }
                
                else if (openSetDic.ContainsKey(neighbor) && openSetDic[neighbor].f > g + h)
                {
                    
                    openSetDic[neighbor].comeFromNode = current;
                    openSetDic[neighbor].g = g;
                    openSetDic[neighbor].h = h;
                }
                nodesProcessedThisFrame++;
                if(nodesProcessedThisFrame >= maxNodesProcessedPerFrame)
                {
                    yield return null; 
                    nodesProcessedThisFrame = 0;
                }
            }
        }
        yield break;
        
    }

    
    
   
    
    public IEnumerator FindAttackPath(GridHelper start, GridHelper end, int attackDistance)
    {
        MinHeap<AstarNode> openSet = new MinHeap<AstarNode>();
        HashSet<GridHelper> closedSet = new HashSet<GridHelper>();

        Dictionary<GridHelper, AstarNode> openSetDic = new Dictionary<GridHelper, AstarNode>();

        AstarNode startNode = new AstarNode(start, null, 0, HeuristicCostEstimate(start, end));
        openSet.Enqueue(startNode);
        openSetDic.Add(start, startNode);

        int nodesProcessedThisFrame = 0;
        while (openSet.count > 0)
        {
            AstarNode current = openSet.Dequeue();

            
            if (GetDistance(current.grid, end) <= attackDistance) 
            {
                
                
                path.Clear();
                while (current.grid != start)
                {
                    path.Add(current.grid);
                    current = current.comeFromNode;
                }
                path.Reverse();
                yield break;
            }

            openSetDic.Remove(current.grid);
            closedSet.Add(current.grid);

            foreach (GridHelper neighbor in current.grid.neighborGrids)
            {
                if (neighbor == null || !neighbor.info.walkable || closedSet.Contains(neighbor))
                {
                    continue;
                }

                float g = current.g + neighbor.info.movePrice +
                    Mathf.Abs(current.grid.info.centerPos.y - neighbor.info.centerPos.y) * heightWeight;
                float h = HeuristicCostEstimate(neighbor, end);

                if (!openSetDic.ContainsKey(neighbor))
                {
                    AstarNode neighborNode = new AstarNode(neighbor, current, g, h);
                    openSet.Enqueue(neighborNode);
                    openSetDic.Add(neighbor, neighborNode);
                }
                else if (openSetDic.ContainsKey(neighbor) && openSetDic[neighbor].f > g + h)
                {
                    openSetDic[neighbor].comeFromNode = current;
                    openSetDic[neighbor].g = g;
                    openSetDic[neighbor].h = h;
                }

            }
            nodesProcessedThisFrame++;
            if (nodesProcessedThisFrame >= maxNodesProcessedPerFrame)
            {
                yield return null; 
                nodesProcessedThisFrame = 0;
            }
        }
        yield break;
    }

    private float HeuristicCostEstimate(GridHelper start, GridHelper end)
    {
        float xzDistance = GetDistance(start, end);
        float heightDiff = Mathf.Abs(start.info.centerPos.y - end.info.centerPos.y);
        return xzDistance + heightDiff * heightWeight;
    }
    
     private float GetDistance(GridHelper start, GridHelper end)
    {
        int dq = Mathf.Abs(start.info.q - end.info.q);
        int dr = Mathf.Abs(start.info.r - end.info.r);
        int ds = Mathf.Abs(start.info.s - end.info.s);
        return (dq + dr + ds) / 2.0f;
    }
    
    public IEnumerator DrawPathGrids(Action<float> calculateCost)
    {
        if(outlineMaterial == null || reachableMaterial == null || unreachableMaterial == null) 
        {
            yield break;
        }
        
        foreach (LineRenderer lr in pathGridsLineRenderer)
        {
            lr.material = outlineMaterial;
            LineRendererPool.Instance.ReturnLineRenderer(lr);
        }
        pathGridsLineRenderer.Clear();

        float apTakes = 0f; 
        float apTakePerGrid = 1.0f / character.info.runSpeed; 
        foreach(GridHelper grid in path)
        {
            GridInfo info = grid.info;
            LineRenderer lr = LineRendererPool.Instance.GetLineRenderer();
            
            apTakes += apTakePerGrid;
            
            lr.material = apTakes < character.info.actionPoint ? reachableMaterial : unreachableMaterial;

            lr.transform.SetParent(linesParent);
            lr.positionCount = 6;
            lr.SetPositions(new Vector3[] { info.vertices[0],
                    info.vertices[1], info.vertices[2],
                    info.vertices[3], info.vertices[4],
                    info.vertices[5]});
            pathGridsLineRenderer.Add(lr);
        }
        calculateCost(apTakes);
        
        yield break;
    }

    public IEnumerator ReturnGridsToPool()
    {
        if (outlineMaterial == null) 
        {
            yield break;
        }

        foreach (LineRenderer lr in pathGridsLineRenderer)
        {
            lr.material = outlineMaterial;
            LineRendererPool.Instance.ReturnLineRenderer(lr);
        }
        pathGridsLineRenderer.Clear();
        
        yield break;
    }


    
    
    
    
    
    
    
    public IEnumerator CharacterMove(float moveSpeed, float rotateSpeed, float weight)
    {
        animator.SetBool("isMoving", true); 
        animator.SetFloat("speed", weight); 
        character.isMoving = true;

        
        if (moveSpeed > rotateSpeed) 
        {
            rotateSpeed = moveSpeed;
        }
        foreach(GridHelper grid in path.ToList())
        {
            Vector3 startPos = this.transform.position; 
            Vector3 endPos = grid.info.centerPos; 
            Vector3 direction = (endPos - startPos).normalized;
            direction.y = 0; 
            Quaternion startRotation = this.transform.rotation; 
            Quaternion endRotation = Quaternion.LookRotation(direction); 

            float moveWeight = 0;
            float rotateWeight = 0;
            
            while (Vector3.Distance(this.transform.position, grid.info.centerPos) > 0.05f)
            {
                moveWeight += Time.deltaTime * moveSpeed;
                rotateWeight += Time.deltaTime * rotateSpeed;
                
                float dynamicRotateSpeed = Mathf.Max(rotateSpeed * (1 - moveWeight), 0);
                float dynamicRotateWeight = Time.deltaTime * dynamicRotateSpeed;
                this.transform.position = Vector3.Lerp(startPos, endPos, moveWeight);
                this.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight + dynamicRotateWeight);
                yield return null;
            }
            transform.position = endPos;
            transform.rotation = endRotation;
            
            character.info.q = grid.info.q;
            character.info.r = grid.info.r;
            character.info.heightOrder = grid.info.heightOrder;
        }

        character.isMoving = false;
        animator.SetBool("isMoving", false); 
    }

    
    
    
    
    
    
    
    public IEnumerator CharacterMoveInTurn(float moveSpeed, float rotateSpeed, float weight)
    {
        if(character.info.actionPoint <= 0 || path.Count == 0) 
        {
            yield break;
        }
        Debug.Log("Move Start");


        character.isMoving = true;
        
        character.nowGrid.info.dynamicLimit = false;
        character.nowGrid.info.walkable = true;
        
        bool isPlayer = false;
        if (this.CompareTag("Player"))
        {
            TurnManager.Instance.playerGrids.Remove(character.nowGrid);
            isPlayer = true;
        }
        else if (this.CompareTag("Enemy"))
        {
            TurnManager.Instance.enemyGrids.Remove(character.nowGrid);
        }
        
        HashSet<Player> opportunityAttackerList = new HashSet<Player>();

        animator.SetBool("isMoving", true); 
        animator.SetFloat("speed", weight); 

        
        if (moveSpeed > rotateSpeed) 
        {
            rotateSpeed = moveSpeed;
        }
        float apTakePerGrid = 1.0f / character.info.runSpeed; 
        foreach (GridHelper grid in path.ToList())
        {
            if (character.info.actionPoint <= 0 || character.info.hp <= 0)
            {
                yield break;
            }

            Vector3 startPos = this.transform.position; 
            Vector3 endPos = grid.info.centerPos; 
            Vector3 direction = (endPos - startPos).normalized;
            direction.y = 0; 
            Quaternion startRotation = this.transform.rotation; 
            Quaternion endRotation = Quaternion.LookRotation(direction); 

            float moveWeight = 0;
            float rotateWeight = 0;
            
            while (Vector3.Distance(this.transform.position, grid.info.centerPos) > 0.05f)
            {
                moveWeight += Time.deltaTime * moveSpeed;
                rotateWeight += Time.deltaTime * rotateSpeed;
                
                float dynamicRotateSpeed = Mathf.Max(rotateSpeed * (1 - moveWeight), 0);
                float dynamicRotateWeight = Time.deltaTime * dynamicRotateSpeed;
                this.transform.position = Vector3.Lerp(startPos, endPos, moveWeight);
                this.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight + dynamicRotateWeight);
                yield return null;
            }
            transform.position = endPos;
            transform.rotation = endRotation;

            
            bool needOpportunityAndCounterAttack = false;
            if (isPlayer) 
            {
                foreach(GridHelper neighbor in character.nowGrid.neighborGrids.ToList())
                {
                    
                    if (neighbor != null && TurnManager.Instance.enemyGrids.ContainsKey(neighbor))
                    {
                        Player opportunityAttacker = TurnManager.Instance.enemyGrids[neighbor];
                        
                        if (!opportunityAttackerList.Contains(opportunityAttacker))
                        {
                            needOpportunityAndCounterAttack = true; 
                            opportunityAttackerList.Add(opportunityAttacker); 
                            
                            Debug.Log("OpportunityAttack");
                            
                            animator.SetBool("isMoving", false); 
                            CoroutineManager.Instance.AddTask(opportunityAttacker.OpportunityAttack(character), "OpportunityAndCounterAttack"); 
                            CoroutineManager.Instance.AddTask(character.CounterAttack(opportunityAttacker), "OpportunityAndCounterAttack"); 
                        }
                    }
                }
            }
            else 
            {
                foreach (GridHelper neighbor in character.nowGrid.neighborGrids.ToList())
                {
                    
                    if (neighbor != null && TurnManager.Instance.playerGrids.ContainsKey(neighbor))
                    {
                        Player opportunityAttacker = TurnManager.Instance.playerGrids[neighbor];
                        
                        if (!opportunityAttackerList.Contains(opportunityAttacker))
                        {
                            needOpportunityAndCounterAttack = true; 
                            opportunityAttackerList.Add(opportunityAttacker); 
                            
                            Debug.Log("OpportunityAttack");
                            
                            animator.SetBool("isMoving", false); 
                            CoroutineManager.Instance.AddTask(opportunityAttacker.OpportunityAttack(character), "OpportunityAndCounterAttack"); 
                            CoroutineManager.Instance.AddTask(character.CounterAttack(opportunityAttacker), "OpportunityAndCounterAttack"); 
                        }
                    }
                }
            }
            yield return null;

            if (needOpportunityAndCounterAttack) 
            {
                CoroutineManager.Instance.PauseGroup(character.info.name); 
                
                CoroutineManager.Instance.BindCallback("OpportunityAndCounterAttack", () =>
                {
                    CoroutineManager.Instance.ResumeGroup(character.info.name); 
                    if (character.info.actionPoint > 0 && character.info.hp > 0)
                    {
                        animator.SetBool("isMoving", true); 
                    }
                    Debug.Log("Resume");
                });
                CoroutineManager.Instance.StartGroup("OpportunityAndCounterAttack");
                
            }

            
            character.info.q = grid.info.q;
            character.info.r = grid.info.r;
            character.info.heightOrder = grid.info.heightOrder;

            
            character.info.actionPoint -= apTakePerGrid;
            UITurn.Instance.UpdateActionBall(character.info.actionPoint, 0);
            if (character.info.actionPoint <= 0)
            {
                break;
            }
            yield return null;
        }

        character.isMoving = false;
        animator.SetBool("isMoving", false); 

        
        character.nowGrid.info.dynamicLimit = true;
        character.nowGrid.info.walkable = false;
        
        if (isPlayer)
        {
            TurnManager.Instance.playerGrids.Add(character.nowGrid, character);
        }
        else
        {
            TurnManager.Instance.enemyGrids.Add(character.nowGrid, character);
        }

        Debug.Log("Move Finish");
        yield return null;
    }

    
    
    
    
    
    

    
    
    
    
    public IEnumerator CorrectCharacterPositionInTurn(List<Player> triggers)
    {
        if (triggers.Count == 0)
        {
            yield break;
        }

        character.isMoving = true;
        animator.SetBool("isMoving", true); 
        animator.SetFloat("speed", 0);

        Vector3 startPos = this.transform.position; 
        Vector3 endPos = character.nowGrid.info.centerPos; 
        Vector3 direction = (endPos - this.transform.position).normalized;
        direction.y = 0; 
        Quaternion startRotation = this.transform.rotation; 
        Quaternion endRotation = Quaternion.LookRotation(direction); 

        float moveSpeed = character.info.walkSpeed;
        float rotateSpeed = character.info.rotateSpeed;
        float moveWeight = 0;
        float rotateWeight = 0;
        
        while (Vector3.Distance(this.transform.position, endPos) > 0.05f)
        {
            moveWeight += Time.deltaTime * moveSpeed;
            rotateWeight += Time.deltaTime * rotateSpeed;
            this.transform.position = Vector3.Lerp(startPos, endPos, moveWeight);
            this.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
            yield return null;
        }
        transform.position = endPos;
        transform.rotation = endRotation;

        character.isMoving = false;
        animator.SetBool("isMoving", false);

        
        if(triggers.Count <= 1)
        {
            yield break;
        }

        
        rotateWeight = 0;
        if (CompareTag("Player"))
        {
            endRotation = Quaternion.LookRotation(triggers[triggers.Count - 1].transform.position - transform.position);
        }
        else if (CompareTag("Enemy"))
        {
            endRotation = Quaternion.LookRotation(triggers[0].transform.position - transform.position);
        }
        while (Quaternion.Angle(this.transform.rotation, endRotation) > 0.05f)
        {
            rotateWeight += Time.deltaTime * rotateSpeed * 0.5f;
            this.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
            yield return null;
        }
        transform.rotation = endRotation;
    }


    
    
    
    
    
    //计算附近的格子，随后回调接受格子列表
    public IEnumerator GetNearGrids(int groupCount, Action<List<GridHelper>> callback)
    {
        
        
        if (path.Count <= 1 || groupCount == 0)
        {//路径短或者没有跟随者直接返回
            yield break;
        }

        nearGrids.Clear();
        GridHelper targetGrid = path[path.Count - 1];
        
        if (nearGrids.Count < groupCount && path.Count >= 4)
        {
            GridHelper lastBut4 = path[path.Count - 4]; 
            GridHelper lastBut3 = path[path.Count - 3]; 
            int dir = 0; 
            for (; dir < 6; dir++)
            {
                if (lastBut3.neighborGrids[dir] == lastBut4)
                {
                    break;
                }
                yield return null;
            }
            
            TryAddNearGrids(lastBut3.neighborGrids[(dir + 2) % 6], targetGrid);
            TryAddNearGrids(lastBut3.neighborGrids[(dir + 4) % 6], targetGrid);
            TryAddNearGrids(lastBut4, targetGrid);
        }
        
        if (nearGrids.Count < groupCount && path.Count >= 3)
        {
            GridHelper lastBut3 = path[path.Count - 3]; 
            GridHelper lastBut2 = path[path.Count - 2]; 
            int dir = 0;
            for (; dir < 6; dir++)
            {
                if (lastBut2.neighborGrids[dir] == lastBut3)
                {
                    break;
                }
                yield return null;
            }
            TryAddNearGrids(lastBut2.neighborGrids[(dir + 2) % 6], targetGrid);
            TryAddNearGrids(lastBut2.neighborGrids[(dir + 4) % 6], targetGrid);
            TryAddNearGrids(lastBut3, targetGrid);
        }
        
        if (nearGrids.Count < groupCount && path.Count >= 2)
        {
            GridHelper lastBut2 = path[path.Count - 2]; 
            int dir = 0;
            for (; dir < 6; dir++)
            {
                if (targetGrid.neighborGrids[dir] == lastBut2)
                {
                    break;
                }
                yield return null;
            }
            TryAddNearGrids(targetGrid.neighborGrids[(dir + 1) % 6], targetGrid);
            TryAddNearGrids(targetGrid.neighborGrids[(dir + 5) % 6], targetGrid);
            TryAddNearGrids(lastBut2, targetGrid);
        }
        
        int index = 5; 
        while (nearGrids.Count < groupCount && index <= path.Count)
        {
            nearGrids.Add(path[path.Count - index]);
            index++;
            yield return null;
        }
        Queue<GridHelper> queue = new Queue<GridHelper>();
        queue.Enqueue(path[path.Count - 1]);
        while (nearGrids.Count < groupCount && queue.Count > 0)//bfs
        {
            GridHelper current = queue.Dequeue();

            foreach (GridHelper grid in current.neighborGrids)
            {
                if (grid == null || nearGrids.Contains(grid))
                {
                    continue;
                }
                if (nearGrids.Count >= groupCount)
                {
                    break;
                }
                nearGrids.Add(grid);
                queue.Enqueue(grid);
            }
            yield return null;
        }
        
        if (nearGrids.Count >= groupCount)
        {
            callback?.Invoke(nearGrids);
        }
        yield return null;
    }

    
    
    
    
    
    private void TryAddNearGrids(GridHelper near, GridHelper target)
    {
        if (!nearGrids.Contains(near) && near != target)
        {
            nearGrids.Add(near);
        }
    }

    
    
    
    
    
    
   

    
    
    
    
    
    
    
}

