using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIParty : MonoBehaviour
{
    public static UIParty Instance;

    public GameObject portraitPrefab;
    public GameObject buffIconPrefab;

    public Vector2 startPos = Vector2.zero;
    private float relayoutingSpeed = 15.0f;
    public float portraitSpacing = 160.0f;
    public float groupSpacing = 30.0f;
    private Color followerColor = Color.gray;
    public Color highLightColor = Color.white;
    public Image bottomPortrait;
    private GameObject lastLeaderPortrait; 

    public Dictionary<Player, GameObject> portraitDic = new Dictionary<Player, GameObject>();

#region ui输入
    public bool relayouting = false;
    private Player draggingplayer;
#endregion
    void Start()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        followerColor = portraitPrefab.GetComponent<Image>().color;
        StartCoroutine(WaitForGroupsInit());
    }
    
    private IEnumerator WaitForGroupsInit()
    {
        yield return new WaitWhile(() => GroupManager.Instance == null || !GroupManager.Instance.groupsInitialized);
        yield return initPartyUI();
    }
    private IEnumerator initPartyUI()
    {
        Vector2 uipos = startPos;
        foreach(LinkedList<Player> group in GroupManager.Instance.groups)
        {
            if (group.Count == 0) continue;
            foreach (Player player in group)
            {
                CreatePortrait(player, uipos);
                uipos -= new Vector2(0, portraitSpacing);
                yield return null;
            }
            uipos -= new Vector2(0, groupSpacing);
        }
    }

    private void CreatePortrait(Player character, Vector2 pos)
    {   
        GameObject portrait = Instantiate(portraitPrefab);
        portrait.transform.SetParent(transform);
        (portrait.transform as RectTransform).anchoredPosition = pos;
        portrait.transform.localScale = Vector3.one;
        portrait.name = character.info.name + "_Portrait";
        portrait.transform.Find("Portrait").GetComponent<Image>().sprite = character.info.portrait;
        portraitDic.Add(character, portrait);
        Debug.Log("正在创建" + portrait.name + "头像");

        EventTrigger trigger = portrait.GetComponent<EventTrigger>();
        AddEvent(trigger, EventTriggerType.BeginDrag, OnBeginDrag);
        AddEvent(trigger, EventTriggerType.Drag, OnDrag);
        AddEvent(trigger, EventTriggerType.EndDrag, EndDrag);
        AddEvent(trigger, EventTriggerType.PointerClick, OnClick);

        if (character == GroupManager.Instance.leader)
        {
            lastLeaderPortrait = portrait;
            UpdateHighLight(character);
        }
    }
    private void AddEvent(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> action)
    {
        
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        
        entry.callback.AddListener((data) => action(data));
        trigger.triggers.Add(entry);
    }
    private void OnBeginDrag(BaseEventData data)
    {
        PointerEventData pointdata = data as PointerEventData;
        if (relayouting) return;
        draggingplayer = GetCharacterfromPortrait(pointdata.pointerDrag);
        if (draggingplayer != null && !draggingplayer.isTurn)
        {
            Debug.Log("更换leader" + draggingplayer.name);
            GroupManager.Instance.SwitchLeader(draggingplayer);
        }
    }
    private void OnDrag(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        if (relayouting && draggingplayer.isTurn)
        {
            return;
        }
        pointerData.pointerDrag.GetComponent<RectTransform>().anchoredPosition
        += pointerData.delta / GetComponentInParent<Canvas>().scaleFactor;
    }

    private void EndDrag(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        if (relayouting && draggingplayer.isTurn)
        {
            return;
        }
        Player target = null;
        List<RaycastResult> results = GetRaycastResults();
        foreach(RaycastResult result in results)
        {
            if (result.gameObject != portraitDic[draggingplayer])
            {
                target = GetCharacterfromPortrait(result.gameObject);
                break;
            }
        }
        UpdateGroups(target);
        StartCoroutine(Relayout());
    }
    private void OnClick(BaseEventData data)
    {
        PointerEventData pointerData = data as PointerEventData;
        if (relayouting) return;
        GameObject clickObj = pointerData.pointerCurrentRaycast.gameObject;
            //Debug.Log("点击更换leader" );
        Player character = GetCharacterfromPortrait(clickObj);
        if (character)
        {
            Debug.Log("点击更换leader" + character.name);
            GroupManager.Instance.SwitchLeader(character);
        }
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
    private Player GetCharacterfromPortrait(GameObject portrait)
    {
            return GroupManager.Instance.partyMembers.Find(c => 
                c.info.name + "_Portrait" == portrait.name
            );
        
    }

    public IEnumerator Relayout()
    {
        relayouting = true;
        Vector2 target = startPos;
        foreach (LinkedList<Player> group in GroupManager.Instance.groups)
        {
            if (group.Count == 0)
            {
                continue;
            }
            foreach (Player cha in group)
            {
                if (portraitDic.ContainsKey(cha))
                {
                    GameObject portrait = portraitDic[cha];
                    Vector2 nowpos = (portrait.transform as RectTransform).anchoredPosition;
                    while (Vector2.Distance(nowpos, target) > 0.5f)
                    {
                        nowpos = (portrait.transform as RectTransform).anchoredPosition;
                        (portrait.transform as RectTransform).anchoredPosition = Vector2.Lerp(
                            nowpos, target, relayoutingSpeed * Time.deltaTime
                        );
                        yield return null;
                    }
                    (portrait.transform as RectTransform).anchoredPosition = target;
                }
                else
                {
                    CreatePortrait(cha, target);
                    yield return null;
                }
                target -= new Vector2(0, portraitSpacing);
            }
            target -= new Vector2(0, groupSpacing);
        }
        relayouting = false;
    }
    public void ChangeBottomLeaderPortrait(Player leader)
    {
        bottomPortrait.sprite = leader.info.portrait;
    }

    private void UpdateGroups(Player targetChar)
    {
        if (targetChar != null)
        {

            GroupManager.Instance.MoveToGroup(draggingplayer, targetChar);
        }
        else
        {

            GroupManager.Instance.CreatNewGroup(draggingplayer);
        }
    }


    public void UpdateHighLight(Player character)
    {
        if (lastLeaderPortrait)
        {
            lastLeaderPortrait.GetComponent<Image>().color = followerColor;
        }

        if (character && portraitDic.ContainsKey(character))
        {
            GameObject obj = portraitDic[character];
            obj.GetComponent<Image>().color = highLightColor;
            lastLeaderPortrait = obj;
            ChangeBottomLeaderPortrait(character);
        }
    }
    
    //  private void UpdateHighlight(GameObject leaderGameObj)
    // {

    //     if(lastLeaderPortrait != null)
    //     {
    //         lastLeaderPortrait.GetComponent<Image>().color = followerColor;
    //     }
    //     leaderGameObj.GetComponent<Image>().color = highLightColor;
    //     lastLeaderPortrait = leaderGameObj;
    // }
}
