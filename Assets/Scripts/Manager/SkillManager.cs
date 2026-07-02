using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.Text;

public class SkillManager : MonoBehaviour
{
    private static SkillManager instance;
    public static SkillManager Instance => instance;

    private List<LineRenderer> maxDistanceEdgeGridsLineRenderers = new List<LineRenderer>(); 
    private List<LineRenderer> skillTargetEdgeGridsLineRenderers = new List<LineRenderer>(); 
    public Transform linesParent; 
    private Material outlineMaterial; 
    private Material skillMaxDistanceMaterial; 
    private Material skillTargetMaterial; 

    public int maxNodesProcessedPerFrame = 100; 
    private WaitForSeconds oneTurnTime = new WaitForSeconds(6.0f); 

    void Awake() => instance = this;

    
    void Start()
    {
        
        outlineMaterial = Resources.Load<Material>("Materials/outlineRendererMaterial");
        skillMaxDistanceMaterial = Resources.Load<Material>("Materials/skillMaxDistanceMaterial");
        skillTargetMaterial = Resources.Load<Material>("Materials/skillTargetMaterial");
    }

    
    void Update()
    {
        
    }

    
    
    
    
    
    public void ActivateSkill(Player character, SkillBaseData skill)
    {
        
        if (skill.remainingTurns > 0 || (character.isTurn && character.info.actionPoint < skill.actionPointTakes)
            || character.isMoving || character.isAttacking || character.isSkillTargeting)
        {
            return;
        }
        Debug.Log("ActicateSkill");
        character.isSkillTargeting = true; 
        StartCoroutine(ProcessSkillTargeting(character, skill)); 
    }

 
    private IEnumerator ProcessSkillTargeting(Player character, SkillBaseData skill)
    {
        if (skill is EffectApplicationSkillData)
        {
            yield return ProcessEffectApplicationSkillTargeting(character, skill as EffectApplicationSkillData); 
        }
        else if (skill is SummonSkillData)
        {
            yield return ProcessSummonSkillDataTargeting(character, skill as SummonSkillData); 
        }
    }
 
