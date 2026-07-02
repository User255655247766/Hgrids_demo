using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;
using static UnityEngine.UI.GridLayoutGroup;

public class UIPartyInventoryManager : MonoBehaviour
{
    private static UIPartyInventoryManager instance;
    public static UIPartyInventoryManager Instance => instance;

    public GameObject partyInventoryPanel; 
    public Button partyInventoryPanelButton; 

    public Transform inventoryContentParent; 
    public GameObject characterBagPrefab; 
    public GameObject itemSlotPrefab; 
    public GameObject itemImgPrefab; 
    public GameObject sendButtonPrefab; 
    private float sendButtonHeight; 

    public GameObject equipmentItemClickedPanel; 
    public GameObject magicItemClickedPanel; 
    public GameObject consumableItemClickedPanel; 
    private Button equipButton; 
    private TextMeshProUGUI equipButtonText; 
    private Button learnSkillButton; 
    private TextMeshProUGUI learnSkillButtonText; 
    private Button consumeButton; 
    private TextMeshProUGUI consumeButtonText; 


    public Button hideInventoryPanelButton; 
    public Button filterAllButton; 
    public Button filterEquipmentButton; 
    public Button filterMagicButton; 
    public Button filterConsumableButton; 
    public Button sortButton; 
    public Button sortByTypeButton; 
    public Button sortByValueButton; 
    public Button sortByWeightButton; 
    public GameObject sortButtonClickedPanel; 

    public GameObject itemTip; 

    public float slotHeight = 55.0f; 
    private GameObject nullBag; 
    private int columns; 

    private Dictionary<Player, IndividualBag> individualBagMap = new Dictionary<Player, IndividualBag>(); 
    private Dictionary<GameObject, Player> bagSlotMap = new Dictionary<GameObject, Player>(); 
    private Dictionary<GameObject, ItemBaseData> itemMap = new Dictionary<GameObject, ItemBaseData>(); 

    private GameObject clickedItem; 

    private Transform beginDragSlot; 
    private GameObject draggingItem; 
    private GameObject draggingItemWithoutBG; 

    
    
    
    private class IndividualBag
    {
        public GameObject bag; 
        public List<GameObject> bagSlot = new List<GameObject>(); 
        public int lastItemIndex = -1; 
    }

    private void Awake() => instance = this;

    
    void Start()
    {
        sendButtonHeight = sendButtonPrefab.GetComponent<RectTransform>().sizeDelta.y;
        Debug.Log($"sendButtonHeight {sendButtonHeight}");
        InitializePartyInventoryUI(); 
        BindFixedButtons(); 
    }

    
    void Update()
    {
        HandleClickOutsidePanel();
    }

    
    
    
    public void UpdatePartyInventoryPanelVisibility()
    {
        if (partyInventoryPanel.activeSelf)
        {
            partyInventoryPanel.SetActive(false);
        }
        else
        {
            partyInventoryPanel.SetActive(true);
        }

    }

    
    
    
    private void UpdateSlotColumns()
    {
        Transform itemSlotParent = nullBag.transform.Find("ItemSlotParent").transform;
        GridLayoutGroup grid = itemSlotParent.GetComponent<GridLayoutGroup>(); 
        float availableWidth = (itemSlotParent as RectTransform).rect.width; 
        columns = Mathf.FloorToInt(availableWidth / (grid.cellSize.x + grid.spacing.x)); 
        
        
        
    }

    
    
    
    private void InitializePartyInventoryUI()
    {
        StartCoroutine(InitializePartyInventoryUICoroutine());
    }

    
    
    
    
