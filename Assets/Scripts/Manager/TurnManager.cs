using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;




public class TurnManager : MonoBehaviour
{
    private static TurnManager instance;
    public static TurnManager Instance => instance;

    public List<Player> participants = new List<Player>(); 
    public List<Player> nextTurnParticipants = new List<Player>(); 
    public Dictionary<GridHelper, Player> playerGrids = new Dictionary<GridHelper, Player>(); 
    public Dictionary<GridHelper, Player> enemyGrids = new Dictionary<GridHelper, Player>(); 

    public float triggerRadius = 15.0f; 
    public bool endPlayerTurn = false; 
    public bool delayPlayerTurn = false; 

    public int CurrentRound { get; private set; } = 0; 

    public Player nowPlayer; 
    
    private List<Player> triggers = new List<Player>(); 
    private bool isManualTurnStart = false; 
    private WaitForSeconds waitHalfSecond = new WaitForSeconds(0.25f); 
    private bool isMouseOverGrid = false; 
    private bool isMouseOverCharacter = false; 
    private bool participantRemoved = false; 
    private float apTakes; 

    private bool isInTurn = false; 

    private void Awake() => instance = this;


    public void StartTurn(List<Player> triggers, bool isManualTurnStart = false)
    {
        isInTurn = true;
        this.isManualTurnStart = isManualTurnStart;

        this.triggers = triggers.ToList();

        InitializeParticipants(triggers); 
        GroupManager.Instance.InitialiazePartyWhenStartTurn(); 
        CurrentRound = 0; 
        foreach(Player participant in participants)
        {
            participant.isTurn = true;

            CoroutineManager.Instance.StopGroup(participant.info.name); 

            CoroutineManager.Instance.AddTask(participant.pathfinder.CorrectCharacterPositionInTurn(triggers), participant.info.name);
            CoroutineManager.Instance.BindCallback(participant.info.name, () =>
            {
                participant.animator.SetBool("combat", true); 
            });
            CoroutineManager.Instance.StartGroup(participant.info.name);
            
            
            

            participant.info.actionPoint = 0; 

            
            participant.nowGrid.info.dynamicLimit = true;
            participant.nowGrid.info.walkable = false;

            
            if (participant.CompareTag("Player"))
            {
                playerGrids.TryAdd(participant.nowGrid, participant);
            }
            else if (participant.CompareTag("Enemy"))
            {
                enemyGrids.TryAdd(participant.nowGrid, participant);
            }

            
            //BuffManager.Instance.UpdateBuffAfterStartTurn(participant);
            
            SkillManager.Instance.UpdateSkillBarUIAfterStartTurn(participant);
        }

        
        UITurn.Instance.InitializeTurnUI();
        if (!isManualTurnStart)
        {
            UITurn.Instance.ShowTurnStartTip(); 
        }
        
        

        StartCoroutine(RoundLoop()); 
    }

    
    
    
    public void EndTurn()
    {
        if (!isManualTurnStart && CheckCombat()) 
        {
            return;
        }
        
        StartCoroutine(EndTurnCoroutine());
    }

    
    
    
    
    private IEnumerator EndTurnCoroutine()
    {
        yield return new WaitWhile(() => UIParty.Instance.relayouting); 

        isInTurn = false;

        triggers.Clear();

        foreach (Player participant in participants)
        {
            participant.isTurn = false;

            participant.animator.SetBool("combat", false); 

            participant.nowGrid.info.dynamicLimit = false;
            participant.nowGrid.info.walkable = true;

            if (participant.CompareTag("Player"))
            {
                
                yield return new WaitUntil(() => CoroutineManager.Instance.TaskInGroupIsEmpty(participant.info.name + "_pathfinding"));
                StartCoroutine(participant.pathfinder.ReturnGridsToPool());
            }

            
            
            SkillManager.Instance.UpdateSkillBarUIAfterEndTurn(participant);
        }

        GroupManager.Instance.InitialiazePartyWhenEndTurn();

        nowPlayer = null;
        playerGrids.Clear();
        enemyGrids.Clear();

        participants.Clear();
        nextTurnParticipants.Clear();

        
        UITurn.Instance.UpdateWhenEndTurn();
        
        


    }

    
    
    
    
    private void InitializeParticipants(List<Player> triggers)
    {
        foreach(Player trigger in triggers)
        {
            if (trigger != null && !participants.Contains(trigger))
            {
                participants.Add(trigger);
                nextTurnParticipants.Add(trigger);
            }
            
            Collider[] colliders = Physics.OverlapSphere(trigger.transform.position, triggerRadius, LayerMask.GetMask("Character", "Model"));
            foreach(Collider collider in colliders)
            {
                Player participant = collider.GetComponent<Player>();
                if(participant != null && !participants.Contains(participant))
                {
                    participants.Add(participant);
                    nextTurnParticipants.Add(participant);
                }
            }
            
            participants.Sort(new CharacterInitComparer());
            nextTurnParticipants.Sort(new CharacterInitComparer());
        }
    }

    
    
    
    