    private IEnumerator ProcessEffectApplicationSkillTargeting(Player character, EffectApplicationSkillData skill)
    {
        Debug.Log("ProcessEffectApplicationSkillTargeting");
        
        if (skill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered)
        {
            HashSet<GridHelper> maxDistanceGrids = new HashSet<GridHelper>();
            CoroutineManager.Instance.AddTask(GetSkillMaxDistanceAreaGrids(character, skill, maxDistanceGrids), character.info.name + "_skillTargeting");
            CoroutineManager.Instance.AddTask(DrawEdgeGrids(maxDistanceGrids, maxDistanceEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
            CoroutineManager.Instance.StartGroup(character.info.name + "_skillTargeting");
            yield return new WaitUntil(() => CoroutineManager.Instance.TaskInGroupIsEmpty(character.info.name + "_skillTargeting"));
        }

        bool skillTargeting = true; 
        while (skillTargeting)
        {
            yield return null;

            if (character != GroupManager.Instance.leader)
            {
                StartCoroutine(ReturnEdgeGridsToPool(maxDistanceEdgeGridsLineRenderers)); 
                StartCoroutine(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers)); 
                yield return new WaitUntil(() => character == GroupManager.Instance.leader); 
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Player targetCharacter = null;
            GridHelper targetGrid = null;
            
            if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out hit, 100, LayerMask.GetMask("Grid", "Character", "Model"))
                && !character.isMoving && !character.isAttacking) 
            {
                targetCharacter = hit.collider.GetComponent<Player>();
                targetGrid = hit.collider.GetComponent<GridHelper>();
                
                if (skill.effectArea.targetingPattern == EffectTargetingPattern.SingleTarget)
                {
                    
                    if (targetCharacter != null && GetDistance(character.nowGrid, targetCharacter.nowGrid) <= skill.effectArea.maxDistance)
                    {
                        CoroutineManager.Instance.AddTask(DrawEdgeGrids(new HashSet<GridHelper>() { targetCharacter.nowGrid }, skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                        UITurn.Instance.UpdateActionBall(character.info.actionPoint, skill.actionPointTakes);
                    }
                    
                    else
                    {
                        CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                    }
                }
                
                else
                {
                    if (targetCharacter != null) 
                    {
                        targetGrid = targetCharacter.nowGrid;
                    }
         
                    
                    
                    if ((skill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered && targetGrid != null && GetDistance(character.nowGrid, targetGrid) <= skill.effectArea.maxDistance)
                        || (skill.effectArea.effectAnchor == EffectAnchorMode.selfCentered && targetGrid != null))
                    {
                        HashSet<GridHelper> skillTargetGrids = new HashSet<GridHelper>();
                        CoroutineManager.Instance.AddTask(GetSkillEffectsAreaGrids(character, skill, targetGrid, skillTargetGrids), character.info.name + "_skillTargeting");
                        CoroutineManager.Instance.AddTask(DrawEdgeGrids(skillTargetGrids, skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                        UITurn.Instance.UpdateActionBall(character.info.actionPoint, skill.actionPointTakes);
                    }
                }
            }
            else 
            {
                
                if (skill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered)
                {
                    CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                }
            }

            if (!Input.GetKey(KeyCode.LeftAlt) && !EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0)) 
            {
                bool applySkillEffects = false; 

                
                if (skill.effectArea.targetingPattern == EffectTargetingPattern.SingleTarget)
                {
                    
                    if(targetCharacter != null && GetDistance(character.nowGrid, targetCharacter.nowGrid) <= skill.effectArea.maxDistance)
                    {
                        CoroutineManager.Instance.AddTask(ApplyEffectApplicationSkillEffects(character, skill, targetCharacter), character.info.name);
                        applySkillEffects = true;
                    }
                }
                
                else
                {
                    
          
                    
                    if ((skill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered && targetGrid != null && GetDistance(character.nowGrid, targetGrid) <= skill.effectArea.maxDistance)
                        || (skill.effectArea.effectAnchor == EffectAnchorMode.selfCentered && targetGrid != null))
                    {
                        CoroutineManager.Instance.AddTask(ApplyEffectApplicationSkillEffects(character, skill, targetGrid), character.info.name);
                        applySkillEffects = true;
                    }
                }

                
                if (applySkillEffects)
                {
                    skillTargeting = false; 

                    
                    CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(maxDistanceEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                    
                    CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");

                    CoroutineManager.Instance.StartGroup(character.info.name); 
                }
            }

            
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                skillTargeting = false; 
                character.isSkillTargeting = false;

                
                CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(maxDistanceEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                
                CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                Debug.Log("StopSkillTargeting");
            }

            CoroutineManager.Instance.StartGroup(character.info.name + "_skillTargeting");
        }
    }

    
    
    
    
    
    
    private IEnumerator ProcessSummonSkillDataTargeting(Player character, SummonSkillData skill)
    {
        Debug.Log("ProcessSummonSkillDataTargeting");
        
        
        if (skill.summonArea.effectAnchor == EffectAnchorMode.selectableCentered)
        {
            HashSet<GridHelper> maxDistanceGrids = new HashSet<GridHelper>();
            CoroutineManager.Instance.AddTask(GetSkillMaxDistanceAreaGrids(character, skill, maxDistanceGrids), character.info.name + "_skillTargeting");
            CoroutineManager.Instance.AddTask(DrawEdgeGrids(maxDistanceGrids, maxDistanceEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
            CoroutineManager.Instance.StartGroup(character.info.name + "_skillTargeting");
            yield return new WaitUntil(() => CoroutineManager.Instance.TaskInGroupIsEmpty(character.info.name + "_skillTargeting"));
        }

        bool skillTargeting = true; 
        while (skillTargeting)
        {
            yield return null;

            if (character != GroupManager.Instance.leader)
            {
                StartCoroutine(ReturnEdgeGridsToPool(maxDistanceEdgeGridsLineRenderers)); 
                StartCoroutine(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers)); 
                yield return new WaitUntil(() => character == GroupManager.Instance.leader); 
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            Player targetCharacter = null;
            GridHelper targetGrid = null;
            
            if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out hit, 100, LayerMask.GetMask("Grid", "Character", "Model"))
                && !character.isMoving && !character.isAttacking) 
            {
                targetCharacter = hit.collider.GetComponent<Player>();
                targetGrid = hit.collider.GetComponent<GridHelper>();
                
                if (skill.summonArea.effectAnchor == EffectAnchorMode.selfCentered && targetCharacter != null)
                {
                    targetGrid = targetCharacter.nowGrid;
                }

                
                
                
                if ((skill.summonArea.effectAnchor == EffectAnchorMode.selectableCentered && targetGrid != null && GetDistance(character.nowGrid, targetGrid) <= skill.summonArea.maxDistance)
                    || (skill.summonArea.effectAnchor == EffectAnchorMode.selfCentered && targetGrid != null))
                {
                    HashSet<GridHelper> skillTargetGrids = new HashSet<GridHelper>();
                    CoroutineManager.Instance.AddTask(GetSkillEffectsAreaGrids(character, skill, targetGrid, skillTargetGrids), character.info.name + "_skillTargeting");
                    CoroutineManager.Instance.AddTask(DrawEdgeGrids(skillTargetGrids, skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                    UITurn.Instance.UpdateActionBall(character.info.actionPoint, skill.actionPointTakes);
                }
            }
            else 
            {
                
                if (skill.summonArea.effectAnchor == EffectAnchorMode.selectableCentered)
                {
                    CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                }
            }

            if (!Input.GetKey(KeyCode.LeftAlt) && !EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0)) 
            {
                bool applySkillEffects = false; 

                
                
                
                if ((skill.summonArea.effectAnchor == EffectAnchorMode.selectableCentered && targetGrid != null && GetDistance(character.nowGrid, targetGrid) <= skill.summonArea.maxDistance)
                    || (skill.summonArea.effectAnchor == EffectAnchorMode.selfCentered && targetGrid != null))
                {
                    CoroutineManager.Instance.AddTask(ApplySummonSkillEffects(character, skill, targetGrid), character.info.name);
                    applySkillEffects = true;
                }

                
                if (applySkillEffects)
                {
                    skillTargeting = false; 

                    
                    CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(maxDistanceEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                    
                    CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");

                    CoroutineManager.Instance.StartGroup(character.info.name); 
                }
            }

            
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                skillTargeting = false; 
                character.isSkillTargeting = false;

                
                CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(maxDistanceEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                
                CoroutineManager.Instance.AddTask(ReturnEdgeGridsToPool(skillTargetEdgeGridsLineRenderers), character.info.name + "_skillTargeting");
                Debug.Log("StopSkillTargeting");
            }

            CoroutineManager.Instance.StartGroup(character.info.name + "_skillTargeting");
        }
    }

    
    
    
    
    
    
    
    public IEnumerator ApplyEffectApplicationSkillEffects(Player character, EffectApplicationSkillData skill, Player targetCharacter)
    {
        Debug.Log($"{character.info.name} ApplyEffectApplicationSkillEffects {skill.skillName} to {targetCharacter.info.name}");
        
        
        
        
        

        
        if ((!skill.effectArea.affectSelf && targetCharacter == character) 
            || (!skill.effectArea.affectSelfCamp && targetCharacter.tag == character.tag && targetCharacter != character) 
            || (!skill.effectArea.affectOppositeCamp && targetCharacter.tag != character.tag)) 
        {
            character.isSkillTargeting = false; 
            yield break;
        }
        

        
        if(targetCharacter != character)
        {
            Vector3 direction = (targetCharacter.transform.position - character.transform.position).normalized;
            direction.y = 0; 
            Quaternion startRotation = character.transform.rotation; 
            Quaternion endRotation = Quaternion.LookRotation(direction); 
            float rotateWeight = 0;
            while (Quaternion.Angle(character.transform.rotation, endRotation) > 0.5f)
            {
                rotateWeight += Time.deltaTime * character.info.rotateSpeed;
                character.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
                yield return null;
            }
            character.transform.rotation = endRotation;
        }

        
        if (skill.shouldMoveToTarget)
        {
            character.transform.position = targetCharacter.transform.position;
        }

        
        if (skill.damageDiceCount > 0 )
        {
            yield return character.AppplySkillEffectsOnTarget(skill, new HashSet<Player>() { targetCharacter });
        }

        
        UpdateSkillInfoAfterUseSkill(character, skill);

        
        if (character.isTurn)
        {
            character.info.actionPoint -= skill.actionPointTakes;
            UITurn.Instance.UpdateActionBall(character.info.actionPoint, 0);
            Debug.Log($"actionPoint {character.info.actionPoint}");
        }

        character.isSkillTargeting = false;
        yield break;
    }

    
    
    
    
    
    
    
    public IEnumerator ApplyEffectApplicationSkillEffects(Player character, EffectApplicationSkillData skill, GridHelper targetGrid)
    {
        Debug.Log($"{character.info.name} ApplyEffectApplicationSkillEffects {skill.skillName} to grid{targetGrid.info.q},{targetGrid.info.r}");
        
        
        
        
        

        
        if (targetGrid != character.nowGrid)
        {
            Vector3 direction = (targetGrid.transform.position - character.transform.position).normalized;
            direction.y = 0; 
            Quaternion startRotation = character.transform.rotation; 
            Quaternion endRotation = Quaternion.LookRotation(direction); 
            float rotateWeight = 0;
            while (Quaternion.Angle(character.transform.rotation, endRotation) > 0.5f)
            {
                rotateWeight += Time.deltaTime * character.info.rotateSpeed;
                character.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
                yield return null;
            }
            character.transform.rotation = endRotation;
        }

        
        if (skill.shouldMoveToTarget)
        {
            GridHelper lastGrid = character.nowGrid;
            character.transform.position = targetGrid.transform.position;
            character.info.q = targetGrid.info.q;
            character.info.r = targetGrid.info.r;
            
            if (character.isTurn)
            {
                if (character.tag == "Player")
                {
                    if (TurnManager.Instance.playerGrids.ContainsKey(lastGrid))
                    {
                        TurnManager.Instance.playerGrids.Remove(lastGrid);
                    }
                    TurnManager.Instance.playerGrids.TryAdd(character.nowGrid, character);
                }
                else if (character.tag == "Enemy")
                {
                    if (TurnManager.Instance.enemyGrids.ContainsKey(lastGrid))
                    {
                        TurnManager.Instance.enemyGrids.Remove(lastGrid);
                    }
                    TurnManager.Instance.enemyGrids.TryAdd(character.nowGrid, character);
                }
            }
        }

        
        HashSet<GridHelper> skillTargetGrids = new HashSet<GridHelper>();
        yield return GetSkillEffectsAreaGrids(character, skill, targetGrid, skillTargetGrids);

        
        HashSet<Player> effectsTarget = new HashSet<Player>();
        
        if (character.isTurn)
        {
            
            foreach (GridHelper grid in skillTargetGrids)
            {
                if (TurnManager.Instance.playerGrids.ContainsKey(grid))
                {
                    Player targetCharacter = TurnManager.Instance.playerGrids[grid];
                    if (!effectsTarget.Contains(targetCharacter))
                    {
                        effectsTarget.Add(targetCharacter);
                    }
                }
                if (TurnManager.Instance.enemyGrids.ContainsKey(grid))
                {
                    Player targetCharacter = TurnManager.Instance.enemyGrids[grid];
                    if (!effectsTarget.Contains(targetCharacter))
                    {
                        effectsTarget.Add(targetCharacter);
                    }
                }
            }
            yield return null;
        }
        
        else
        {
            
            foreach (GridHelper grid in skillTargetGrids)
            {
                RaycastHit hit;
                Player targetCharacter = null;
                
                if (Physics.Raycast(grid.transform.position + Vector3.up * 50, Vector3.down, out hit, 100, LayerMask.GetMask("Character", "Model")))
                {
                    targetCharacter = hit.collider.GetComponent<Player>();
                    if (targetCharacter != null && !effectsTarget.Contains(targetCharacter))
                    {
                        effectsTarget.Add(targetCharacter);
                    }
                }
                
            }
        }

        
        if (effectsTarget.Contains(character) && !skill.effectArea.affectSelf)
        {
            effectsTarget.Remove(character); 
        }
        foreach (Player target in effectsTarget.ToList())
        {
            if ((character.tag == target.tag && character != target && !skill.effectArea.affectSelfCamp) 
                || (character.tag != target.tag && !skill.effectArea.affectOppositeCamp)) 
            {
                effectsTarget.Remove(target);
            }
            yield return null;
        }

        
        if (skill.damageDiceCount > 0 )
        {
            yield return character.AppplySkillEffectsOnTarget(skill, effectsTarget);
        }

        
        UpdateSkillInfoAfterUseSkill(character, skill);

        
        if (character.isTurn)
        {
            character.info.actionPoint -= skill.actionPointTakes;
            if (character.CompareTag("Player"))
            {
                UITurn.Instance.UpdateActionBall(character.info.actionPoint, 0);
            }
        }

        character.isSkillTargeting = false;
        yield break;
    }

    
    
    
    
    
    
    
    public IEnumerator ApplySummonSkillEffects(Player character, SummonSkillData skill, GridHelper targetGrid)
    {
        Debug.Log($"{character.info.name} ApplySummonSkillEffects {skill.skillName} to grid{targetGrid.info.q},{targetGrid.info.r}");

        
        if (targetGrid != character.nowGrid)
        {
            Vector3 direction = (targetGrid.transform.position - character.transform.position).normalized;
            direction.y = 0; 
            Quaternion startRotation = character.transform.rotation; 
            Quaternion endRotation = Quaternion.LookRotation(direction); 
            float rotateWeight = 0;
            while (Quaternion.Angle(character.transform.rotation, endRotation) > 0.5f)
            {
                rotateWeight += Time.deltaTime * character.info.rotateSpeed;
                character.transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotateWeight);
                yield return null;
            }
            character.transform.rotation = endRotation;
            Debug.Log("ApplySummonSkillEffects2");
        }

        
        HashSet<GridHelper> summonedUnitGrids = new HashSet<GridHelper>();
        
        if (skill.summonArea.effectAnchor == EffectAnchorMode.selectableCentered)
        {
            yield return InitializeSummonedUnitsGrids(character, skill, targetGrid, summonedUnitGrids);
        }
        
        else
        {
            yield return InitializeSummonedUnitsGrids(character, skill, character.nowGrid, summonedUnitGrids);
        }
        Debug.Log("ApplySummonSkillEffects3");
        
        yield return character.CreatSummonedUnitOnTargetGrids(skill, summonedUnitGrids);

        
        UpdateSkillInfoAfterUseSkill(character, skill);

        
        if (character.isTurn)
        {
            character.info.actionPoint -= skill.actionPointTakes;
            UITurn.Instance.UpdateActionBall(character.info.actionPoint, 0);
            Debug.Log($"actionPoint {character.info.actionPoint}");
        }
        
        character.isSkillTargeting = false;
        yield break;
    }


    
    
    
    
    
    public bool LearnSkill(Player character, SkillBaseData skill)
    {
        
        if(character.characterSkills.Any(characterSkill => characterSkill.skillName == skill.skillName))
        {
            return false;
        }
        
        SkillBaseData copy = Instantiate(skill);
        skill = copy;
        
        character.characterSkills.Add(skill);

        
        UISkillBarManager.Instance.AddSkillIconToBar(character, skill);
        return true;
    }

    
    
    
    
    
    public void RemoveSkill(Player character, SkillBaseData skill)
    {
        if (!character.characterSkills.Contains(skill))
        {
            skill = character.characterSkills.Where(characterSkill => characterSkill.skillName == skill.skillName).LastOrDefault();
            if (!character.characterSkills.Contains(skill))
            {
                
                return;
            }
        }
        character.characterSkills.Remove(skill);

        
        UISkillBarManager.Instance.RemoveSkillIconFromBar(skill);
    }

    
    
    
    
    
    
    
    private IEnumerator GetCircleAreaGrids(GridHelper centerGrid, int radius, HashSet<GridHelper> grids, bool includeStartGrid)
    {
        Queue<Vector2Int> openSet = new Queue<Vector2Int>();
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        Vector2Int startPos = new Vector2Int(centerGrid.info.q, centerGrid.info.r);
        openSet.Enqueue(startPos);

        int nodesProcessedThisFrame = 0;
        
        Vector2Int[] dirs = { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(1, -1), new Vector2Int(0, -1), new Vector2Int(-1, 0), new Vector2Int(-1, 1)};
        
        int currentRadius = 0;
        while (currentRadius <= radius)
        {
            int count = openSet.Count;
            
            for (int i = 0; i < count; i++)
            {
                Vector2Int current = openSet.Dequeue();
                closedSet.Add(current);

                foreach (Vector2Int dir in dirs)
                {
                    Vector2Int neighbor = current + dir; 
                    if (closedSet.Contains(neighbor)) 
                    {
                        continue;
                    }
                    openSet.Enqueue(neighbor);
                }
            }

            nodesProcessedThisFrame++;
            if (nodesProcessedThisFrame >= maxNodesProcessedPerFrame)
            {
                yield return null; 
                nodesProcessedThisFrame = 0;
            }

            currentRadius++;
        }
        
        if (!includeStartGrid)
        {
            closedSet.Remove(startPos);
        }
        
        foreach(Vector3Int pos in closedSet)
        {
            GridHelper grid = GridGroup.Instance.SearchGrid(pos.x, pos.y, 0);
            if (grid != null && !grids.Contains(grid))
            {
                grids.Add(grid); 
            }
        }
        yield break;
    }

    
    
    
    
    
    
    
    
    
    private IEnumerator GetConeAreaGrids(GridHelper startGrid, Vector2Int targetDirection, int radius, HashSet<GridHelper> grids, bool includeStartGrid)
    {
        Vector2Int dir = new Vector2Int(-1, 0); 
        if (targetDirection == new Vector2Int(0, 1))
        {
            dir = new Vector2Int(-1, 0);
        }
        else if (targetDirection == new Vector2Int(-1, 1))
        {
            dir = new Vector2Int(0, -1);
        }
        else if (targetDirection == new Vector2Int(-1, 0))
        {
            dir = new Vector2Int(1, -1);
        }
        else if (targetDirection == new Vector2Int(0, -1))
        {
            dir = new Vector2Int(1, 0);
        }
        else if (targetDirection == new Vector2Int(1, -1))
        {
            dir = new Vector2Int(0, 1);
        }
        else if (targetDirection == new Vector2Int(1, 0))
        {
            dir = new Vector2Int(-1, 1);
        }
        else
        {
            yield break;
        }

        Queue<Vector2Int> openSet = new Queue<Vector2Int>();
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        Vector2Int startPos = new Vector2Int(startGrid.info.q, startGrid.info.r);
        openSet.Enqueue(startPos);

        int nodesProcessedThisFrame = 0;
        
        int currentRadius = 0;
        while (currentRadius <= radius)
        {
            Vector2Int current = openSet.Dequeue();
            closedSet.Add(current);
            openSet.Enqueue(current + targetDirection);

            
            for (int i = 0; i < currentRadius; i++)
            {
                Vector2Int oneRowGrid = current + dir * (i + 1); 
                if (closedSet.Contains(oneRowGrid)) 
                {
                    continue;
                }
                closedSet.Add(oneRowGrid);
            }
            nodesProcessedThisFrame++;
            if (nodesProcessedThisFrame >= maxNodesProcessedPerFrame)
            {
                yield return null; 
                nodesProcessedThisFrame = 0;
            }

            currentRadius++;
        }
        
        if (!includeStartGrid)
        {
            closedSet.Remove(startPos);
        }
        
        foreach (Vector3Int pos in closedSet)
        {
            GridHelper grid = GridGroup.Instance.SearchGrid(pos.x, pos.y, 0);
            if (grid != null && !grids.Contains(grid))
            {
                grids.Add(grid); 
            }
        }

        yield break;
    }

    
    
    
    
    
    
    
    
    
    
    private IEnumerator GetLineAreaGrids(GridHelper startGrid, Vector2Int targetDirection, int length, int width, HashSet<GridHelper> grids, bool includeStartGrid)
    {
        Vector2Int dir = new Vector2Int(-1, 0); 
        if (targetDirection == new Vector2Int(0, 1))
        {
            dir = new Vector2Int(-1, 0);
        }
        else if (targetDirection == new Vector2Int(-1, 1))
        {
            dir = new Vector2Int(0, -1);
        }
        else if (targetDirection == new Vector2Int(-1, 0))
        {
            dir = new Vector2Int(1, -1);
        }
        else if (targetDirection == new Vector2Int(0, -1))
        {
            dir = new Vector2Int(1, 0);
        }
        else if (targetDirection == new Vector2Int(1, -1))
        {
            dir = new Vector2Int(0, 1);
        }
        else if (targetDirection == new Vector2Int(1, 0))
        {
            dir = new Vector2Int(-1, 1);
        }
        else
        {
            yield break;
        }

        Queue<Vector2Int> openSet = new Queue<Vector2Int>();
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        Vector2Int startPos = new Vector2Int(startGrid.info.q, startGrid.info.r);
        openSet.Enqueue(startPos);

        int nodesProcessedThisFrame = 0;
        
        int currentLength = 0;
        while (currentLength <= length)
        {
            Vector2Int current = openSet.Dequeue();
            closedSet.Add(current);
            openSet.Enqueue(current + targetDirection);

            
            for (int i = 1; i < width; i++)
            {
                int index = Mathf.CeilToInt(i / 2.0f);
                index *= (i % 2 == 1) ? 1 : -1;
                Vector2Int oneRowGrid = current + dir * index; 
                if (closedSet.Contains(oneRowGrid)) 
                {
                    continue;
                }
                closedSet.Add(oneRowGrid);
            }
            nodesProcessedThisFrame++;
            if (nodesProcessedThisFrame >= maxNodesProcessedPerFrame)
            {
                yield return null; 
                nodesProcessedThisFrame = 0;
            }

            currentLength++;
        }
        
        if (!includeStartGrid)
        {
            closedSet.Remove(startPos);
            for (int i = 0; i < width; i++)
            {
                Vector2Int startRowGrid = startPos + dir * (i + 1); 
                startRowGrid *= ((i % 2 == 1) ? -1 : 1);
                if (closedSet.Contains(startRowGrid)) 
                {
                    closedSet.Remove(startRowGrid);
                }
            }
        }
        
        foreach (Vector3Int pos in closedSet)
        {
            GridHelper grid = GridGroup.Instance.SearchGrid(pos.x, pos.y, 0);
            if (grid != null && !grids.Contains(grid))
            {
                grids.Add(grid); 
            }
        }

        yield break;
    }

    
    
    
    
    
    
    private Vector2Int GetTargetDirection(GridHelper startGrid, GridHelper targetGrid)
    {
        
        if (targetGrid == startGrid)
        {
            return new Vector2Int(0, 1);
        }

        if (targetGrid.info.q <= startGrid.info.q && targetGrid.info.r > startGrid.info.r && targetGrid.info.s < startGrid.info.s)
        {
            return new Vector2Int(0, 1);
        }
        else if (targetGrid.info.q < startGrid.info.q && targetGrid.info.r > startGrid.info.r && targetGrid.info.s >= startGrid.info.s)
        {
            return new Vector2Int(-1, 1);
        }
        else if (targetGrid.info.q < startGrid.info.q && targetGrid.info.r <= startGrid.info.r && targetGrid.info.s > startGrid.info.s)
        {
            return new Vector2Int(-1, 0);
        }
        else if (targetGrid.info.q >= startGrid.info.q && targetGrid.info.r < startGrid.info.r && targetGrid.info.s > startGrid.info.s)
        {
            return new Vector2Int(0, -1);
        }
        else if (targetGrid.info.q > startGrid.info.q && targetGrid.info.r < startGrid.info.r && targetGrid.info.s <= startGrid.info.s)
        {
            return new Vector2Int(1, -1);
        }
        else if (targetGrid.info.q > startGrid.info.q && targetGrid.info.r >= startGrid.info.r && targetGrid.info.s < startGrid.info.s)
        {
            return new Vector2Int(1, 0);
        }

        return new Vector2Int(0, 1);
    }

    
    
    
    
    
    
    
    private IEnumerator InitializeSummonedUnitsGrids(Player summoner, SummonSkillData skill, GridHelper targetGrid, HashSet<GridHelper> summonedUnitGrids)
    {
        if (skill.summonedUnitCount == 0)
        {
            yield break;
        }
        
        else if (skill.summonedUnitCount == 1)
        {
            
            TryAddSummonedUnitGrid(summoner, targetGrid, summonedUnitGrids);
            
            if (summonedUnitGrids.Count < 1)
            {
                yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
            }
        }
        
        else if (skill.summonedUnitCount == 2)
        {
            
            GridHelper grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 2, targetGrid.info.r, targetGrid.info.heightOrder);
            if(grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 2, targetGrid.info.r, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }

            if (summonedUnitGrids.Count < 2)
            {
                yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
            }
        }
        
        else if (skill.summonedUnitCount == 3)
        {
            
            TryAddSummonedUnitGrid(summoner, targetGrid, summonedUnitGrids);
            GridHelper grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 1, targetGrid.info.r, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 1, targetGrid.info.r, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }

            if (summonedUnitGrids.Count < 3)
            {
                yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
            }
        }
        
        else if (skill.summonedUnitCount == 4)
        {
            
            GridHelper grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 1, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 1, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }

            if (summonedUnitGrids.Count < 4)
            {
                Debug.Log($"summonedUnitGrids.Count == {summonedUnitGrids.Count}");
                yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
            }
        }
        
        else if (skill.summonedUnitCount == 5)
        {
            
            TryAddSummonedUnitGrid(summoner, targetGrid, summonedUnitGrids);
            GridHelper grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 1, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 1, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }

            if (summonedUnitGrids.Count < 5)
            {
                yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
            }
        }
        
        else if (skill.summonedUnitCount == 6)
        {
            
            GridHelper grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 1, targetGrid.info.r, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 1, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 1, targetGrid.info.r, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 1, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }

            if (summonedUnitGrids.Count < 6)
            {
                yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
            }
        }
        
        else if (skill.summonedUnitCount == 7)
        {
            
            TryAddSummonedUnitGrid(summoner, targetGrid, summonedUnitGrids);
            GridHelper grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 1, targetGrid.info.r, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q - 1, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r + 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 1, targetGrid.info.r, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q + 1, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }
            grid = GridGroup.Instance.SearchGrid(targetGrid.info.q, targetGrid.info.r - 1, targetGrid.info.heightOrder);
            if (grid != null)
            {
                TryAddSummonedUnitGrid(summoner, grid, summonedUnitGrids);
            }

            if (summonedUnitGrids.Count < 7)
            {
                yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
            }
        }
        