    private IEnumerator InitializePartyInventoryUICoroutine()
    {
        
        yield return new WaitWhile(() => GroupManager.Instance == null || !GroupManager.Instance.groupsInitialized);
        
        
        nullBag = Instantiate(characterBagPrefab, inventoryContentParent);
        nullBag.SetActive(false);
        UpdateSlotColumns();

        float bagHeight = (characterBagPrefab.transform as RectTransform).sizeDelta.y; 
        Vector2 uiPos = Vector2.zero;
        
        foreach (LinkedList<Player> group in GroupManager.Instance.groups)
        {
            if (group.Count == 0)
            {
                continue;
            }
            foreach (Player character in group)
            {
                individualBagMap.Add(character, new IndividualBag());
            }
        }
        
        foreach (LinkedList<Player> group in GroupManager.Instance.groups)
        {
            if (group.Count == 0)
            {
                continue;
            }
            foreach (Player character in group)
            {
                
                yield return new WaitWhile(() => !character.isInit);

                CreateCharacterBag(character, uiPos);

                
                uiPos.y -= (individualBagMap[character].bag.transform as RectTransform).sizeDelta.y; 
                yield return null;
            }
        }
        
    }

    
    
    
    
    
    private void CreateCharacterBag(Player character, Vector2 uiPos)
    {
        
        
        IndividualBag individualBag;
        if (individualBagMap.ContainsKey(character))
        {
            individualBag = individualBagMap[character];
        }
        else
        {
            individualBag = new IndividualBag();
            individualBagMap.Add(character, individualBag);
        }

        individualBag.bag = Instantiate(characterBagPrefab, inventoryContentParent);
        (individualBag.bag.transform as RectTransform).anchoredPosition = uiPos;
        individualBag.bag.transform.Find("Title").GetComponent<TextMeshProUGUI>().text = $"{character.info.name}的背包";

        Transform itemSlotParent = individualBag.bag.transform.Find("ItemSlotParent").transform;
        
        for (int i = 0; i <= 1; i++)
        {
            for(int j = 0; j < columns; j++)
            {
                GameObject slot = Instantiate(itemSlotPrefab, itemSlotParent);
                slot.name = "ItemSlot";
                individualBag.bagSlot.Add(slot);

                bagSlotMap.Add(slot, character); 
            }
        }
        
        
        InitializeBagItemsOnUI(character);
    }

    
    
    
    private void InitializeBagItemsOnUI(Player character)
    {
        List<ItemBaseData> bagItems = character.bagItems;
        IndividualBag characterBag = individualBagMap[character];
        for(int i = 0; i < bagItems.Count; i++)
        {
            if(i < characterBag.bagSlot.Count)
            {
                if (bagItems[i] == null)
                {
                     Debug.LogWarning($"角色 {character.info.name} 的背包中第 {i} 个物品为空，跳过渲染");
                    continue;
                }
                
                if (bagItems[i].icon == null)
                {
                    Debug.LogWarning($"物品 {bagItems[i].itemName} 的图标未设置，使用默认图标");
                }
                
                GameObject item = Instantiate(itemImgPrefab, characterBag.bagSlot[i].transform);
                item.GetComponent<Image>().sprite = bagItems[i].icon; 
                itemMap.Add(item, bagItems[i]); 

                
                EventTrigger trigger = item.GetComponent<EventTrigger>();
                AddEvent(trigger, EventTriggerType.PointerClick, OnItemIconClicked);
                AddEvent(trigger, EventTriggerType.BeginDrag, OnItemIconBeginDrag);
                AddEvent(trigger, EventTriggerType.Drag, OnItemIconDrag);
                AddEvent(trigger, EventTriggerType.EndDrag, OnItemIconEndDrag);
                AddEvent(trigger, EventTriggerType.PointerEnter, OnItemIconPointerEnter);
                AddEvent(trigger, EventTriggerType.PointerExit, OnItemIconPointerExit);

                
                characterBag.lastItemIndex = i; 
                CheckAndUpdateBagSlot(character);
            }
        }
    }

    
    
    
    private void InitializeBagItemsOnUI(Player character, Type type)
    {
        List<ItemBaseData> bagItems = character.bagItems;
        IndividualBag characterBag = individualBagMap[character];
        for (int i = 0, j = 0; i < bagItems.Count && j < characterBag.bagSlot.Count; i++)
        {
            if (bagItems[i].GetType() == type) 
            {
                
                
                GameObject item = Instantiate(itemImgPrefab, characterBag.bagSlot[j].transform);
                item.GetComponent<Image>().sprite = bagItems[i].icon; 
                itemMap.Add(item, bagItems[i]); 

                
                EventTrigger trigger = item.GetComponent<EventTrigger>();
                AddEvent(trigger, EventTriggerType.PointerClick, OnItemIconClicked);
                AddEvent(trigger, EventTriggerType.BeginDrag, OnItemIconBeginDrag);
                AddEvent(trigger, EventTriggerType.Drag, OnItemIconDrag);
                AddEvent(trigger, EventTriggerType.EndDrag, OnItemIconEndDrag);
                AddEvent(trigger, EventTriggerType.PointerEnter, OnItemIconPointerEnter);
                AddEvent(trigger, EventTriggerType.PointerExit, OnItemIconPointerExit);

                
                characterBag.lastItemIndex = j; 
                CheckAndUpdateBagSlot(character);

                j++;
            }
        }
    }

    
    
    
    
