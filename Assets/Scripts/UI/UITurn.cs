using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class UITurn: MonoBehaviour
{
    private static UITurn instance;
    public static UITurn Instance => instance;

    [SerializeField] private float cooldown = 0.5f; 

    //public Button startAndEndTurnButton; 

    public GameObject turnPlayerPanel; 
    public Button endPlayerTurnButton; 
    public Button delayPlayerTurnButton; 
    public GameObject delayButtonTip; 

    public GameObject turnParticipantsObj; 
    public GameObject turnPortraitFrame; 
    public GameObject turnPortraitHpBarFill; 
    public GameObject turnSpliter; 
    public Color portraitFrameDefaultColor = new Color(150, 150, 150); 
    private GameObject spliter;
    public int MaxShowCount = 20; 
    public float portraitWidth = 70.0f; 
    public float spliterWidth = 24.0f; 
    public Vector2 hpBarFillPos = new Vector2(-28, -36); 
    private List<GameObject> turnPortraits = new List<GameObject>();
    private Dictionary<Player, List<GameObject>> portraitMap = new Dictionary<Player, List<GameObject>>(); 
    private Dictionary<Player, List<GameObject>> hpBarFillMap = new Dictionary<Player, List<GameObject>>(); 
    private Dictionary<GameObject, Player> characterMap = new Dictionary<GameObject, Player>(); 

    public float relayoutSpeed = 10.0f; 
    public bool relayouting = false; 
    public List<Image> actionPointBalls = new List<Image>(); 
    public Color defaultBall;
    public Color greenBall;
    public Color redBall;

    public GameObject turnMessagePanel; 
    public Image turnStartTipImg; 
    public TextMeshProUGUI turnStartTipText; 
    public TextMeshProUGUI turnCampTipText; 

    private void Awake() => instance = this;

    
    void Start()
    {
        
        // startAndEndTurnButton.GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f; 
        // startAndEndTurnButton.onClick.AddListener(OnClickStartAndEndTurnButton); 
        
        InitializeTurnPlayerPanel();
    }



    public void InitializeTurnUI()
    {
        ShowTurnMessagePanel();
        StartCoroutine(InitialiazeTurnPortraitUI());
    }

    
    
    
    public void UpdateWhenEndTurn()
    {
        StartCoroutine(SmoothEndTurnUI());
    }

    private IEnumerator SmoothEndTurnUI()
    {
        yield return new WaitWhile(() => relayouting);
        relayouting = true;

        turnParticipantsObj.SetActive(false);
        HideTurnPlayerPanel();
        HideTurnMessagePanel();

        for (int i = 0; i < turnPortraits.Count; i++)
        {
            Destroy(turnPortraits[i]);
        }
        turnPortraits.Clear();
        spliter = null;
        portraitMap.Clear();
        hpBarFillMap.Clear();
        characterMap.Clear();

        relayouting = false;
    }

    public void ShowTurnMessagePanel()
    {
        turnMessagePanel.SetActive(true);
    }

    
    public void ShowTurnStartTip()
    {
        StartCoroutine(SmoothShowAndHideTurnStartTip());
    }

    
    private IEnumerator SmoothShowAndHideTurnStartTip()
    {
        Color imgTargetColor = turnStartTipImg.color;
        turnStartTipImg.color -= new Color(0, 0, 0, 1);

        Color textTargetColor = turnStartTipText.color;
        turnStartTipText.color -= new Color(0, 0, 0, 1);

        turnStartTipImg.gameObject.SetActive(true);

        while (Mathf.Abs(1 - turnStartTipImg.color.a) > 0.1f)
        {
            turnStartTipImg.color = Color.Lerp(turnStartTipImg.color, imgTargetColor, Time.deltaTime * 10);
            turnStartTipText.color = Color.Lerp(turnStartTipText.color, textTargetColor, Time.deltaTime * 10);
            yield return null;
        }
        turnStartTipImg.color = imgTargetColor;
        turnStartTipText.color = textTargetColor;
        //
        
        yield return new WaitForSeconds(1.5f);

        Color imgColor_Copy = turnStartTipImg.color;
        Color textColor_Copy = turnStartTipText.color;
        imgTargetColor -= new Color(0, 0, 0, 1);
        textTargetColor -= new Color(0, 0, 0, 1);
        
        while(Mathf.Abs(turnStartTipImg.color.a - 0) > 0.1f)
        {
            turnStartTipImg.color = Color.Lerp(turnStartTipImg.color, imgTargetColor, Time.deltaTime * 15);
            turnStartTipText.color = Color.Lerp(turnStartTipText.color, textTargetColor, Time.deltaTime * 15);
            yield return null;
        }
        turnStartTipImg.gameObject.SetActive(false);
        
        turnStartTipImg.color = imgColor_Copy;
        turnStartTipText.color = textColor_Copy;
    }

  
    public void HideTurnMessagePanel()
    {
        turnMessagePanel.SetActive(false);
    }

 
    private void UpdateTurnCampTip(GameObject portrait)
    {
        if (characterMap[portrait].CompareTag("Player"))
        {
            turnCampTipText.text = "你的回合";
            turnCampTipText.color = Color.white;
        }
        else
        {
            turnCampTipText.text = "敌方回合";
            turnCampTipText.color = Color.red;
        }
    }

    public void ShowTurnPlayerPanel()
    {
        turnPlayerPanel.SetActive(true);
    }

  
    public void HideTurnPlayerPanel()
    {
        turnPlayerPanel.SetActive(false);
    }

  
    public void InitializeTurnPlayerPanel()
    {
        endPlayerTurnButton.onClick.AddListener(OnClickEndPlayerTurnButton); 
        delayPlayerTurnButton.onClick.AddListener(OnClickDelayPlayerTurnButton); 

        
        EventTrigger trigger = delayPlayerTurnButton.GetComponent<EventTrigger>();
        EventTrigger.Entry enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enterEntry.callback.AddListener((data) =>
        {
            if(delayButtonTip != null)
            {
                delayButtonTip.SetActive(true);
            }
        });
        EventTrigger.Entry exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exitEntry.callback.AddListener((data) =>
        {
            if (delayButtonTip != null)
            {
                delayButtonTip.SetActive(false);
            }
        });
        trigger.triggers.Add(enterEntry);
        trigger.triggers.Add(exitEntry);

        HideTurnPlayerPanel(); 
    }

    
    
    
    
    private IEnumerator InitialiazeTurnPortraitUI()
    {
        yield return new WaitWhile(() => relayouting);
        relayouting = true;

        turnParticipantsObj.SetActive(true);

        int participantsCount = Mathf.Min(TurnManager.Instance.participants.Count + TurnManager.Instance.nextTurnParticipants.Count, MaxShowCount); 
        Vector2 uiPos = new Vector2((participantsCount * portraitWidth + spliterWidth) * -0.5f + portraitWidth, 0); 
        
        int index = 1; 
        foreach(Player participant in TurnManager.Instance.participants)
        {
            CreatPortrait(participant, uiPos, index++);
            uiPos.x += portraitWidth;
            yield return null;
        }

        
        uiPos.x -= portraitWidth*0.5f;
        uiPos.x += spliterWidth*0.5f;
        spliter = Instantiate(turnSpliter);
        spliter.transform.SetParent(turnParticipantsObj.transform);
        (spliter.transform as RectTransform).anchoredPosition = uiPos;
        spliter.transform.localScale = Vector3.one;
        uiPos.x += spliterWidth*0.5f;
        uiPos.x += portraitWidth*0.5f;
        turnPortraits.Add(spliter);
        index++;

        foreach (Player participant in TurnManager.Instance.nextTurnParticipants)
        {
            CreatPortrait(participant, uiPos, index++);
            uiPos.x += portraitWidth;
            yield return null;
        }

        
        turnPortraits[0].transform.localScale = Vector3.one * 1.2f;
        if (characterMap[turnPortraits[0]].CompareTag("Player"))
        {
            turnPortraits[0].GetComponent<Image>().color = Color.white;
        }

        
        UpdateTurnCampTip(turnPortraits[0]);

        relayouting = false;
    }

    
    
    private void CreatPortrait(Player participant, Vector2 uiPos, int index)
    {
        GameObject portrait = Instantiate(turnPortraitFrame); 
        portrait.transform.SetParent(turnParticipantsObj.transform); 
        (portrait.transform as RectTransform).anchoredPosition = uiPos; 
        portrait.transform.localScale = Vector3.one; 
        
        portrait.transform.GetChild(0).GetComponent<Image>().sprite = participant.info.portrait; 

        GameObject hpBarFill = Instantiate(turnPortraitHpBarFill); 
        hpBarFill.transform.SetParent(portrait.transform);
        (hpBarFill.transform as RectTransform).anchoredPosition = hpBarFillPos;
        hpBarFill.transform.localScale = Vector3.one;
        hpBarFill.GetComponent<Image>().fillAmount = participant.info.hp / (participant.info.maxHp * 1.0f); 

        if (participant.CompareTag("Enemy"))
        {
            portrait.GetComponent<Image>().color = Color.red; 
        }
        if(index > MaxShowCount)
        {
            portrait.SetActive(false); 
        }
        else
        {
            portrait.SetActive(true);
        }
        turnPortraits.Add(portrait);

        
        if (!portraitMap.ContainsKey(participant))
        {
            portraitMap.Add(participant, new List<GameObject>()); 
        }
        portraitMap[participant].Add(portrait);

        if (!hpBarFillMap.ContainsKey(participant))
        {
            hpBarFillMap.Add(participant, new List<GameObject>());
        }
        hpBarFillMap[participant].Add(hpBarFill);

        if (!characterMap.ContainsKey(portrait))
        {
            characterMap.Add(portrait, participant);
        }
    }

    
    
    
    
    public void UpdateTurnPortrait(Player character)
    {
        StartCoroutine(SmoothUpdateTurnPortrait(character));
    }

    
    
    
    
    
    private IEnumerator SmoothUpdateTurnPortrait(Player character)
    {
        yield return new WaitWhile(() => relayouting);
        relayouting = true;

        if (portraitMap.ContainsKey(character))
        {
            StartCoroutine(SmoothDownAndHide(portraitMap[character][0], false));
            turnPortraits.Remove(portraitMap[character][0]);
            characterMap.Remove(portraitMap[character][0]);
            portraitMap[character].RemoveAt(0);
            hpBarFillMap[character].RemoveAt(0);
        }

        if (turnPortraits[0] != spliter) 
        {
            int participantsCount = Mathf.Min(turnPortraits.Count, MaxShowCount); 
            Vector2 uiPos = new Vector2((participantsCount * portraitWidth + spliterWidth) * -0.5f + portraitWidth, 0); 
            
            for (int i = 0; i < turnPortraits.Count; i++)
            {
                

                if (turnPortraits[i] == spliter)
                {
                    uiPos.x -= portraitWidth*0.5f;
                    uiPos.x += spliterWidth*0.5f;
                }
                if (i < turnPortraits.Count - 1)
                {
                    StartCoroutine(SmoothSlide(turnPortraits[i], uiPos, i + 1));
                }
                else
                {
                    yield return SmoothSlide(turnPortraits[i], uiPos, i + 1); 
                }
                if (turnPortraits[i] == spliter)
                {
                    uiPos.x += portraitWidth * 0.5f;
                    uiPos.x += spliterWidth*0.5f;
                }
                else
                {
                    uiPos.x += portraitWidth;
                }
            }
        }
        else 
        {
            
            int participantsCount = Mathf.Min(TurnManager.Instance.nextTurnParticipants.Count * 2, MaxShowCount); 
            Vector2 uiPos = new Vector2((participantsCount * portraitWidth + spliterWidth) * -0.5f + portraitWidth - spliterWidth, 0); 
            
            for (int i = 0; i < turnPortraits.Count; i++)
            {
                if (i != turnPortraits.Count - 1)
                {
                    StartCoroutine(SmoothSlide(turnPortraits[i], uiPos, i + 1));
                }
                else
                {
                    yield return SmoothSlide(turnPortraits[i], uiPos, i + 1); 
                }
                uiPos.x += portraitWidth;
            }
            uiPos = (turnPortraits[turnPortraits.Count - 1].transform as RectTransform).anchoredPosition + new Vector2(spliterWidth * 0.5f, 0);
            uiPos.x += portraitWidth * 0.5f;
            //uiPos = (turnPortraits[turnPortraits.Count - 1].transform as RectTransform).anchoredPosition + new Vector2(spliterWidth, 0);
            (spliter.transform as RectTransform).anchoredPosition = uiPos;
            turnPortraits.Remove(spliter);
            turnPortraits.Add(spliter);
            if(turnPortraits.Count > MaxShowCount)
            {
                spliter.SetActive(false);
            }
            else
            {
                spliter.SetActive(true);
            }
            // uiPos.x += portraitWidth;
            uiPos.x += portraitWidth * 0.5f;
            uiPos.x += spliterWidth * 0.5f;
            foreach(Player participant in TurnManager.Instance.nextTurnParticipants)
            {
                CreatPortrait(participant, uiPos, turnPortraits.Count + 1);
                uiPos.x += portraitWidth;
                yield return null;
            }
        }

        
        turnPortraits[0].transform.localScale = Vector3.one * 1.1f;
        if (characterMap[turnPortraits[0]].CompareTag("Player"))
        {
            turnPortraits[0].GetComponent<Image>().color = Color.white;
        }

        
        UpdateTurnCampTip(turnPortraits[0]);

        

        relayouting = false;
    }

    
    
    
    public void UpdateTurnPortraitAfterDelay()
    {
        StartCoroutine(SmoothUpdateTurnPortraitAfterDelay());
    }

    private IEnumerator SmoothUpdateTurnPortraitAfterDelay()
    {
        yield return new WaitWhile(() => relayouting);
        relayouting = true;

        int spliterIndex = turnPortraits.IndexOf(spliter); 
        
        GameObject delayProtrait = turnPortraits[0]; 
        delayProtrait.transform.localScale = Vector3.one;
        delayProtrait.GetComponent<Image>().color = portraitFrameDefaultColor;
        yield return SmoothSlide(delayProtrait, (delayProtrait.transform as RectTransform).anchoredPosition - new Vector2(0, 100), 1); 
        yield return SmoothSlide(delayProtrait, (turnPortraits[spliterIndex - 1].transform as RectTransform).anchoredPosition - new Vector2(0, 100), 1); 
        
        turnPortraits.Insert(spliterIndex, delayProtrait);
        turnPortraits.RemoveAt(0);

        
        int participantsCount = Mathf.Min(turnPortraits.Count, MaxShowCount); 
        Vector2 uiPos = new Vector2((participantsCount * portraitWidth + spliterWidth) * -0.5f + portraitWidth, 0); 
        
        for (int i = 0; i < turnPortraits.Count; i++)
        {
            if (turnPortraits[i] == spliter)
            {
                uiPos.x -= portraitWidth*0.5f;
                uiPos.x += spliterWidth*0.5f;
            }
            if (i != spliterIndex - 1)
            {
                StartCoroutine(SmoothSlide(turnPortraits[i], uiPos, i + 1));
            }
            else
            {
                yield return SmoothSlide(turnPortraits[i], uiPos, i + 1);
            }
            if (turnPortraits[i] == spliter)
            {
                uiPos.x += portraitWidth * 0.5f;
                uiPos.x += spliterWidth*0.5f;
            }else{
                uiPos.x += portraitWidth;
            }
        }

        
        turnPortraits[0].transform.localScale = Vector3.one * 1.1f;
        if (characterMap[turnPortraits[0]].CompareTag("Player"))
        {
            turnPortraits[0].GetComponent<Image>().color = Color.white;
        }

        
        UpdateTurnCampTip(turnPortraits[0]);

        relayouting = false;
    }

    
    
    
    
    public IEnumerator ResortNextTurnParticipantsPortraits()
    {
        yield return new WaitWhile(() => relayouting);
        relayouting = true;

        List<Player> participants = TurnManager.Instance.nextTurnParticipants; 
        List<GameObject> newParticipantsPortrait = new List<GameObject>(); 

        int spliterIndex = turnPortraits.IndexOf(spliter); 
        Vector2 uiPos = (spliter.transform as RectTransform).anchoredPosition + new Vector2(portraitWidth, 0); 
        int index = turnPortraits.IndexOf(spliter) + 1; 
        
        
        for (int i = turnPortraits.Count - 1; i >= index; i--)
        {
            turnPortraits.RemoveAt(i);
        }
        
        for (int i= 0; i < participants.Count; i++)
        {
            
            if (portraitMap.ContainsKey(participants[i]))
            {
                if(portraitMap[participants[i]].Count > 0)
                {
                    List<GameObject> portraits = portraitMap[participants[i]];
                    GameObject portrait = portraits[portraits.Count - 1];
    
                    yield return SmoothSlide(portrait, uiPos, index++);
                    turnPortraits.Add(portrait); 
                }
            }
            
            else
            {
                
                CreatPortrait(participants[i], uiPos - new Vector2(0, 100), index++);
                if (portraitMap.ContainsKey(participants[i]))
                {
                    List<GameObject> portraits = portraitMap[participants[i]];
                    newParticipantsPortrait.Add(portraits[portraits.Count - 1]);
                }
                yield return null;
            }
            uiPos.x += portraitWidth; 
        }
        
        if (newParticipantsPortrait.Count > 0)
        {
            
            for (int i = 0; i < newParticipantsPortrait.Count; i++)
            {
                GameObject portrait = newParticipantsPortrait[i];
                Vector2 pos = (portrait.transform as RectTransform).anchoredPosition;
                int indexOfPortrait = turnPortraits.IndexOf(portrait);
                if (i != newParticipantsPortrait.Count - 1)
                {
                    SmoothSlide(newParticipantsPortrait[i], pos + new Vector2(0, 100), indexOfPortrait);
                }
                else
                {
                    yield return SmoothSlide(newParticipantsPortrait[i], pos + new Vector2(0, 100), indexOfPortrait);
                }
            }
            
            int participantsCount = Mathf.Min(turnPortraits.Count, MaxShowCount); 
            uiPos = new Vector2((participantsCount * portraitWidth + spliterWidth) * -0.5f + portraitWidth, 0); 
            
            for (int i = 0; i < turnPortraits.Count; i++)
            {
                if (turnPortraits[i] == spliter)
                {
                    uiPos.x -= portraitWidth*0.5f;
                    uiPos.x += spliterWidth*0.5f;
                }
                if (i != turnPortraits.Count - 1)
                {
                    StartCoroutine(SmoothSlide(turnPortraits[i], uiPos, i + 1));
                }
                else
                {
                    yield return SmoothSlide(turnPortraits[i], uiPos, i + 1);
                }
                if (turnPortraits[i] == spliter)
                {
                    uiPos.x += portraitWidth * 0.5f;
                    uiPos.x += spliterWidth * 0.5f;
                }else{
                uiPos.x += portraitWidth;

                }
            }
        }
        relayouting = false;
    }

    
    private IEnumerator SmoothSlide(GameObject portrait, Vector2 targetPos, int index)
    {
        if (portrait == null)
        {
            yield break;
        }
        
        RectTransform rectTransform = portrait.transform as RectTransform;
        if (rectTransform == null)
        {
            yield break;
        }
        
        Vector2 nowPos = rectTransform.anchoredPosition;
        
        while (portrait != null && rectTransform != null && Vector2.Distance(nowPos, targetPos) > 3f)
        {
            nowPos = rectTransform.anchoredPosition;
            rectTransform.anchoredPosition = Vector2.Lerp(nowPos, targetPos, Time.deltaTime * relayoutSpeed);
            yield return null;
        }
        
        if (portrait != null && rectTransform != null)
        {
            rectTransform.anchoredPosition = targetPos;
            
            if (index > MaxShowCount)
            {
                portrait.SetActive(false); 
            }
            else
            {
                portrait.SetActive(true);
            }
        }
    }

    
    
    
    
    
    private IEnumerator SmoothDownAndHide(GameObject portrait, bool die)
    {
        if(portrait == null)
        {
            yield break;
        }

        Image portraitFrameImg = portrait.GetComponent<Image>();
        Color portraitFrameImgTargetColor = portraitFrameImg.color;
        portraitFrameImgTargetColor.a = 0;

        Image portraitImg = portrait.transform.GetChild(0).GetComponent<Image>();
        if (die)
        {
            portraitImg.color = Color.gray;
            yield return new WaitForSeconds(0.25f);
        }
        Color portraitImgTargetColor = portraitImg.color;
        portraitImgTargetColor.a = 0;

        Image hpBarFillImg = portrait.transform.GetChild(1).GetComponent<Image>();
        Color hpBarFillImgTargetColor = hpBarFillImg.color;
        hpBarFillImgTargetColor.a = 0;


        Vector2 nowPos = (portrait.transform as RectTransform).anchoredPosition;
        Vector2 targetPos = nowPos - new Vector2(0, 100);
        while(Vector2.Distance(nowPos, targetPos) > 3f)
        {
            nowPos = (portrait.transform as RectTransform).anchoredPosition;
            (portrait.transform as RectTransform).anchoredPosition = Vector2.Lerp(nowPos, targetPos, Time.deltaTime * relayoutSpeed);

            portraitFrameImg.color = Color.Lerp(portraitFrameImg.color, portraitFrameImgTargetColor, Time.deltaTime * relayoutSpeed);
            portraitImg.color = Color.Lerp(portraitImg.color, portraitImgTargetColor, Time.deltaTime * relayoutSpeed);
            hpBarFillImg.color = Color.Lerp(hpBarFillImg.color, hpBarFillImgTargetColor, Time.deltaTime * relayoutSpeed);

            yield return null;
        }
        (portrait.transform as RectTransform).anchoredPosition = targetPos;
        portraitFrameImg.color = portraitFrameImgTargetColor;
        portraitImg.color = portraitImgTargetColor;
        hpBarFillImg.color = hpBarFillImgTargetColor;

        Destroy(portrait);
    }


    
    
    
    public void RemoveParticipantPortrait(Player participant)
    {
        Debug.Log("RemoveParticipantPortrait");
        StartCoroutine(SmoothRemoveParticipantPortrait(participant));
    }

    private IEnumerator SmoothRemoveParticipantPortrait(Player participant)
    {
        yield return new WaitWhile(() => relayouting);
        relayouting = true;

        for (int i = 0; i < portraitMap[participant].Count; i++)
        {
            turnPortraits.Remove(portraitMap[participant][i]);
            if(i < 1)
            {
                StartCoroutine(SmoothDownAndHide(portraitMap[participant][i], true));
                yield return null;
            }
            else
            {
                yield return SmoothDownAndHide(portraitMap[participant][i], true);
            }
        }
        foreach(GameObject portrait in portraitMap[participant])
        {
            characterMap.Remove(portrait);
        }
        portraitMap.Remove(participant);
        hpBarFillMap.Remove(participant);

        
        int participantsCount = Mathf.Min(turnPortraits.Count, MaxShowCount); 
        Vector2 uiPos = new Vector2((participantsCount * portraitWidth + spliterWidth) * -0.5f + portraitWidth, 0); 
        
        for (int i = 0; i < turnPortraits.Count; i++)
        {
            if (turnPortraits[i] == spliter)
            {
                uiPos.x -= portraitWidth*0.5f;
                uiPos.x += spliterWidth*0.5f;
            }
            if(i < turnPortraits.Count - 1)
            {
                StartCoroutine(SmoothSlide(turnPortraits[i], uiPos, i + 1));
            }
            else
            {
                yield return null;
                yield return SmoothSlide(turnPortraits[i], uiPos, i + 1); 
            }

            if (turnPortraits[i] == spliter)
                {
                    uiPos.x += portraitWidth * 0.5f;
                    uiPos.x += spliterWidth * 0.5f;
                }else{
                uiPos.x += portraitWidth;

                }
        }

        relayouting = false;
    }

    
    
    
    
    public void UpdateTurnPortraitHpBarFill(Player participant)
    {
        if (CoroutineManager.Instance.TaskInGroupIsEmpty(participant.info.name + "hpBarUpdate"))
        {
            CoroutineManager.Instance.AddTask(SmoothUpdateHpBar(participant), participant.info.name + "hpBarUpdate");
            CoroutineManager.Instance.StartGroup(participant.info.name + "hpBarUpdate");
        }
        else
        {
            CoroutineManager.Instance.AddTask(SmoothUpdateHpBar(participant), participant.info.name + "hpBarUpdate");
        }
    }

    
    
    
    
    
    private IEnumerator SmoothUpdateHpBar(Player participant)
    {
        
        float targetFill = participant.info.hp / (participant.info.maxHp * 1.0f);

        List<Image> hpFillImg = new List<Image>();
        for(int i = 0; i < hpBarFillMap[participant].Count; i++)
        {
            hpFillImg.Add(hpBarFillMap[participant][i].GetComponent<Image>());
        }
        if(hpFillImg.Count == 0)
        {
            yield break;
        }

        while (Mathf.Abs(hpFillImg[0].fillAmount - targetFill) > 0.1f)
        {
            for(int i = 0; i < hpFillImg.Count; i++)
            {
                hpFillImg[i].fillAmount = Mathf.Lerp(hpFillImg[i].fillAmount, targetFill, Time.deltaTime * relayoutSpeed);
                yield return null;
            }
        }
        for (int i = 0; i < hpFillImg.Count; i++)
        {
            hpFillImg[i].fillAmount = targetFill;
        }
    }

    
    
    
    
    
    public void UpdateActionBall(float actorActionPoint, float acitonPointCost)
    {
        int actionPoint = Mathf.FloorToInt(actorActionPoint);
        int cost = Mathf.CeilToInt(acitonPointCost);
        int index = 0;
        for(; index < actionPoint && index < 6; index++)
        {
            actionPointBalls[index].color = greenBall; 
        }
        for(int i = index - 1; index - 1 - i < cost && i >= 0; i--)
        {
            actionPointBalls[i].color = redBall; 
        }
        for(int i = index; i < 6; i++)
        {
            actionPointBalls[i].color = defaultBall; 
        }
    }

    
    
    
    // private void OnClickStartAndEndTurnButton()
    // {
    //     endPlayerTurnButton.interactable = false; 
    //     Invoke(nameof(EnableButton), cooldown); 

    //     if (GroupManager.Instance == null || GroupManager.Instance.leader == null || TurnManager.Instance == null)
    //     {
    //         return;
    //     }
    //     if (GroupManager.Instance.leader.isTurn)
    //     {
    //         TurnManager.Instance.EndTurn();
    //     }
    //     else
    //     {
    //         TurnManager.Instance.StartTurn(new List<Player>() { GroupManager.Instance.leader }, true);
    //     }
    // }

    
    
    
    private void OnClickEndPlayerTurnButton()
    {
        endPlayerTurnButton.interactable = false;
        Invoke(nameof(EnableButton), cooldown);
        TurnManager.Instance.endPlayerTurn = true;
    }

    
    
    
    private void OnClickDelayPlayerTurnButton()
    {
        delayPlayerTurnButton.interactable = false;
        Invoke(nameof(EnableButton), cooldown);
        TurnManager.Instance.delayPlayerTurn = true;
    }

    
    
    
    private void EnableButton()
    {
        //startAndEndTurnButton.interactable = true;
        endPlayerTurnButton.interactable = true;
        delayPlayerTurnButton.interactable = true;
    }

    private void OnDestroy()
    {
        CancelInvoke();
    }
}