        else
        {
            
            yield return FillSummonedUnitGrids(summoner, skill.summonedUnitCount, targetGrid, summonedUnitGrids);
        }
    }

    
    
    
    
    
    
    
    
    private IEnumerator FillSummonedUnitGrids(Player summoner, int summonUnitCount, GridHelper targetGrid, HashSet<GridHelper> summonedUnitGrids)
    {
        Queue<GridHelper> openSet = new Queue<GridHelper>();
        openSet.Enqueue(targetGrid);

        int nodesProcessedThisFrame = 0;
        while (openSet.Count > 0 && summonedUnitGrids.Count < summonUnitCount)
        {
            GridHelper current = openSet.Dequeue();
            TryAddSummonedUnitGrid(summoner, current, summonedUnitGrids);

            foreach (GridHelper neighbor in current.neighborGrids)
            {
                if (neighbor == null || summonedUnitGrids.Contains(neighbor)) 
                {
                    continue;
                }
                openSet.Enqueue(neighbor);
            }

            nodesProcessedThisFrame++;
            if (nodesProcessedThisFrame >= maxNodesProcessedPerFrame)
            {
                yield return null; 
                nodesProcessedThisFrame = 0;
            }
            
            if (nodesProcessedThisFrame > 200)
            {
                yield break;
            }
        }
        yield break;
    }

    
    
    
    
    
    private void TryAddSummonedUnitGrid(Player summoner, GridHelper grid, HashSet<GridHelper> summonedUnitGrids)
    {
        
        if (summonedUnitGrids.Contains(grid))
        {
            return;
        }

        
        if (summoner.isTurn)
        {
            if (TurnManager.Instance.playerGrids.ContainsKey(grid) || TurnManager.Instance.enemyGrids.ContainsKey(grid))
            {
                return;
            }
            summonedUnitGrids.Add(grid);
        }
        
        else
        {
            RaycastHit hit;
            
            if (Physics.Raycast(grid.transform.position + Vector3.up * 50, Vector3.down, out hit, 100, LayerMask.GetMask("Character", "Model")))
            {
                return;
            }
            summonedUnitGrids.Add(grid);
        }
    }


    
    
    
    
    
    
    
    private IEnumerator GetSkillMaxDistanceAreaGrids(Player character, SkillBaseData skill, HashSet<GridHelper> grids)
    {
        int radius = 1;
        if (skill is EffectApplicationSkillData)
        {
            radius = (skill as EffectApplicationSkillData).effectArea.maxDistance;
        }
        else if (skill is SummonSkillData)
        {
            radius = (skill as SummonSkillData).summonArea.maxDistance;
        }
        yield return GetCircleAreaGrids(character.nowGrid, radius, grids, true);
    }

    
    
    
    
    
    
    
    
    private IEnumerator GetSkillEffectsAreaGrids(Player character, SkillBaseData skill, GridHelper targetGrid, HashSet<GridHelper> grids)
    {
        if (skill is EffectApplicationSkillData)
        {
            yield return GetEffectApplicationSkillAreaGrids(character, skill as EffectApplicationSkillData, targetGrid, grids);
        }
        else if (skill is SummonSkillData)
        {
            yield return GetSummonSkillAreaGrids(character, skill as SummonSkillData, targetGrid, grids);
        }
    }

    
    
    
    
    
    
    
    
    private IEnumerator GetEffectApplicationSkillAreaGrids(Player character, EffectApplicationSkillData skill, GridHelper targetGrid, HashSet<GridHelper> grids)
    {
        
        if (skill.effectArea.targetingPattern == EffectTargetingPattern.SingleTarget)
        {
            if (!grids.Contains(targetGrid))
            {
                grids.Add(targetGrid);
            }
        }
        
        else if (skill.effectArea.targetingPattern == EffectTargetingPattern.CircleAOE)
        {
            
            if (skill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered)
            {
                yield return GetCircleAreaGrids(targetGrid, skill.effectArea.radius, grids, true);
            }
            
            else
            {
                yield return GetCircleAreaGrids(character.nowGrid, skill.effectArea.radius, grids, true);
            }
        }
        
        else if (skill.effectArea.targetingPattern == EffectTargetingPattern.ConeAOE)
        {
            
            if (skill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered)
            {
                yield return GetConeAreaGrids(targetGrid, GetTargetDirection(character.nowGrid, targetGrid), skill.effectArea.radius, grids, true);
            }
            
            else
            {
                yield return GetConeAreaGrids(character.nowGrid, GetTargetDirection(character.nowGrid, targetGrid), skill.effectArea.radius, grids, false);
            }
        }
        
        else if (skill.effectArea.targetingPattern == EffectTargetingPattern.LineAOE)
        {
            
            if (skill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered)
            {
                yield return GetLineAreaGrids(targetGrid, GetTargetDirection(character.nowGrid, targetGrid), skill.effectArea.radius, skill.effectArea.width, grids, true);
            }
            
            else
            {
                yield return GetLineAreaGrids(character.nowGrid, GetTargetDirection(character.nowGrid, targetGrid), skill.effectArea.radius, skill.effectArea.width, grids, false);
            }
        }

        yield break;
    }

    
    
    
    
    
    
    
    
    private IEnumerator GetSummonSkillAreaGrids(Player character, SummonSkillData skill, GridHelper targetGrid, HashSet<GridHelper> grids)
    {
        
        if (skill.summonArea.effectAnchor == EffectAnchorMode.selectableCentered)
        {
            yield return GetCircleAreaGrids(targetGrid, skill.summonArea.radius, grids, true);
        }
        
        else
        {
            yield return GetCircleAreaGrids(character.nowGrid, skill.summonArea.radius, grids, true);
        }
    }

    
    
    
    
    
    
    private IEnumerator DrawEdgeGrids(HashSet<GridHelper> grids, List<LineRenderer> lineRenderers)
    {
        if (skillMaxDistanceMaterial == null || skillTargetMaterial == null) 
        {
            yield break;
        }
        
        foreach (LineRenderer lr in lineRenderers)
        {
            lr.material = outlineMaterial;
            LineRendererPool.Instance.ReturnLineRenderer(lr);
        }
        lineRenderers.Clear();

        int nodesProcessedThisFrame = 0;
        
        foreach (GridHelper grid in grids)
        {
            GridInfo info = grid.info;
            
            for (int i = 0; i < 6; i++)
            {
                
                if (!grids.Contains(grid.neighborGrids[i]))
                {
                    int next = (i + 1) % 6;
                    LineRenderer lr = LineRendererPool.Instance.GetLineRenderer();
                    lr.material = lineRenderers == maxDistanceEdgeGridsLineRenderers ? skillMaxDistanceMaterial : skillTargetMaterial; 
                    lr.transform.SetParent(linesParent);
                    lr.positionCount = 2;
                    lr.SetPositions(new Vector3[]{ info.vertices[i], info.vertices[next]});
                    lineRenderers.Add(lr); 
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

    
    
    
    
    
    private IEnumerator ReturnEdgeGridsToPool(List<LineRenderer> lineRenderers)
    {
        if (outlineMaterial == null) 
        {
            yield break;
        }

        foreach (LineRenderer lr in lineRenderers)
        {
            lr.material = outlineMaterial;
            LineRendererPool.Instance.ReturnLineRenderer(lr);
        }
        lineRenderers.Clear();
        yield break;
    }

    
    
    
    
    
    
    private float GetDistance(GridHelper start, GridHelper end)
    {
        int dq = Mathf.Abs(start.info.q - end.info.q);
        int dr = Mathf.Abs(start.info.r - end.info.r);
        int ds = Mathf.Abs(start.info.s - end.info.s);
        return (dq + dr + ds) / 2.0f;
    }



    #region CharacterAI
    
    
    
    
    
    
    
    public IEnumerator ApplyCharacterAISkillEffects(Player character, Player target, SkillBaseData skill)
    {
        
        if (skill is EffectApplicationSkillData)
        {
            EffectApplicationSkillData effectApplicationSkill = skill as EffectApplicationSkillData;
            
            if (effectApplicationSkill.effectArea.effectAnchor == EffectAnchorMode.selfCentered && GetDistance(character.nowGrid, target.nowGrid) > effectApplicationSkill.effectArea.radius)
            {
                CoroutineManager.Instance.AddTask(character.pathfinder.FindAttackPath(character.nowGrid, target.nowGrid, effectApplicationSkill.effectArea.radius), character.info.name);
                CoroutineManager.Instance.AddTask(character.pathfinder.CharacterMoveInTurn(character.info.runSpeed, character.info.rotateSpeed, 1), character.info.name);

                
                
            }
            
            else if (effectApplicationSkill.effectArea.effectAnchor == EffectAnchorMode.selectableCentered && GetDistance(character.nowGrid, target.nowGrid) > effectApplicationSkill.effectArea.maxDistance)
            {
                CoroutineManager.Instance.AddTask(character.pathfinder.FindAttackPath(character.nowGrid, target.nowGrid, effectApplicationSkill.effectArea.maxDistance), character.info.name);
                CoroutineManager.Instance.AddTask(character.pathfinder.CharacterMoveInTurn(character.info.runSpeed, character.info.rotateSpeed, 1), character.info.name);

                
                
            }
            
            if (character.info.actionPoint < effectApplicationSkill.actionPointTakes)
            {
                yield break;
            }
            
            if (effectApplicationSkill.effectArea.targetingPattern == EffectTargetingPattern.SingleTarget)
            {
                yield return ApplyEffectApplicationSkillEffects(character, effectApplicationSkill, target);
            }
            
            else
            {
                yield return ApplyEffectApplicationSkillEffects(character, effectApplicationSkill, target.nowGrid);
            }
        }
        
        else if (skill is SummonSkillData)
        {
            SummonSkillData summonSkill = skill as SummonSkillData;
            
            if (summonSkill.summonArea.effectAnchor == EffectAnchorMode.selfCentered)
            {
                yield return ApplySummonSkillEffects(character, summonSkill, character.nowGrid);
            }
            
            else if (summonSkill.summonArea.effectAnchor == EffectAnchorMode.selectableCentered)
            {
                GridHelper targetGrid = null; 
                float minDistance = float.MaxValue; 
                HashSet<GridHelper> maxDistanceGrids = new HashSet<GridHelper>();
                yield return GetSkillMaxDistanceAreaGrids(character, skill, maxDistanceGrids);
                
                foreach (GridHelper grid in maxDistanceGrids)
                {
                    float distance = GetDistance(grid, target.nowGrid);
                    if (distance < minDistance)
                    {
                        targetGrid = grid;
                        minDistance = distance;
                    }
                    yield return null;
                }
                
                if(targetGrid == null)
                {
                    yield break;
                }
                
                yield return ApplySummonSkillEffects(character, summonSkill, targetGrid);
            }
        }
    }
    #endregion



    #region SkillBarUI
    
    
    
    
    
    private void UpdateSkillInfoAfterUseSkill(Player character, SkillBaseData skill)
    {
        skill.remainingTurns = skill.cooldownTurns;
        
        if (character.CompareTag("Player"))
        {
            UISkillBarManager.Instance.UpdateSkillBarUI(skill);
        }
        
        if (!character.isTurn)
        {
            CoroutineManager.Instance.AddTask(ResumeSkillAfterCooldownTurnsDalay(character, skill), character.info.name + skill.skillName);
            CoroutineManager.Instance.StartGroup(character.info.name + skill.skillName);
        }
    }

    
    
    
    
    public void UpdateSkillInfoAfterFinishTurn(Player character)
    {
        foreach (SkillBaseData skill in character.characterSkills)
        {
            
            if (skill.remainingTurns > 0)
            {
                skill.remainingTurns--; 

                
                if (character.CompareTag("Player"))
                {
                    UISkillBarManager.Instance.UpdateSkillBarUI(skill);
                }
            }
        }
    }

    
    
    
    
    public void UpdateSkillBarUIAfterEndTurn(Player character)
    {
        foreach (SkillBaseData skill in character.characterSkills)
        {
            
            if (skill.remainingTurns > 0)
            {
                CoroutineManager.Instance.AddTask(ResumeSkillAfterCooldownTurnsDalay(character, skill), character.info.name + skill.skillName);
                CoroutineManager.Instance.StartGroup(character.info.name + skill.skillName);
            }
        }
    }

    
    
    
    
    public void UpdateSkillBarUIAfterStartTurn(Player character)
    {
        foreach (SkillBaseData skill in character.characterSkills)
        {
            
            if (skill.remainingTurns > 0)
            {
                CoroutineManager.Instance.StopGroup(character.info.name + skill.skillName);
            }
        }
    }

    
    
    
    
    
    public IEnumerator ResumeSkillAfterCooldownTurnsDalay(Player character, SkillBaseData skill)
    {
        while (skill.remainingTurns > 0)
        {
            yield return oneTurnTime; 

            skill.remainingTurns--; 

            
            if (character.CompareTag("Player"))
            {
                UISkillBarManager.Instance.UpdateSkillBarUI(skill);
            }
        }
    }
    #endregion
}