    private void CheckAndUpdateBagSlot(Player character)
    {
        IndividualBag characterBag = individualBagMap[character]; 
        
        
        int lastItemRow = characterBag.lastItemIndex / columns; 
        int targetRow = lastItemRow + 1; 
        int count = characterBag.bagSlot.Count; 
        int currentRows = count / columns; 
        int targetSlotCount = characterBag.lastItemIndex == -1 ? columns * 2 : columns * (targetRow + 1); 
        if(characterBag.bagSlot.Count > targetSlotCount)
        {
            
            
            for(int i = count - 1; i >= targetSlotCount; i--)
            {
                GameObject slot = characterBag.bagSlot[i];
                characterBag.bagSlot.RemoveAt(i);
                bagSlotMap.Remove(slot);
                Destroy(slot);
            }
        }
        else if(characterBag.bagSlot.Count < targetSlotCount)
        {
            
            
            Transform itemSlotParent = characterBag.bag.transform.Find("ItemSlotParent").transform;
            for (int i = count; i < targetSlotCount; i++)
            {
                GameObject slot = Instantiate(itemSlotPrefab, itemSlotParent);
                slot.name = "ItemSlot";
                characterBag.bagSlot.Add(slot);

                bagSlotMap.Add(slot, character); 
            }
        }
        
        else
        {
            return;
        }
        
        RectTransform rect = characterBag.bag.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, rect.sizeDelta.y + (targetRow - currentRows + 1) * slotHeight);