    public IEnumerator ResortTurnParticipants()
    {
        nextTurnParticipants.Sort(new CharacterInitComparer());
        yield return UITurn.Instance.ResortNextTurnParticipantsPortraits();
    }

    
    
    
    
    private void SortParticipantsByInitiative(List<Player> participants)
    {
        participants = participants.OrderByDescending(p => p.info.initiative).ToList();
    }

    
    
    
    
    private IEnumerator RoundLoop()
    {
        while (CheckCombat()) 
        {
            CurrentRound++; 

            for (int i = 0; i < participants.Count; i++)
            {

                nowPlayer = participants[i];

                if (nowPlayer.info.hp <= 0) 
                {
                    continue;
                }

                nowPlayer.info.actionPoint = Mathf.Min(nowPlayer.info.actionPoint + 4, 6); 
                Debug.Log($"{nowPlayer.info.name} actionPoint {nowPlayer.info.actionPoint}");

                
                if (!nowPlayer.isAI)
                {
                    UITurn.Instance.UpdateActionBall(nowPlayer.info.actionPoint, 0);
                    UITurn.Instance.ShowTurnPlayerPanel(); 
                    yield return HandlePlayerTurn(nowPlayer); 
                }
                
                else
                {
                    UITurn.Instance.HideTurnPlayerPanel(); 
                    yield return HandleAITurn(nowPlayer); 
                }

                nowPlayer.info.actionPoint = Mathf.Max(Mathf.Floor(nowPlayer.info.actionPoint), 0); 
                Debug.Log($"{nowPlayer.info.name} actionPoint {nowPlayer.info.actionPoint}");

                
                if (!CheckCombat())
                {
                    break;
                }
                if (participantRemoved)
                {
                    i--; 
                    participantRemoved = false;
                }

                if (!delayPlayerTurn) 
                {
                    //BuffManager.Instance.UpdateBuffAfterFinishTurn(nowPlayer); 
                    yield return ResortTurnParticipants(); 
                    UITurn.Instance.UpdateTurnPortrait(nowPlayer); 
                    SkillManager.Instance.UpdateSkillInfoAfterFinishTurn(nowPlayer); 
                }
                else 
                {
                    delayPlayerTurn = false;
                    nowPlayer.info.actionPoint -= 4; 
                    participants.Add(nowPlayer); 
                    UITurn.Instance.UpdateTurnPortraitAfterDelay(); 
                }
            }

            participants = nextTurnParticipants.ToList();
        }
        EndTurn();
    }

    
    
    
    
    public bool CheckCombat()
    {
        bool playersAlive = participants.Any(p => p.CompareTag("Player") && p.info.hp > 0);
        bool enemiesAlive = participants.Any(p => p.CompareTag("Enemy") && p.info.hp > 0);
        
        
        return playersAlive && (enemiesAlive || isManualTurnStart) && isInTurn;
    }

    
    
    
    
    public IEnumerator AddParticipant(List<Player> newParticipants)
    {
        
        foreach (Player character in newParticipants)
        {
            nextTurnParticipants.Add(character);

            character.isTurn = true;

            CoroutineManager.Instance.StopGroup(character.info.name); 

            CoroutineManager.Instance.AddTask(character.pathfinder.CorrectCharacterPositionInTurn(triggers), character.info.name);
            CoroutineManager.Instance.BindCallback(character.info.name, () =>
            {
                character.animator.SetBool("combat", true); 
            });
            CoroutineManager.Instance.StartGroup(character.info.name);

            character.info.actionPoint = 0; 

            
            character.nowGrid.info.dynamicLimit = true;
            character.nowGrid.info.walkable = false;

            
            if (character.CompareTag("Player"))
            {
                playerGrids.Add(character.nowGrid, character);
            }
            else if (character.CompareTag("Enemy"))
            {
                enemyGrids.Add(character.nowGrid, character);
            }

            
            //BuffManager.Instance.UpdateBuffAfterStartTurn(character);
            
            SkillManager.Instance.UpdateSkillBarUIAfterStartTurn(character);
        }
        
        nextTurnParticipants.Sort(new CharacterInitComparer());
        
        yield return UITurn.Instance.ResortNextTurnParticipantsPortraits();
    }

    
    
    
    
