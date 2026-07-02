using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHealthPoint : MonoBehaviour
{
    private static UIHealthPoint instance;
    public static UIHealthPoint Instance => instance;
    
    
    public Image leaderHpBarFill;
    public TextMeshProUGUI leaderHpBarInfo;
    public float hpUpdateSpeed = 3.0f;
    private Coroutine leaderHpUpdateCoroutine;

    
    public GameObject targetHpPanel;
    public Image targetHpBarFill;
    public TextMeshProUGUI targetHpBarInfo;
    public TextMeshProUGUI targetName;

    
    // public Transform buffParent; 
    // public GameObject buffIconPrefab; 

    private void Awake() => instance = this;


    
    void Start()
    {
        leaderHpUpdateCoroutine = StartCoroutine(InitializeLeaderHpBar());
        HideTargetHpPanel();
    }

   

    
    public IEnumerator InitializeLeaderHpBar()
    {
        yield return new WaitWhile(() =>GroupManager.Instance == null || GroupManager.Instance.leader == null||leaderHpBarInfo==null);

        Player leader = GroupManager.Instance.leader;
        if (leaderHpBarInfo != null)
    {
        leaderHpBarInfo.text = $"{leader.info.hp} / {leader.info.maxHp}";
        Debug.Log("设置了 leaderHpBarInfo.text");
    }
    else
    {
        Debug.LogWarning("leaderHpBarInfo 为 null");
    }
        Debug.Log(leader.name + " " + leaderHpBarInfo.text);

        float targetFill = leader.info.hp / (leader.info.maxHp * 1.0f);
        leaderHpBarFill.fillAmount = targetFill;
    }


    
    
    
    public void UpdateLeaderHpBar()
    {
        if(leaderHpUpdateCoroutine != null)
        {
            StopCoroutine(leaderHpUpdateCoroutine);
        }
        leaderHpUpdateCoroutine = StartCoroutine(SmoothUpdateLeaderHpBar(GroupManager.Instance.leader));
    }

    private IEnumerator SmoothUpdateLeaderHpBar(Player leader)
    {
        
        leaderHpBarInfo.text = $"{leader.info.hp} / {leader.info.maxHp}";
        
        float targetFill =  leader.info.hp / (leader.info.maxHp * 1.0f);
        while(Mathf.Abs(leaderHpBarFill.fillAmount - targetFill) > 0.01f)
        {
            leaderHpBarFill.fillAmount = Mathf.Lerp(leaderHpBarFill.fillAmount, targetFill, Time.deltaTime * hpUpdateSpeed);
            yield return null;
        }
        leaderHpBarFill.fillAmount = targetFill;
    }

    
    
    
    public void ChangeLeaderHpBar()
    {
        if (leaderHpUpdateCoroutine != null)
        {
            StopCoroutine(leaderHpUpdateCoroutine);
        }
        leaderHpUpdateCoroutine = StartCoroutine(SmoothChangeLeaderHpBar(GroupManager.Instance.leader));
    }
    
    private IEnumerator SmoothChangeLeaderHpBar(Player leader)
    {
        if(leader!=null)
            leaderHpBarInfo.text = $"{leader.info.hp} / {leader.info.maxHp}";
        Debug.Log(leader.name + "的当前血量为: " + leaderHpBarInfo.text);
        
        float targetFill = leader.info.hp / (leader.info.maxHp * 1.0f);
        leaderHpBarFill.fillAmount = targetFill;
        yield return null;
    }

    
    
    
    
    public void ShowTargetHpPanel(Player target)
    {
        targetHpPanel.SetActive(true);
        
        targetName.text = target.info.name;
        
        int currentHp = Mathf.Max(0, target.info.hp);
        targetHpBarInfo.text = $"{currentHp} / {target.info.maxHp}";
        
        float targetFill = currentHp / (target.info.maxHp * 1.0f);
        targetHpBarFill.fillAmount = targetFill;

        
        //InitializeBuffIconOnTarget(target);
    }

    
    
    
    // private void InitializeBuffIconOnTarget(Player target)
    // {
        
    //     for (int i = buffParent.childCount - 1; i >= 0; i--)
    //     {
    //         Destroy(buffParent.GetChild(i).gameObject);
    //     }
        
    //     // foreach (Buff buff in target.buffs)
    //     // {
    //     //     GameObject buffIcon = Instantiate(buffIconPrefab, buffParent); 
    //     //     buffIcon.transform.Find("BuffIcon").GetComponent<Image>().sprite = buff.buffIcon; 
    //     //     buffIcon.transform.Find("BuffRemainMask").GetComponent<Image>().fillAmount = buff.remainingTurns / (buff.durationTurns * 1.0f); 
    //     // }
    // }


    
    
    
    public void HideTargetHpPanel()
    {
        if(targetHpPanel)
        targetHpPanel.SetActive(false);
    }
}

