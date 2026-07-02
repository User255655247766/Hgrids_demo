using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 召唤区域参数
/// </summary>
[System.Serializable]
public struct SummonAreaParams
{
    [HorizontalGroup("行1", Width = 0.5f), LabelText("召唤锚点")]
    [ValueDropdown("GetEffectAnchorOptions")]
    public EffectAnchorMode effectAnchor;

    [HorizontalGroup("行2", Width = 0.5f), LabelText("最大召唤距离")]
    public int maxDistance;
    [HorizontalGroup("行2", Width = 0.5f), LabelText("召唤范围半径")]
    public int radius;

    private ValueDropdownList<EffectAnchorMode> GetEffectAnchorOptions()
    {
        return new ValueDropdownList<EffectAnchorMode>
        {
            { "自身中心", EffectAnchorMode.selfCentered },
            { "可选择位置", EffectAnchorMode.selectableCentered }
        };
    }
}

/// <summary>
/// 召唤技能ScriptableObject类
/// </summary>
[CreateAssetMenu(fileName = "New SummonSkill", menuName = "Skill/SummonSkill")]
public class SummonSkillData : SkillBaseData
{
    [BoxGroup("召唤设置")]
    [HorizontalGroup("召唤设置/行1", Width = 0.5f), LabelText("召唤单位数量")]
    [Range(1, 10)]
    public int summonedUnitCount; 

    [BoxGroup("召唤设置")]
    [HorizontalGroup("召唤设置/行1", Width = 0.5f), LabelText("继承召唤者生命值")]
    [Tooltip("True时召唤单位会继承召唤者的生命值")]
    public bool inheritSummonerLifespan ; 
    
    [BoxGroup("召唤设置")]
    [InlineProperty]
    [HideLabel]
    public SummonAreaParams summonArea; 

    [BoxGroup("召唤设置")]
    [PreviewField(80)]
    [LabelText("召唤单位预制体")]
    public GameObject summonedUnitPrefab; 
}