        RectTransform content = inventoryContentParent.GetComponent<RectTransform>();
        content.sizeDelta = new Vector2(content.sizeDelta.x, content.sizeDelta.y + (targetRow - currentRows + 1) * slotHeight);

        
        RelayoutPartyInventoryUIByCharacterSort();
    }

    
    
    
    
    private void UpdateLastItemIndexAndBagSlot(Player character)
    {
        IndividualBag characterBag = individualBagMap[character]; 
        int currentLastItemIndex = -1; 
        for(int i = 0; i < characterBag.bagSlot.Count; i++)
        {
            if (characterBag.bagSlot[i].transform.childCount > 0)
            {
                currentLastItemIndex = i;
            }
        }
        
        
        if(currentLastItemIndex != characterBag.lastItemIndex)
        {
            characterBag.lastItemIndex = currentLastItemIndex;
            CheckAndUpdateBagSlot(character);
        }
    }

    
    
    
    private void RelayoutPartyInventoryUIByCharacterSort()
    {
        Vector2 uiPos = Vector2.zero;
        foreach (LinkedList<Player> group in GroupManager.Instance.groups)
        {
            if (group.Count == 0)
            {
                continue;
            }
            foreach (Player character in group)
            {
                
                if (individualBagMap.ContainsKey(character))
                {
                    GameObject bag = individualBagMap[character].bag;
                    if(bag != null)
                    {
                        RectTransform rect = bag.GetComponent<RectTransform>();
                        rect.anchoredPosition = uiPos;

                        uiPos.y -= rect.sizeDelta.y; 
                    }
                }
                
                else
                {
                    CreateCharacterBag(character, uiPos);

                    uiPos.y -= (individualBagMap[character].bag.transform as RectTransform).sizeDelta.y;
                }
            }
        }
    }

    
    
    
    
    
    
    private void AddEvent(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> action)
    {
        
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        
        entry.callback.AddListener((data) => action(data));
        trigger.triggers.Add(entry);
    }

    
    
    
    
    private void OnItemIconClicked(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        HideAllClickedPanel(); 
        
        if (pointerData.button != PointerEventData.InputButton.Right)
        {
            return;
        }
        
        clickedItem = pointerData.pointerCurrentRaycast.gameObject;
        if (!itemMap.ContainsKey(clickedItem))
        {
            return;
        }
        ItemBaseData item = itemMap[clickedItem];
        GameObject clickedPanel = null; 
        if(item is EquipmentItemData)
        {
            
            clickedPanel = equipmentItemClickedPanel;
            equipButtonText.text = $"装备 ({GroupManager.Instance.leader.info.name})";
        }
        else if(item is MagicItemData)
        {
            
            clickedPanel = magicItemClickedPanel;
            learnSkillButtonText.text = $"学习技能 ({GroupManager.Instance.leader.info.name})";
        }
        else if(item is ConsumableItemData)
        {
            
            clickedPanel = consumableItemClickedPanel;
            consumeButtonText.GetComponent<TextMeshProUGUI>().text = $"使用 ({GroupManager.Instance.leader.info.name})";
        }
        if (clickedPanel == null)
        {
            Debug.Log("ClickedPanel null");
            return;
        }

        
        Transform sendButtonParent = clickedPanel.transform.Find("SendButtonParent");
        
        for (int i = sendButtonParent.childCount - 1; i >= 0; i--)
        {
            Destroy(sendButtonParent.GetChild(i).gameObject);
            (clickedPanel.transform as RectTransform).sizeDelta -= new Vector2(0, sendButtonHeight); 
        }
        Player clickedItemOwner = bagSlotMap[clickedItem.transform.parent.gameObject]; 
        
        foreach (LinkedList<Player> group in GroupManager.Instance.groups)
        {
            if (group.Count == 0)
            {
                continue;
            }
            foreach (Player character in group)
            {
                
                if(character == clickedItemOwner)
                {
                    continue;
                }

                
                GameObject btn = Instantiate(sendButtonPrefab, sendButtonParent);
                btn.GetComponentInChildren<TextMeshProUGUI>().text = $"给 {character.info.name}";

                
                Button button = btn.GetComponent<Button>();
                button.onClick.AddListener(() => OnSendButtonClicked(clickedItemOwner, character));

                (clickedPanel.transform as RectTransform).sizeDelta += new Vector2(0, sendButtonHeight); 
            }
        }

        clickedPanel.transform.position = pointerData.position; 
        clickedPanel.SetActive(true); 
    }

    
    
    
    
    private void OnItemIconBeginDrag(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;

        draggingItem = pointerData.pointerDrag; 
        beginDragSlot = draggingItem.transform.parent.transform; 
        
        draggingItemWithoutBG = Instantiate(itemImgPrefab, beginDragSlot); 
        Image itemImgWithoutBG = draggingItemWithoutBG.GetComponent<Image>();
        itemImgWithoutBG.sprite = itemMap[draggingItem].iconWithoutBG; 
        Color draggingColor = itemImgWithoutBG.color;
        draggingColor.a = 0.75f; 
        itemImgWithoutBG.color = draggingColor;
        draggingItemWithoutBG.transform.SetParent(partyInventoryPanel.transform); 
    }

    
    
    
    
    private void OnItemIconDrag(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        draggingItemWithoutBG.GetComponent<RectTransform>().anchoredPosition += pointerData.delta / GetComponentInParent<Canvas>().scaleFactor; 
    }


    
    
    
    
    private void OnItemIconEndDrag(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;

        Destroy(draggingItemWithoutBG); 
        draggingItemWithoutBG = null;

        GameObject targetSlot = null; 
        List<RaycastResult> results = GetRaycastResults(); 

        foreach (RaycastResult result in results)
        {
            if (result.gameObject.name == "ItemSlot") 
            {
                targetSlot = result.gameObject;
                break;
            }
        }

        
        if(targetSlot == null || targetSlot == beginDragSlot)
        {
            
            draggingItem.transform.SetParent(beginDragSlot.transform);
            (draggingItem.transform as RectTransform).anchoredPosition = Vector2.zero;

            
            return;
        }

        
        if(targetSlot.transform.childCount == 0)
        {
            
            draggingItem.transform.SetParent(targetSlot.transform);
            (draggingItem.transform as RectTransform).anchoredPosition = Vector2.zero;
            
            Player ownCharacter = bagSlotMap[beginDragSlot.gameObject]; 
            Player targetCharacter = bagSlotMap[targetSlot]; 
            UpdateLastItemIndexAndBagSlot(ownCharacter); 

            
            if (ownCharacter != targetCharacter)
            {
                UpdateLastItemIndexAndBagSlot(targetCharacter); 

                if (itemMap.ContainsKey(draggingItem))
                {
                    var item = itemMap[draggingItem];
                    ownCharacter.bagItems.Remove(item); 
                    targetCharacter.bagItems.Add(item); 
                }
            }
            
        }
        
        else
        {
            
            GameObject targetItem = targetSlot.transform.GetChild(0).gameObject;
            
            targetItem.transform.SetParent(beginDragSlot);
            (targetItem.transform as RectTransform).anchoredPosition = Vector2.zero;

            
            draggingItem.transform.SetParent(targetSlot.transform);
            (draggingItem.transform as RectTransform).anchoredPosition = Vector2.zero;

            Player ownCharacter = bagSlotMap[beginDragSlot.gameObject]; 
            Player targetCharacter = bagSlotMap[targetSlot]; 

            

            
            if (ownCharacter != targetCharacter)
            {
                if (itemMap.ContainsKey(draggingItem) && itemMap.ContainsKey(targetItem))
                {
                    var item = itemMap[draggingItem]; 
                    var swappedItem = itemMap[targetItem]; 

                    ownCharacter.bagItems.Remove(item); 
                    targetCharacter.bagItems.Add(item); 

                    targetCharacter.bagItems.Remove(swappedItem); 
                    ownCharacter.bagItems.Add(swappedItem); 
                }
            }
            
        }
    }

    
    
    
    
    private void OnItemIconPointerEnter(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        GameObject itemIcon = pointerData.pointerEnter.gameObject;
        if(itemIcon == null || !itemMap.ContainsKey(itemIcon))
        {
            return;
        }
        ItemBaseData item = itemMap[itemIcon];
        itemTip.transform.Find("ItemIcon").GetComponent<Image>().sprite = item.icon;
        itemTip.transform.Find("ItemName").GetComponent<TextMeshProUGUI>().text = item.itemName;

        if (item is EquipmentItemData)
        {
            EquipmentItemData equipmentItem = item as EquipmentItemData;
            string rarityStr = "";
            if (equipmentItem.rarity == Rarity.Common)
            {
                rarityStr = $"<color=white>品质:普通</color>";
            }
            else if (equipmentItem.rarity == Rarity.Uncommon)
            {
                rarityStr = $"<color=#00FF00>品质:优秀</color>";
            }
            else if (equipmentItem.rarity == Rarity.Rare)
            {
                rarityStr = $"<color=#00BFFF>品质:稀有</color>";
            }
            else if (equipmentItem.rarity == Rarity.Legendary)
            {
                rarityStr = $"<color=#9400D3>品质:传说</color>";
            }
            else if (equipmentItem.rarity == Rarity.Unique)
            {
                rarityStr = $"<color=#DAA520>品质:独特</color>";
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
        }
        else
        {
            itemTip.transform.Find("ItemValueAndWeight").GetComponent<TextMeshProUGUI>().text = $"价值: {item.value}   重量: {item.weight}";
        }
        itemTip.transform.Find("ItemDescription").GetComponent<TextMeshProUGUI>().text = item.description;

        itemTip.transform.position = itemIcon.transform.position + new Vector3(-100, -25);
        itemTip.SetActive(true);
    }

    
    
    
    
    private void OnItemIconPointerExit(BaseEventData data)
    {
        itemTip.SetActive(false);
    }

    
    
    
    
    private List<RaycastResult> GetRaycastResults()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current); 
        eventData.position = Input.mousePosition; 

        List<RaycastResult> results = new List<RaycastResult>(); 
        GraphicRaycaster raycaster = this.GetComponentInParent<GraphicRaycaster>(); 
        raycaster.Raycast(eventData, results); 

        return results;
    }

    
    
    
    
    
    public void AddItemToBag(Player character, ItemBaseData item)
    {
        IndividualBag characterBag = individualBagMap[character]; 
        for(int i = 0; i < characterBag.bagSlot.Count; i++)
        {
            if (characterBag.bagSlot[i].transform.childCount == 0)
            {
                
                GameObject itemIcon = Instantiate(itemImgPrefab, characterBag.bagSlot[i].transform);
                itemIcon.GetComponent<Image>().sprite = item.icon; 
                itemMap.Add(itemIcon, item); 

                
                EventTrigger trigger = itemIcon.GetComponent<EventTrigger>();
                AddEvent(trigger, EventTriggerType.PointerClick, OnItemIconClicked);
                AddEvent(trigger, EventTriggerType.BeginDrag, OnItemIconBeginDrag);
                AddEvent(trigger, EventTriggerType.Drag, OnItemIconDrag);
                AddEvent(trigger, EventTriggerType.EndDrag, OnItemIconEndDrag);
                AddEvent(trigger, EventTriggerType.PointerEnter, OnItemIconPointerEnter);
                AddEvent(trigger, EventTriggerType.PointerExit, OnItemIconPointerExit);

                
                if(i > characterBag.lastItemIndex)
                {
                    characterBag.lastItemIndex = i;
                    CheckAndUpdateBagSlot(character);
                }
                break;
            }
        }
        
    }

    
    
    
    
    
    public void RemoveItemFromBag(Player character, GameObject itemIcon)
    {
        character.bagItems.Remove(itemMap[itemIcon]); 
        itemMap.Remove(itemIcon); 
        DestroyImmediate(itemIcon);
        UpdateLastItemIndexAndBagSlot(character); 
    }

    
    
    
    private void HideAllClickedPanel()
    {
        equipmentItemClickedPanel.SetActive(false);
        magicItemClickedPanel.SetActive(false);
        consumableItemClickedPanel.SetActive(false);

        sortButtonClickedPanel.SetActive(false);
    }



    
    
    
    private void BindFixedButtons()
    {
        
        hideInventoryPanelButton.onClick.AddListener(OnHideInventoryPanelButtonClicked);

        
        partyInventoryPanelButton.onClick.AddListener(UpdatePartyInventoryPanelVisibility);

        
        filterAllButton.onClick.AddListener(OnFilterAllButtonClicked);
        filterEquipmentButton.onClick.AddListener(() => OnFilterButtonClicked(typeof(EquipmentItemData)));
        filterMagicButton.onClick.AddListener(() => OnFilterButtonClicked(typeof(MagicItemData)));
        filterConsumableButton.onClick.AddListener(() => OnFilterButtonClicked(typeof(ConsumableItemData)));

        
        sortButton.onClick.AddListener(OnSortButtonClicked);
        sortByTypeButton.onClick.AddListener(() => OnSortByButtonClicked("type"));
        sortByValueButton.onClick.AddListener(() => OnSortByButtonClicked("value"));
        sortByWeightButton.onClick.AddListener(() => OnSortByButtonClicked("weight"));

        
        equipButton = equipmentItemClickedPanel.transform.Find("EquipButton").GetComponent<Button>(); 
        equipButtonText = equipmentItemClickedPanel.transform.Find("EquipButton/Text (TMP)").GetComponent<TextMeshProUGUI>();
        equipButton.onClick.AddListener(OnEquipButtonClicked);
        equipmentItemClickedPanel.transform.Find("DropItemButton").GetComponent<Button>().onClick.AddListener(OnDropItemButtonClicked); 
        
        learnSkillButton = magicItemClickedPanel.transform.Find("LearnSkillButton").GetComponent<Button>(); 
        learnSkillButtonText = magicItemClickedPanel.transform.Find("LearnSkillButton/Text (TMP)").GetComponent<TextMeshProUGUI>();
        learnSkillButton.GetComponent<Button>().onClick.AddListener(OnLearnSkillButtonClicked);
        magicItemClickedPanel.transform.Find("DropItemButton").GetComponent<Button>().onClick.AddListener(OnDropItemButtonClicked); 
        
        consumeButton = consumableItemClickedPanel.transform.Find("ConsumeButton").GetComponent<Button>(); 
        consumeButtonText = consumableItemClickedPanel.transform.Find("ConsumeButton/Text (TMP)").GetComponent<TextMeshProUGUI>();
        consumeButton.GetComponent<Button>().onClick.AddListener(OnConsumeButtonClicked);
        consumableItemClickedPanel.transform.Find("DropItemButton").GetComponent<Button>().onClick.AddListener(OnDropItemButtonClicked); 
    }

    
    
    
    private void OnEquipButtonClicked()
    {
        
        if(clickedItem == null)
        {
            return;
        }
        if(GroupManager.Instance.leader == null)
        {
            return;
        }
        Player leader = GroupManager.Instance.leader; 
        Player clickedItemOwner = bagSlotMap[clickedItem.transform.parent.gameObject]; 
        EquipmentItemData item = itemMap[clickedItem] as EquipmentItemData;
        RemoveItemFromBag(clickedItemOwner, clickedItem); 
        leader.Equip(item); 
        HideAllClickedPanel();
    }

    
    
    
    private void OnLearnSkillButtonClicked()
    {
        if (GroupManager.Instance.leader == null)
        {
            return;
        }
        Player leader = GroupManager.Instance.leader; 
        Player clickedItemOwner = bagSlotMap[clickedItem.transform.parent.gameObject]; 
        if (SkillManager.Instance.LearnSkill(leader, (itemMap[clickedItem] as MagicItemData).magicItemSkill)) 
        {
            RemoveItemFromBag(clickedItemOwner, clickedItem); 
        }
        HideAllClickedPanel();
    }

    
    
    
    private void OnConsumeButtonClicked()
    {
        if (GroupManager.Instance.leader == null)
        {
            return;
        }
        Player leader = GroupManager.Instance.leader; 
        Player clickedItemOwner = bagSlotMap[clickedItem.transform.parent.gameObject]; 
        leader.Consume(itemMap[clickedItem] as ConsumableItemData); 
        RemoveItemFromBag(clickedItemOwner, clickedItem); 
        HideAllClickedPanel();
    }

    
    
    
    private void OnDropItemButtonClicked()
    {
        
        if (clickedItem == null)
        {
            return;
        }
        Player clickedItemOwner = bagSlotMap[clickedItem.transform.parent.gameObject]; 
        RemoveItemFromBag(clickedItemOwner, clickedItem); 
        HideAllClickedPanel();
    }

    
    
    
    
    
    private void OnSendButtonClicked(Player from, Player to)
    {
        AddItemToBag(to, itemMap[clickedItem]); 
        to.bagItems.Add(itemMap[clickedItem]);
        RemoveItemFromBag(from, clickedItem); 
        HideAllClickedPanel(); 
    }
    
    
    
    
    private void OnFilterAllButtonClicked()
    {
        HideAllClickedPanel();

        
        foreach (GameObject itemIcon in itemMap.Keys.ToListPooled())
        {
            itemMap.Remove(itemIcon);
            Destroy(itemIcon);
        }

        List<Player> members = GroupManager.Instance.partyMembers;
        for (int i = 0; i < members.Count; i++)
        {
            InitializeBagItemsOnUI(members[i]);
        }
    }

    
    
    
    
    private void OnFilterButtonClicked(Type type)
    {
        HideAllClickedPanel();

        
        foreach (GameObject itemIcon in itemMap.Keys.ToListPooled())
        {
            itemMap.Remove(itemIcon);
            Destroy(itemIcon);
        }

        List<Player> members = GroupManager.Instance.partyMembers;
        for(int i = 0; i < members.Count; i++)
        {
            InitializeBagItemsOnUI(members[i], type); 
        }
    }

    
    
    
    private void OnSortButtonClicked()
    {
        HideAllClickedPanel();

        
        if (sortButtonClickedPanel.activeSelf)
        {
            sortButtonClickedPanel.SetActive(false);
        }
        else
        {
            sortButtonClickedPanel.SetActive(true);
        }
    }

    
    
    
    
    private void OnSortByButtonClicked(string sortType)
    {
        HideAllClickedPanel();

        
        foreach (GameObject itemIcon in itemMap.Keys.ToListPooled())
        {
            itemMap.Remove(itemIcon);
            Destroy(itemIcon);
        }

        List<Player> members = GroupManager.Instance.partyMembers;
        for (int i = 0; i < members.Count; i++)
        {
            members[i].SortBagItems(sortType); 
            InitializeBagItemsOnUI(members[i]); 
        }
    }




    private void OnHideInventoryPanelButtonClicked()
    {
        HideAllClickedPanel();
        partyInventoryPanel.SetActive(false);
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
            if (result.gameObject.transform.IsChildOf(partyInventoryPanel.transform) && result.gameObject.GetComponentInChildren<Button>() &&
            result.gameObject!=partyInventoryPanel){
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
            bool anyPanelActive = equipmentItemClickedPanel.activeSelf || 
                                  magicItemClickedPanel.activeSelf || 
                                  consumableItemClickedPanel.activeSelf ||
                                  sortButtonClickedPanel.activeSelf;
            
            if (!CheckPointerOnPanel() && anyPanelActive)
            {
                HideAllClickedPanel();
            }
        }
    }
}

