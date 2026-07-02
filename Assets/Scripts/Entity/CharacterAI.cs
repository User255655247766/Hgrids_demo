using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterAI : MonoBehaviour
{
    public List<Vector3Int> patrolPath = new List<Vector3Int>(); 
    private List<GridHelper> patrolPathGrids = new List<GridHelper>();

    public float checkInterval = 2.0f; 
    private WaitForSeconds waitForCheck;
    public float idleTime = 3.0f; 
    private WaitForSeconds waitForIdle;

    public float checkRadius = 10.0f; 

    public float proximityWeight = 0.2f; 
    public float groupDensityWeight = 0.3f; 
    public float threatWeight = 0.25f; 
    public float aromrPenaltyWeight = 0.25f; 

    public Player character;
    public AstarPathManager pathfinder;
    public Animator animator;

    
    private class AITarget : IComparable<AITarget>
    {
        public Player character; 
        public float targetValue; 

        public AITarget(Player character, float targetWeight)
        {
            this.character = character;
            this.targetValue = targetWeight;
        }

        public int CompareTo(AITarget other)
        {
            return targetValue.CompareTo(other.targetValue);
        }
    }

    
    void Start()
    {
        if(character == null)
        {
            character = gameObject.GetComponent<Player>();
        }
        if(pathfinder == null)
        {
            pathfinder = gameObject.GetComponent<AstarPathManager>();
        }
        if(animator == null)
        {
            animator = gameObject.GetComponent<Animator>();
        }

        waitForCheck = new WaitForSeconds(checkInterval);
        waitForIdle = new WaitForSeconds(idleTime);
        if (!character.isTurn && character.info.hp > 0) 
        {
            if(patrolPath.Count > 1)
            {
                CoroutineManager.Instance.AddTask(InitializePatrolPath(), character.info.name + "_Patrol");
                CoroutineManager.Instance.AddTask(Patrol(), character.info.name + "_Patrol");
                CoroutineManager.Instance.StartGroup(character.info.name + "_Patrol");
            }
            CoroutineManager.Instance.AddTask(CheckForPlayer(), character.info.name + "_Check");
            CoroutineManager.Instance.StartGroup(character.info.name + "_Check");
        }
    }

    
    void Update()
    {
        
    }

    
    
    
    
    private IEnumerator InitializePatrolPath()
    {
        yield return new WaitWhile(() => GridGroup.Instance == null || !GridGroup.Instance.isInit || !character.isInit);
        foreach(Vector3Int pos in patrolPath)
        {
            print(pos);
            GridHelper grid = GridGroup.Instance.SearchGrid(pos.x, pos.y, pos.z);
            if (grid != null)
            {
                patrolPathGrids.Add(grid);
            }
            yield return null;
        }
        yield break;
    }

    
    
    
    
    private IEnumerator Patrol()
    {
        while (!character.isTurn && character.info.hp > 0) 
        {
            for(int i = 0; i < patrolPathGrids.Count; i++)
            {
                Debug.Log($"{character.info.name} move");
                character.MoveTo(patrolPathGrids[i], null);
                yield return new WaitWhile(() => CoroutineManager.Instance.TaskInGroupIsEmpty(character.info.name));
                yield return new WaitUntil(() => CoroutineManager.Instance.TaskInGroupIsEmpty(character.info.name));
                yield return waitForIdle;
                if (i == patrolPathGrids.Count - 1)
                {
                    i = -1;
                }
                if (character.isTurn) 
                {
                    yield break;
                }
            }
        }
        yield break;
    }

    
    
    
    
    private IEnumerator CheckForPlayer()
    {
        yield return waitForCheck;
        
        if (character.isTurn || this.tag == "Player")
        {
            yield break;
        }

        List<Player> nearPlayer = new List<Player>();
        while(!character.isTurn && character.info.hp > 0) 
        {
            Collider[] colliders = Physics.OverlapSphere(this.transform.position, checkRadius, LayerMask.GetMask("Character", "Model"));
            foreach (Collider collider in colliders)
            {
                Player participant = collider.GetComponent<Player>();
                if(participant != null && !participant.isTurn && participant.tag != this.tag)
                {
                    nearPlayer.Add(participant);
                }
            }

            if(nearPlayer.Count > 0)
            {
                nearPlayer.Add(character);
                TurnManager.Instance.StartTurn(nearPlayer, false);
                yield break;
            }

            yield return waitForCheck;
        }

        yield break;
    }

    
    
    
    
    public IEnumerator HandleAIBehavior()
    {
        yield return new WaitUntil(() => character.isInit); 

        Debug.Log("HandleAIBehavior");
        
        while (TurnManager.Instance.CheckCombat() && character.info.actionPoint > 0 && character.info.hp > 0)
        {
            Player target = null; 
            SkillBaseData skill = null; 
            List<SkillBaseData> characterSkills = character.characterSkills; 
            
            if (character.info.hp <= (character.info.maxHp / 3) && characterSkills.Count > 0 && characterSkills[characterSkills.Count - 1].remainingTurns == 0 
                && characterSkills[characterSkills.Count - 1].actionPointTakes <= character.info.actionPoint)
            {
                skill = characterSkills[characterSkills.Count - 1];
            }
            if (skill == null)
            {
                
                for (int i = 0; i < characterSkills.Count - 1; i++)
                {
                    if (characterSkills[i].remainingTurns == 0 && characterSkills[i].actionPointTakes <= character.info.actionPoint)
                    {
                        skill = characterSkills[i];
                        break;
                    }
                }
            }
            
            if (skill != null && skill is EffectApplicationSkillData && (skill as EffectApplicationSkillData).effectArea.affectOppositeCamp)
            {
                
                if (character.CompareTag("Player"))
                {
                    yield return GetAIBehaviorTargetCharater(TurnManager.Instance.enemyGrids.Values.ToList(), (result) => { target = result; });
                }
                
                else if (character.CompareTag("Enemy"))
                {
                    yield return GetAIBehaviorTargetCharater(TurnManager.Instance.playerGrids.Values.ToList(), (result) => { target = result; });
                }
                
                if (target != null)
                {
                    yield return SkillManager.Instance.ApplyCharacterAISkillEffects(character, target, skill);
                    
                }
            }
            
            else if (skill != null && skill is EffectApplicationSkillData && (skill as EffectApplicationSkillData).effectArea.affectSelfCamp)
            {
                
                if (character.CompareTag("Player"))
                {
                    yield return GetAIBehaviorTargetCharater(TurnManager.Instance.playerGrids.Values.ToList(), (result) => { target = result; });
                }
                
                else if (character.CompareTag("Enemy"))
                {
                    yield return GetAIBehaviorTargetCharater(TurnManager.Instance.enemyGrids.Values.ToList(), (result) => { target = result; });
                }
                if (target != null)
                {
                    yield return SkillManager.Instance.ApplyCharacterAISkillEffects(character, target, skill);
                }
            }
            
            else if (skill != null && skill is EffectApplicationSkillData && (skill as EffectApplicationSkillData).effectArea.affectSelf)
            {
                
                target = character;
                yield return SkillManager.Instance.ApplyCharacterAISkillEffects(character, target, skill);
            }
            
            else if (skill != null && skill is SummonSkillData)
            {
                
                if ((skill as SummonSkillData).summonArea.effectAnchor == EffectAnchorMode.selectableCentered)
                {
                    
                    if (character.CompareTag("Player"))
                    {
                        yield return GetAIBehaviorTargetCharater(TurnManager.Instance.enemyGrids.Values.ToList(), (result) => { target = result; });
                    }
                    
                    else if (character.CompareTag("Enemy"))
                    {
                        yield return GetAIBehaviorTargetCharater(TurnManager.Instance.playerGrids.Values.ToList(), (result) => { target = result; });
                    }
                }
                
                else if ((skill as SummonSkillData).summonArea.effectAnchor == EffectAnchorMode.selfCentered)
                {
                    target = character;
                }
                if (target != null)
                {
                    yield return SkillManager.Instance.ApplyCharacterAISkillEffects(character, target, skill);
                    
                }
            }
            
            else if (skill == null)
            {
                float apTakePerGrid = 1.0f / character.info.runSpeed; 
                
                if (character.info.actionPoint >= apTakePerGrid)
                {
                    
                    if (character.CompareTag("Player"))
                    {
                        yield return GetAIBehaviorTargetCharater(TurnManager.Instance.enemyGrids.Values.ToList(), (result) => { target = result; });
                    }
                    
                    else if (character.CompareTag("Enemy"))
                    {
                        yield return GetAIBehaviorTargetCharater(TurnManager.Instance.playerGrids.Values.ToList(), (result) => { target = result; });
                    }
                    if (target != null)
                    {
                        
                        if (GetDistance(character.nowGrid, target.nowGrid) > character.info.attackDistance)
                        {
                            CoroutineManager.Instance.AddTask(character.pathfinder.FindAttackPath(character.nowGrid, target.nowGrid, character.info.attackDistance), character.info.name);
                            CoroutineManager.Instance.AddTask(character.pathfinder.CharacterMoveInTurn(character.info.runSpeed, character.info.rotateSpeed, 1), character.info.name);

                            
                            
                        }
                        
                        if (character.info.actionPoint < 2)
                        {
                            yield break;
                        }
                        
                        CoroutineManager.Instance.AddTask(character.Attack(target), character.info.name);
                    }
                }
                
                else
                {
                    yield break;
                }
            }

            
            if (target == null)
            {
                Debug.Log("target null");
                yield break;
            }
            
            else
            {
                CoroutineManager.Instance.StartGroup(character.info.name);
                yield return new WaitUntil(() => CoroutineManager.Instance.TaskInGroupIsEmpty(character.info.name)); 
            }

             yield return null;
        }
    }

    
    
    
    
    
    
    private IEnumerator GetAIBehaviorTargetCharater(List<Player> camp, Action<Player> onTargetFound) 
    {
        MinHeap<AITarget> targets = new MinHeap<AITarget>(); 
        foreach (Player character in camp)
        {
            if(character.info.hp > 0)
            {
                targets.Enqueue(new AITarget(character, GetAITargetValue(character, camp)));
                yield return null;
            }
        }
        Player foundTarget = targets.count > 0 ? targets.Dequeue().character : null;
        onTargetFound?.Invoke(foundTarget); 
    }

    
    
    
    
    
    
    private float GetAITargetValue(Player enemy, List<Player> enemyCamp)
    {
        float proximityValue = GetDistance(enemy.nowGrid, character.nowGrid);
        float groupDensityValue = 0.0f;
        foreach (Player otherEnemy in enemyCamp)
        {
            if (otherEnemy != enemy)
            {
                groupDensityValue += GetDistance(enemy.nowGrid, otherEnemy.nowGrid);
            }
        }
        groupDensityValue /= (enemyCamp.Count - 1);
        float threatValue = enemy.info.damageDiceCount * enemy.info.damageDiceCount * -1.0f;
        float armorPenaltyValue = enemy.info.armorClass;
        return proximityValue * proximityWeight + groupDensityValue * groupDensityWeight + threatValue * threatWeight + armorPenaltyValue * aromrPenaltyWeight;
    }

    
    
    
    
    
    
    private float GetDistance(GridHelper start, GridHelper end)
    {
        int dq = Mathf.Abs(start.info.q - end.info.q);
        int dr = Mathf.Abs(start.info.r - end.info.r);
        int ds = Mathf.Abs(start.info.s - end.info.s);
        return (dq + dr + ds) / 2.0f;
    }
}

