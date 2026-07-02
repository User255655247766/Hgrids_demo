using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroupManager : MonoBehaviour
{
    public static GroupManager Instance;

    public List<Player> partyMembers = new List<Player>(); 

    
    
    public List<LinkedList<Player>> groups = new List<LinkedList<Player>>();
    public bool groupsInitialized = false; 

    public Player leader; 
    public Dictionary<Player, int> groupDic = new Dictionary<Player, int>(); 


    
    void Start()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        
        
            groups.Add(new LinkedList<Player>()); 
        
        if (partyMembers.Count > 0)
        {
            
            for(int i = 0; i < partyMembers.Count; i++)
            {
                groups[0].AddLast(partyMembers[i]);
                groupDic.Add(partyMembers[i], 0);
            }
            
            if(leader == null)
            {
                leader = partyMembers[0];
            }
        }
        groupsInitialized = true;
    }

    
    
    
    
    public void SwitchLeader(int index)
    {
        if(GetNthCharacterOnUI(index) != null)
        {
            leader = GetNthCharacterOnUI(index);
        }
        else
        {
            return;
        }
        CameraManager.Instance.ChangetoNewLeader(leader); 
        UIHealthPoint.Instance.ChangeLeaderHpBar();  
        UIParty.Instance.ChangeBottomLeaderPortrait(leader); 
        UISkillBarManager.Instance.UpdateLeaderSkillBar(); 
        if (!leader.isTurn || leader == TurnManager.Instance.nowPlayer) 
        {
            UIParty.Instance.UpdateHighLight(leader); 
            UIPartyCharacterManager.Instance.UpdateCharacterPanel(leader); 
        }
    }

    
    
    
    
    public void SwitchLeader(Player cha)
    {
        if (groupDic.ContainsKey(cha))
        {
            leader = cha;
        }
        else
        {
            return;
        }
        CameraManager.Instance.ChangetoNewLeader(leader); 
        UIHealthPoint.Instance.ChangeLeaderHpBar();  
        UIParty.Instance.ChangeBottomLeaderPortrait(leader); 
        UISkillBarManager.Instance.UpdateLeaderSkillBar(); 
        if (!leader.isTurn || leader == TurnManager.Instance.nowPlayer) 
        {
            UIParty.Instance.UpdateHighLight(leader); 
            UIPartyCharacterManager.Instance.UpdateCharacterPanel(leader); 
        }
    }

    
    
    
    
    public Player GetNthCharacterOnUI(int index)
    {
        int count = 0;
        foreach (LinkedList<Player> group in groups)
        {
            foreach (Player character in group)
            {
                count++;
                if (count == index)
                {
                    return character;
                }
            }
        }
        return null;
        
    }


    
    
    
    
    public void OnGridClicked(GridHelper targetGrid)
    {
        if (leader.isTurn || leader.isSkillTargeting) 
        {
            return;
        }

        if(leader != null)
        {
            leader.MoveTo(targetGrid, groups[groupDic[leader]]);
        }
    }

    public void MoveToGroup(Player draggingChar, Player targetChar)
    {
        int dragIndex = groupDic[draggingChar]; 
        int targetIndex = groupDic[targetChar]; 
        
        groups[dragIndex].Remove(draggingChar);
        groups[targetIndex].AddAfter(groups[targetIndex].Find(targetChar), draggingChar);
        groupDic[draggingChar] = targetIndex;
        
        if (groups[dragIndex].Count == 0)
        {
            groups.RemoveAt(dragIndex);
            for(int i = dragIndex; i < groups.Count; i++)
            {
                foreach(Player character in groups[i])
                {
                    groupDic[character]--;//索引提前
                }
            }
        }
    }

    
    
    
    
    public void CreatNewGroup(Player character)
    {
        int index = groupDic[character]; 
        groups[index].Remove(character); 
        if(groups[index].Count == 0) 
        {
            groups.RemoveAt(index);

            for (int i = index; i < groups.Count; i++)
            {
                foreach (Player c in groups[i])
                {
                    groupDic[c]--;
                }
            }
            
        }
        
        LinkedList<Player> newGroup = new LinkedList<Player>();
        newGroup.AddLast(character);
        groups.Add(newGroup);
        groupDic[character] = groups.Count - 1;
    }

    
    
    
      public void InitialiazePartyWhenStartTurn()
    {
        if (UIParty.Instance.relayouting)
        {
            return;
        }

        int groupId = 0;
        foreach(LinkedList<Player> group in groups) 
        {
            foreach(Player c in group)
            {
                groupDic[c] = groupId++;
            }
        }
        groups.Clear();
        for (int i = groups.Count; i < partyMembers.Count; i++) 
        {
            groups.Add(new LinkedList<Player>());
        }
        foreach (Player c in partyMembers)
        {
            groups[groupDic[c]].AddLast(c);
        }
        UIParty.Instance.UpdateHighLight(leader = null); 
        UIPartyCharacterManager.Instance.UpdateHighlight(leader);
        StartCoroutine(UIParty.Instance.Relayout()); 
    }

    
    
    
    public void InitialiazePartyWhenEndTurn()
    {
        for(int i = 1; i < groups.Count; i++)
        {
            if (groups[i].First != null && groups[i].First.Value != null)
            {
                Player c = groups[i].First.Value;
                groups[0].AddLast(c); 
                groupDic[c] = 0;
            }
        }
        while(groups.Count > 1)
        {
            groups.RemoveAt(groups.Count - 1);
        }
 
        SwitchLeader(leader = partyMembers[0]);
        Debug.Log($"leader {leader.info.name}");
        StartCoroutine(UIParty.Instance.Relayout());
         
    }

    
    
    
    
    public bool AddCharacter(Player character)
    {
        return false;
    }

    
    
    
    
    public void RemoveCharacter(Player character)
    {
        partyMembers.Remove(character);
        for (int i = 0; i < groups.Count; i++)
        {
            groups[i].Remove(character);
        }
        
        if (UIParty.Instance != null && UIParty.Instance.portraitDic.ContainsKey(character))
        {
            GameObject portrait = UIParty.Instance.portraitDic[character];
            UIParty.Instance.portraitDic.Remove(character);
            Destroy(portrait);
            Debug.Log($"已销毁死亡角色 {character.info.name} 的头像");
        }
    }
}

