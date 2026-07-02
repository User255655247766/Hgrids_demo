using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 技能释放方式
/// </summary>
public enum EffectAnchorMode
{
    selfCentered, 
    selectableCentered, 
}

/// <summary>
/// 影响目标范围
/// </summary>
public enum EffectTargetingPattern
{
    SingleTarget, 
    CircleAOE, 
    ConeAOE, 
    LineAOE 
}


/// <summary>
/// 技能影响目标类型
/// </summary>
[System.Serializable]
public struct EffectAreaParams
{
    [HorizontalGroup("行1"), LabelText("技能释放方式")]
    [ValueDropdown("GetEffectAnchorOptions")]
    public EffectAnchorMode effectAnchor;
    
    [HorizontalGroup("行1"), LabelText("影响范围")]
    [ValueDropdown("GetTargetingPatternOptions")]
    public EffectTargetingPattern targetingPattern;

    [HorizontalGroup("行2", Width = 0.33f), LabelText("最大释放距离")]
    public int maxDistance;
    [HorizontalGroup("行2", Width = 0.33f), LabelText("最大范围半径")]
    public int radius;
    [HorizontalGroup("行3", Width = 0.33f), LabelText("最大宽度")]
    public int width;

    [BoxGroup("技能影响目标")]
    [HorizontalGroup("技能影响目标/行1", Width = 0.33f), LabelText("自身")]
    public bool affectSelf;
    [HorizontalGroup("技能影响目标/行1", Width = 0.33f), LabelText("友方阵营")]
    public bool affectSelfCamp;
    [HorizontalGroup("技能影响目标/行1", Width = 0.33f), LabelText("敌方阵营")]
    public bool affectOppositeCamp;

    private ValueDropdownList<EffectAnchorMode> GetEffectAnchorOptions()
    {
        return new ValueDropdownList<EffectAnchorMode>
        {
            { "自身中心", EffectAnchorMode.selfCentered },
            { "可选择位置", EffectAnchorMode.selectableCentered }
        };
    }

    private ValueDropdownList<EffectTargetingPattern> GetTargetingPatternOptions()
    {
        return new ValueDropdownList<EffectTargetingPattern>
        {
            { "单体目标", EffectTargetingPattern.SingleTarget },
            { "圆形范围", EffectTargetingPattern.CircleAOE },
            { "锥形范围", EffectTargetingPattern.ConeAOE },
            { "直线范围", EffectTargetingPattern.LineAOE }
        };
    }
}

[CreateAssetMenu(fileName = "New EffectApplicationSkill", menuName = "Skill/EffectApplicationSkill")]
public class EffectApplicationSkillData : SkillBaseData
{
    
    [LabelText("技能基础伤害")]
    public int skillBaseDamage = 10;

    [LabelText("技能伤害浮动百分比")]
    [Range(0f, 0.5f)]
    public float skillDamageVariance = 0.2f;


    public int damageDiceCount => skillBaseDamage;
    public int damageDiceSides => Mathf.RoundToInt(skillDamageVariance * 100);
    
    [HorizontalGroup("技能设置/行2")]
    [LabelText("技能是否移动到目标位置")]
    public bool shouldMoveToTarget = false;

    [BoxGroup("技能设置/影响范围")]
    [LabelText("范围参数")]
    public EffectAreaParams effectArea;

    // [BoxGroup("Buff")]
    // [LabelText("Buff")]
    // public List<Buff> applicateBuffs;
}