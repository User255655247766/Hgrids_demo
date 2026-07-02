using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;




public class UISkillBarManager : MonoBehaviour
{
    private static UISkillBarManager instance;
    public static UISkillBarManager Instance => instance;

    public GameObject skillBarParentPrefab; 
    public GameObject skillIconPrefab;

    public GameObject skillTip; 
    

    private GameObject lastLeaderSkillBarParent; 
    private Dictionary<Player, GameObject> skillBarMap = new Dictionary<Player, GameObject>(); 
    private Dictionary<GameObject, SkillBaseData> skillIconMap = new Dictionary<GameObject, SkillBaseData>(); 
    private Dictionary<SkillBaseData, GameObject> skillMap = new Dictionary<SkillBaseData, GameObject>(); 

    private void Awake() => instance = this;

    
    void Start()
    {
        InitializeSkillBarUI(); 
    }

    
    
    
    private void InitializeSkillBarUI()
    {
        StartCoroutine(InitializeSkillBarUICoroutine());
    }

    
    
    
    
    private IEnumerator InitializeSkillBarUICoroutine()
    {
        
        yield return new WaitWhile(() => GroupManager.Instance == null || !GroupManager.Instance.groupsInitialized);
        List<Player> members = GroupManager.Instance.partyMembers;
        foreach(Player character in members)
        {
            
            yield return new WaitWhile(() => !character.isInit);
            CreatCharacterSkillBar(character);
            yield return null;
        }

        if (skillBarMap.ContainsKey(GroupManager.Instance.leader))
        {
            lastLeaderSkillBarParent = skillBarMap[GroupManager.Instance.leader]; 
        }
    }

    
    
    
    
    private void CreatCharacterSkillBar(Player character)
    {
        GameObject characterSkillBarParent = Instantiate(skillBarParentPrefab, transform); 
        skillBarMap.TryAdd(character, characterSkillBarParent); 
        InitializeSkillIconInBar(character); 

        if (character != GroupManager.Instance.leader)
        {
            characterSkillBarParent.SetActive(false); 
        }
    }

    
    
    
    
    private void InitializeSkillIconInBar(Player character)
    {
        
        if (!skillBarMap.ContainsKey(character))
        {
            CreatCharacterSkillBar(character);
        }

        foreach (SkillBaseData skill in character.characterSkills)
        {
            AddSkillIconToBar(character, skill); 
        }
    }

    
    
    
    
    
    public void AddSkillIconToBar(Player character, SkillBaseData skill)
    {
        if (!skillBarMap.ContainsKey(character))
        {
            CreatCharacterSkillBar(character);
        }
        GameObject skillBar = skillBarMap[character];

        Transform emptySlot = null;
        foreach (Transform child in skillBar.transform)
        {
            if (child.name.StartsWith("SkillSort") && child.childCount == 0)
            {
                emptySlot = child;
                break;
            }
        }

        if (emptySlot == null)
        {
            Debug.LogWarning("技能栏已满，无法添加更多技能！");
            return;
        }

        GameObject skillIconParent = Instantiate(skillIconPrefab, emptySlot);
        skillIconParent.transform.localPosition = Vector3.zero;
        skillIconParent.transform.localScale = Vector3.one;

        skillIconParent.transform.Find("SkillIcon").GetComponent<Image>().sprite = skill.icon;

        // ✅ 先添加到字典，再绑定事件
        skillIconMap.TryAdd(skillIconParent, skill);
        skillMap.TryAdd(skill, skillIconParent);

        EventTrigger trigger = skillIconParent.transform.Find("SkillTrigger").GetComponent<EventTrigger>();
        AddEvent(trigger, EventTriggerType.PointerClick, (data) => OnSkillIconClicked(skill));
        AddEvent(trigger, EventTriggerType.PointerEnter, (data) => OnSkillIconPointerEnter(skill));
        AddEvent(trigger, EventTriggerType.PointerExit, OnSkillIconPointerExit);

    }

    
    
    
    
    
    public void RemoveSkillIconFromBar(SkillBaseData skill)
    {
        
        if (!skillMap.ContainsKey(skill))
        {
            return;
        }
        GameObject skillIcon = skillMap[skill]; 
        skillMap.Remove(skill);
        skillIconMap.Remove(skillIcon);
        Destroy(skillIcon); 
    }

    
    
    
    
    public void UpdateSkillBarUI(SkillBaseData skill)
    {
        
        if (!skillMap.ContainsKey(skill))
        {
            return;
        }
        GameObject skillIconParent = skillMap[skill];
        
        skillIconParent.transform.Find("SkillIconMask").GetComponent<Image>().fillAmount = skill.remainingTurns / (skill.cooldownTurns * 1.0f);
        
        if (skill.remainingTurns > 0)
        {
            skillIconParent.transform.Find("SkillTimer").GetComponent<TextMeshProUGUI>().text = skill.remainingTurns.ToString();
        }
        else
        {
            skillIconParent.transform.Find("SkillTimer").GetComponent<TextMeshProUGUI>().text = "";
        }
    }

    
    
    
    public void UpdateLeaderSkillBar()
    {
        Player leader = GroupManager.Instance.leader;
        
        if (!skillBarMap.ContainsKey(leader))
        {
            CreatCharacterSkillBar(leader);
        }
        
        if (lastLeaderSkillBarParent == null)
        {
            foreach (Player character in skillBarMap.Keys)
            {
                skillBarMap[character].SetActive(false);
                lastLeaderSkillBarParent = skillBarMap[character];
            }
        }

        
        lastLeaderSkillBarParent.SetActive(false);
        
        skillBarMap[leader].SetActive(true);
        
        lastLeaderSkillBarParent = skillBarMap[leader];
    }

    
    
    
    
    
    
    private void AddEvent(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> action)
    {
        
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        
        entry.callback.AddListener((data) => action(data));
        trigger.triggers.Add(entry);
    }

    
    
    
    
    private void OnSkillIconClicked(SkillBaseData skill)
    {
        Debug.Log($"点击技能: {skill.skillName}");
        SkillManager.Instance.ActivateSkill(GroupManager.Instance.leader, skill);
    }

    private void OnSkillIconPointerEnter(SkillBaseData skill)
    {
        skillTip.transform.Find("SkillIcon").GetComponent<Image>().sprite = skill.icon;
        skillTip.transform.Find("SkillName").GetComponent<TextMeshProUGUI>().text = $"{skill.skillName}";
        skillTip.transform.Find("SkillTimer").GetComponent<TextMeshProUGUI>().text = $"剩余回合:{skill.remainingTurns}   冷却回合:{skill.cooldownTurns}   行动点消耗:{skill.actionPointTakes}";
        skillTip.transform.Find("SkillDescription").GetComponent<TextMeshProUGUI>().text = $"效果:\n{skill.description_Effects}";

        skillTip.transform.position = skillMap[skill].transform.position + new Vector3(-10, 100);
        skillTip.SetActive(true);
    }

    private void OnSkillIconPointerExit(BaseEventData data)
    {
        skillTip.SetActive(false);
    }
}