    public void RemoveParticipant(Player participant)
    {
        
     
        nextTurnParticipants.Remove(participant);
        if (participant.CompareTag("Player"))
        {
            playerGrids.Remove(participant.nowGrid);
        }
        else if (participant.CompareTag("Enemy"))
        {
            enemyGrids.Remove(participant.nowGrid);
        }
        
        UITurn.Instance.RemoveParticipantPortrait(participant);
    }


    
    
    
    
    
    private IEnumerator HandlePlayerTurn(Player player)
    {
        
        GroupManager.Instance.SwitchLeader(player);
        
        
        while (CheckCombat() && player.info.actionPoint > 0 && player.info.hp > 0 && !endPlayerTurn && !delayPlayerTurn)
        {
            yield return HandlePlayerInput(player); 
        }
        endPlayerTurn = false;

        CoroutineManager.Instance.AddTask(player.pathfinder.ReturnGridsToPool(), player.info.name + "_pathfinding");
        CoroutineManager.Instance.StartGroup(player.info.name + "_pathfinding");
        yield return new WaitWhile(() => !CoroutineManager.Instance.TaskInGroupIsEmpty(player.info.name + "_pathfinding"));
    }

    
    

    
    
    
    
    
    private IEnumerator HandlePlayerInput(Player player)
    {
        yield return null;//等待一帧

        if (player != GroupManager.Instance.leader || player.isSkillTargeting)
        {
            StartCoroutine(player.pathfinder.ReturnGridsToPool());
            yield return new WaitUntil(() => player == GroupManager.Instance.leader && !player.isSkillTargeting); 
            //直到player是队长或者不是被技能选择的对象，协程继续
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        Player attackTarget = null;
        GridHelper targetGrid = null;
        
        if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out hit, 100, LayerMask.GetMask("Grid", "Character", "Model")) 
            && !player.isMoving && !player.isAttacking && !player.isSkillTargeting) 
        {
            
            
                attackTarget = hit.collider.GetComponent<Player>();
                targetGrid = hit.collider.GetComponent<GridHelper>();
                if (attackTarget != null && attackTarget != player && attackTarget.CompareTag("Enemy")) 
                {
                    

                    isMouseOverCharacter = true;
                    isMouseOverGrid = false;
                    CoroutineManager.Instance.AddTask(player.pathfinder.FindAttackPath(player.nowGrid, attackTarget.nowGrid, player.info.attackDistance), player.info.name + "_pathfinding");
                    CoroutineManager.Instance.AddTask(player.pathfinder.DrawPathGrids((cost) => apTakes = cost), player.info.name + "_pathfinding");
                    UITurn.Instance.UpdateActionBall(player.info.actionPoint, apTakes + 2);
                }
                else if (targetGrid != null) 
                {
                    

                    isMouseOverCharacter = false;
                    isMouseOverGrid = true;
                    CoroutineManager.Instance.AddTask(player.pathfinder.FindPath(player.nowGrid, targetGrid), player.info.name + "_pathfinding");
                    CoroutineManager.Instance.AddTask(player.pathfinder.DrawPathGrids((cost) => apTakes = cost), player.info.name + "_pathfinding");
                    UITurn.Instance.UpdateActionBall(player.info.actionPoint, apTakes);
                }
            
        }
        else 
        {
            

            isMouseOverCharacter = false;
            isMouseOverGrid = false;
            CoroutineManager.Instance.AddTask(player.pathfinder.ReturnGridsToPool(), player.info.name + "_pathfinding");
            UITurn.Instance.UpdateActionBall(player.info.actionPoint, 0);
        }

        if (!Input.GetKey(KeyCode.LeftAlt) && !EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0)) 
        {
            if (isMouseOverCharacter) 
            {
                CoroutineManager.Instance.AddTask(player.pathfinder.CharacterMoveInTurn(player.info.runSpeed, player.info.rotateSpeed, 1), player.info.name);
                CoroutineManager.Instance.AddTask(player.Attack(attackTarget), player.info.name);
            }
            else if (isMouseOverGrid) 
            {
                CoroutineManager.Instance.AddTask(player.pathfinder.CharacterMoveInTurn(player.info.runSpeed, player.info.rotateSpeed, 1), player.info.name);
            }
            CoroutineManager.Instance.StartGroup(player.info.name);
        }

        CoroutineManager.Instance.StartGroup(player.info.name + "_pathfinding");
        
    }


    
    
    
    
    
    private IEnumerator HandleAITurn(Player character)
    {
        UIParty.Instance.UpdateHighLight(character);
        CameraManager.Instance.ChangetoNewLeader(character); 
        CharacterAI charactertAI = character.GetComponent<CharacterAI>(); 
        if (charactertAI != null)
        {
            yield return charactertAI.HandleAIBehavior();
        }
        yield return new WaitForSeconds(1.0f);
    }

}

