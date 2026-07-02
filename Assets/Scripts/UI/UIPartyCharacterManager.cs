using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPartyCharacterManager : MonoBehaviour
{
    private static UIPartyCharacterManager instance;
    public static UIPartyCharacterManager Instance => instance;

    public GameObject partyCharacterPanel; 
    public Button characterPanelButton; 
    public Button hideCharacterPanelButton; 

    public GameObject portraitPerfab; 
    public Transform partyMembersParent; 

    
    public TextMeshProUGUI strengthData; 
    public TextMeshProUGUI finesseData; 
    public TextMeshProUGUI intelligenceData; 
    public TextMeshProUGUI constitutionData; 
    public TextMeshProUGUI charismaData; 
    public TextMeshProUGUI witsData; 
    public TextMeshProUGUI initiativeData; 
    public TextMeshProUGUI attackDistanceData; 
    public TextMeshProUGUI damageData; 
    public TextMeshProUGUI armorClassData; 
    public TextMeshProUGUI speedData; 

    
    public Camera modelCamera; 
    public RenderTexture modelTexture; 

    public TextMeshProUGUI nameData; 
    public TextMeshProUGUI levelData; 
    public TextMeshProUGUI healthPointData; 

    
    public Transform slotHelmet;
    public Transform slotChest;
    public Transform slotGlowes;
    public Transform slotBelt;
    public Transform slotBoots;
    public Transform slotAmulet;
    public Transform slotLeftRing;
    public Transform slotRightRing;
    public Transform slotLeggings;
    public Transform slotWeapon;

    public GameObject itemImgPrefab; 
    public GameObject equipmentItemClickedPanel; 
    private GameObject clickedItemIcon; 

    public GameObject itemTip; 

    public Color highlightColor = Color.white; 
    private Color followerColor = Color.gray; 

    private Dictionary<Player, GameObject> portraitDic = new Dictionary<Player, GameObject>(); 
    private Dictionary<GameObject, EquipmentItemData> itemMap = new Dictionary<GameObject, EquipmentItemData>(); 
    private GameObject lastLeaderPortrait; 

    private void Awake() => instance = this;

    
    void Start()
    {
        BindFixedButtons(); 

        followerColor = portraitPerfab.GetComponent<Image>().color;
        StartCoroutine(InitializaPartyCharacterPanelUI());
    }

    
    void Update()
    {
        HandleClickOutsidePanel();
    }

    
    
    
    private void BindFixedButtons()
    {
        characterPanelButton.onClick.AddListener(UpdatePartyCharacterPanelVisibility);
        hideCharacterPanelButton.onClick.AddListener(OnHideCharacterPanelButtonClicked);

         equipmentItemClickedPanel.transform.Find("UnequipButton").GetComponent<Button>().onClick.AddListener(OnUnequipButtonClicked);
         equipmentItemClickedPanel.transform.Find("DropItemButton").GetComponent<Button>().onClick.AddListener(OnDropItemButtonClicked);
    }

    
    
    
    public void UpdatePartyCharacterPanelVisibility()
    {
        if (partyCharacterPanel.activeSelf)
        {
            partyCharacterPanel.SetActive(false);
        }
        else
        {
            partyCharacterPanel.SetActive(true);
        }

        
    }

    
    
    
    
    private IEnumerator InitializaPartyCharacterPanelUI()
    {
        yield return new WaitWhile(() => GroupManager.Instance == null || !GroupManager.Instance.groupsInitialized || !GroupManager.Instance.leader.isInit);

        
        foreach (LinkedList<Player> group in GroupManager.Instance.groups)
        {
            if (group.Count == 0)
            {
                continue;
            }
            foreach (Player character in group)
            {
                CreatePortrait(character);
                yield return null;
            }
        }
    }

    
    
    
    
    private void CreatePortrait(Player character)
    {
        GameObject portrait = Instantiate(portraitPerfab, partyMembersParent); 
        portrait.name = character.info.name + "_Portrait"; 
        portrait.transform.GetChild(0).GetComponent<Image>().sprite = character.info.portrait; 

        portraitDic.Add(character, portrait); 

        
        EventTrigger trigger = portrait.GetComponent<EventTrigger>();
        EventTrigger.Entry enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        enterEntry.callback.AddListener(OnClickPortrait);
        trigger.triggers.Add(enterEntry);

        if (character == GroupManager.Instance.leader)
        {
            lastLeaderPortrait = portrait;
            UpdateCharacterPanel(character); 
        }
    }

    
    
    
    
    private void OnClickPortrait(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;

        GameObject clickedObj = pointerData.pointerCurrentRaycast.gameObject;
        Player clickedChar = GetCharacterFromPortrait(clickedObj); 
        if (clickedChar != null)
        {
            GroupManager.Instance.SwitchLeader(clickedChar); 
        }
    }

    
    
    
    
    
    private Player GetCharacterFromPortrait(GameObject portrait)
    {
        return GroupManager.Instance.partyMembers.Find(c => c.info.name + "_Portrait" == portrait.name);
    }

    
    
    
    
    public void UpdateCharacterPanel(Player leader)
    {
        UpdateHighlight(leader); 
        UpdateCharacterInfo(leader); 
        UpdateModelCamera(leader); 
        UpdateCharacterEquipmentSlot(leader); 
    }

    
    
    
    public void UpdateHighlight(Player leader)
    {
        if (lastLeaderPortrait != null)
        {
            lastLeaderPortrait.GetComponent<Image>().color = followerColor;
        }
        if (leader != null && portraitDic.ContainsKey(leader))
        {
            GameObject leaderGameObj = portraitDic[leader];
            leaderGameObj.GetComponent<Image>().color = highlightColor;
            lastLeaderPortrait = leaderGameObj;
        }
    }

    
    
    
    
    public void UpdateCharacterInfo(Player leader)
    {
        
        strengthData.text = $"力量：   {leader.info.strength}";
        finesseData.text = $"敏捷：   {leader.info.finesse}";
        intelligenceData.text = $"智力：   {leader.info.intelligence}";
        constitutionData.text = $"体质：   {leader.info.constitution}";
        charismaData.text = $"魅力：   {leader.info.charisma}";
        witsData.text = $"感知：   {leader.info.wits}";

        initiativeData.text = $"先攻：   {leader.info.initiative}";
        attackDistanceData.text = $"攻击距离：   {leader.info.attackDistance}";
        damageData.text = $"伤害：   {leader.info.damageDiceCount}d{leader.info.damageDiceSides}";
        armorClassData.text = $"防御等级：   {leader.info.armorClass}";

        speedData.text = $"速度：   {leader.info.runSpeed}";

        
        nameData.text = leader.info.name;
        levelData.text = $"等级: {leader.info.level}";
        healthPointData.text = $"生命值: {leader.info.hp}/{leader.info.maxHp}";
    }

    
    
    
    
    private void UpdateModelCamera(Player leader)
    {
        
        if(modelCamera.transform.parent != null)
        {
            SetLayerRecursively(modelCamera.transform.parent.gameObject, LayerMask.NameToLayer("Character"));
        }

        
        SetLayerRecursively(leader.gameObject, LayerMask.NameToLayer("Model"));

        modelCamera.transform.SetParent(leader.transform); 

        
        modelCamera.transform.localPosition = new Vector3(0, 1, 3);
        modelCamera.transform.localRotation = Quaternion.Euler(0, 180, 0);
        modelCamera.transform.localScale = Vector3.one;
    }

    
    
    
    
    
    public void SetLayerRecursively(GameObject obj, int layer)
    {
        if (obj == null)
        {
            return;
        }
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    
    
    
    private void UpdateCharacterEquipmentSlot(Player leader)
    {
        
        if(slotHelmet.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotHelmet.GetChild(0).gameObject]);
        }
        
        if (leader.equipment.helmetEquipment != null)
        {
            EquipItemToSlot(leader.equipment.helmetEquipment);
        }

        if (slotChest.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotChest.GetChild(0).gameObject]);
        }
        if (leader.equipment.chestEquipment != null)
        {
            EquipItemToSlot(leader.equipment.chestEquipment);
        }

        if (slotGlowes.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotGlowes.GetChild(0).gameObject]);
        }
        if (leader.equipment.glowesEquipment != null)
        {
            EquipItemToSlot(leader.equipment.glowesEquipment);
        }

        if (slotBelt.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotBelt.GetChild(0).gameObject]);
        }
        if (leader.equipment.beltEquipment != null)
        {
            EquipItemToSlot(leader.equipment.beltEquipment);
        }

        if (slotBoots.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotBoots.GetChild(0).gameObject]);
        }
        if (leader.equipment.bootsEquipment != null)
        {
            EquipItemToSlot(leader.equipment.bootsEquipment);
        }

        if (slotAmulet.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotAmulet.GetChild(0).gameObject]);
        }
        if (leader.equipment.amuletEquipment != null)
        {
            EquipItemToSlot(leader.equipment.amuletEquipment);
        }

        if (slotLeftRing.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotLeftRing.GetChild(0).gameObject]);
        }
        if (leader.equipment.leftRingEquipment != null)
        {
            EquipItemToSlot(leader.equipment.leftRingEquipment);
        }

        if (slotRightRing.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotRightRing.GetChild(0).gameObject]);
        }
        if (leader.equipment.rightRingEquipment != null)
        {
            EquipItemToSlot(leader.equipment.rightRingEquipment);
        }

        if (slotLeggings.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotLeggings.GetChild(0).gameObject]);
        }
        if (leader.equipment.leggingsEquipment != null)
        {
            EquipItemToSlot(leader.equipment.leggingsEquipment);
        }

        if (slotWeapon.childCount > 0)
        {
            UnequipItemFromSlot(itemMap[slotWeapon.GetChild(0).gameObject]);
        }
        if (leader.equipment.weaponEquipment != null)
        {
            EquipItemToSlot(leader.equipment.weaponEquipment);
        }
    }


    
    
    
    
    public void EquipItemToSlot(EquipmentItemData item)
    {
        Transform slotParent = null;
        if (item.type == EquipmentType.Helmet)
        {
            slotParent = slotHelmet;
        }
        else if (item.type == EquipmentType.Chest)
        {
            slotParent = slotChest;
        }
        else if (item.type == EquipmentType.Glowes)
        {
            slotParent = slotGlowes;
        }
        else if (item.type == EquipmentType.Belt)
        {
            slotParent = slotBelt;
        }
        else if (item.type == EquipmentType.Boots)
        {
            slotParent = slotBoots;
        }
        else if (item.type == EquipmentType.Amulet)
        {
            slotParent = slotAmulet;
        }
        else if (item.type == EquipmentType.Ring)
        {
            if(slotLeftRing.childCount == 0)
            {
                slotParent = slotLeftRing;
            }
            else
            {
                slotParent = slotRightRing;
            }
        }
        else if (item.type == EquipmentType.Leggings)
        {
            slotParent = slotLeggings;
        }
        else if (item.type == EquipmentType.Weapon)
        {
            slotParent = slotWeapon;
        }
        GameObject itemIcon = Instantiate(itemImgPrefab, slotParent);
        itemIcon.GetComponent<Image>().sprite = item.icon; 
        itemMap.Add(itemIcon, item);
        

        EventTrigger trigger = itemIcon.GetComponent<EventTrigger>();
        EventTrigger.Entry clickEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        EventTrigger.Entry enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        EventTrigger.Entry exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        clickEntry.callback.AddListener(OnItemIconClicked);
        enterEntry.callback.AddListener(OnItemIconPointerEnter);
        exitEntry.callback.AddListener(OnItemIconPointerExit);
        trigger.triggers.Add(clickEntry);
        trigger.triggers.Add(enterEntry);
        trigger.triggers.Add(exitEntry);
    }

    
    
    
    
    public void UnequipItemFromSlot(EquipmentItemData item)
    {
        Transform slotParent = null;

        if (item.type == EquipmentType.Helmet)
        {
            slotParent = slotHelmet;
        }
        else if (item.type == EquipmentType.Chest)
        {
            slotParent = slotChest;
        }
        else if (item.type == EquipmentType.Glowes)
        {
            slotParent = slotGlowes;
        }
        else if (item.type == EquipmentType.Belt)
        {
            slotParent = slotBelt;
        }
        else if (item.type == EquipmentType.Boots)
        {
            slotParent = slotBoots;
        }
        else if (item.type == EquipmentType.Amulet)
        {
            slotParent = slotAmulet;
        }
        else if (item.type == EquipmentType.Ring)
        {
            if (slotLeftRing.childCount > 0 && itemMap[slotLeftRing.GetChild(0).gameObject] == item)
            {
                slotParent = slotLeftRing;
            }
            else if (slotRightRing.childCount > 0 && itemMap[slotRightRing.GetChild(0).gameObject] == item)
            {
                slotParent = slotRightRing;
            }
        }
        else if (item.type == EquipmentType.Leggings)
        {
            slotParent = slotLeggings;
        }
        else if (item.type == EquipmentType.Weapon)
        {
            slotParent = slotWeapon;
        }

        GameObject itemIcon = slotParent.GetChild(0).gameObject;
        itemMap.Remove(itemIcon);
        DestroyImmediate(itemIcon);
    }

    
    
    
    
    private void OnItemIconClicked(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        HideAllClickedPanel(); 
        
        if (pointerData.button != PointerEventData.InputButton.Right)
        {
            return;
        }

        clickedItemIcon = pointerData.pointerCurrentRaycast.gameObject;
        if (!itemMap.ContainsKey(clickedItemIcon))
        {
            return;
        }
         equipmentItemClickedPanel.transform.position = pointerData.position; 
         equipmentItemClickedPanel.SetActive(true); 
    }

    
    
    
    
    private void OnItemIconPointerEnter(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        GameObject itemIcon = pointerData.pointerEnter.gameObject;
        if (itemIcon == null || !itemMap.ContainsKey(itemIcon))
        {
            return;
        }
        ItemBaseData item = itemMap[itemIcon];
        EquipmentItemData equipmentItem = item as EquipmentItemData;
        itemTip.transform.Find("ItemIcon").GetComponent<Image>().sprite = item.icon;
        itemTip.transform.Find("ItemName").GetComponent<TextMeshProUGUI>().text = item.itemName;
        
        string rarityStr = "";
        if (equipmentItem.rarity == Rarity.Common)
        {
            rarityStr = $"<color=white>Ʒ��:��ͨ</color>";
        }
        else if (equipmentItem.rarity == Rarity.Uncommon)
        {
            rarityStr = $"<color=#00FF00>Ʒ��:����</color>";
        }
        else if (equipmentItem.rarity == Rarity.Rare)
        {
            rarityStr = $"<color=#00BFFF>Ʒ��:ϡ��</color>";
        }
        else if (equipmentItem.rarity == Rarity.Legendary)
        {
            rarityStr = $"<color=#9400D3>Ʒ��:��˵</color>";
        }
        else if (equipmentItem.rarity == Rarity.Unique)
        {
            rarityStr = $"<color=#DAA520>Ʒ��:����</color>";
        }

        string typeStr = "";
        if (equipmentItem.type == EquipmentType.Helmet)
        {
            typeStr = "头盔";
        }
        else if (equipmentItem.type == EquipmentType.Chest)
        {
            typeStr = "胸甲";
        }
        else if (equipmentItem.type == EquipmentType.Glowes)
        {
            typeStr = "手套";
        }
        else if (equipmentItem.type == EquipmentType.Belt)
        {
            typeStr = "腰带";
        }
        else if (equipmentItem.type == EquipmentType.Boots)
        {
            typeStr = "靴子";
        }
        else if (equipmentItem.type == EquipmentType.Amulet)
        {
            typeStr = "项链";
        }
        else if (equipmentItem.type == EquipmentType.Ring)
        {
            typeStr = "戒指";
        }
        else if (equipmentItem.type == EquipmentType.Leggings)
        {
            typeStr = " leggings";
        }
        else if (equipmentItem.type == EquipmentType.Weapon)
        {
            typeStr = "武器";
        }

        itemTip.transform.Find("ItemValueAndWeight").GetComponent<TextMeshProUGUI>().text = String.Format("{0} 类型:{1} 价值:{2} 重量:{3}", rarityStr, typeStr, item.value, item.weight);
        itemTip.transform.Find("ItemDescription").GetComponent<TextMeshProUGUI>().text = item.description;

        itemTip.transform.position = itemIcon.transform.position + new Vector3(366, -40);
        itemTip.SetActive(true);
    }

    
    
    
    
    private void OnItemIconPointerExit(BaseEventData data)
    {
        itemTip.SetActive(false);
    }

    
    
    
    private void OnUnequipButtonClicked()
    {
        HideAllClickedPanel();

        EquipmentItemData item = itemMap[clickedItemIcon]; 
        Player leader = GroupManager.Instance.leader;
        leader.Unequip(item); 
    }

    
    
    
    private void OnDropItemButtonClicked()
    {
        HideAllClickedPanel();

        EquipmentItemData item = itemMap[clickedItemIcon]; 
        Player leader = GroupManager.Instance.leader;
        leader.DropEquipment(item); 
    }

    
    
    
    private void HideAllClickedPanel()
    {
        equipmentItemClickedPanel.SetActive(false);
    }




    private void OnHideCharacterPanelButtonClicked()
    {
        partyCharacterPanel.SetActive(false);

    }
    
    private bool CheckPointerOnPanel()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        GraphicRaycaster raycaster = GetComponentInParent<GraphicRaycaster>();
        if (raycaster != null)
        {
            raycaster.Raycast(eventData, results);
        }
        bool isPointerOnPanel = false;
        foreach (RaycastResult result in results)
        {
            if (result.gameObject.transform.IsChildOf(partyCharacterPanel.transform) && result.gameObject.GetComponentInChildren<Button>() &&
            result.gameObject!=partyCharacterPanel){
                isPointerOnPanel = true;
                break;
            }
        }
        return isPointerOnPanel;        
    }

    private void HandleClickOutsidePanel()
    {
        if (Input.GetMouseButtonDown(0))
        {
            bool anyPanelActive = equipmentItemClickedPanel.activeSelf;
                                 
            
            if (!CheckPointerOnPanel() && anyPanelActive)
            {
                HideAllClickedPanel();
            }
        }
    }
}
