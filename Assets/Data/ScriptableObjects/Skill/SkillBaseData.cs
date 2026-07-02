using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 技能基类
/// </summary>
public class SkillBaseData : ScriptableObject
{
    [BoxGroup("技能信息", centerLabel: false)]
    [HorizontalGroup("技能信息/行1", Width = 0.5f)]
    public int id; //技能id

    [BoxGroup("技能信息")]
    [HorizontalGroup("技能信息/行1", Width = 0.5f)]
    [LabelText("技能名称")]
    public string skillName; //技能名称

    [BoxGroup("技能信息")]
    [HorizontalGroup("技能信息/行2", Width = 0.5f)]
    [LabelText("动画触发")]
    public string animationTriggerStr = ""; //技能触发的动画触发器


    [BoxGroup("技能信息")]
    [HorizontalGroup("技能信息/行2", Width = 0.5f)]
    [LabelText("学习等级")]
    public int learnLevel; //学习技能需要的等级

    [BoxGroup("技能信息")]
    [HorizontalGroup("技能信息/行3", Width = 0.5f)]
    [LabelText("冷却回合数")]
    public int cooldownTurns; //冷却回合数
    [HideInInspector]
    public int remainingTurns = 0; //冷却剩余回合数


    [BoxGroup("技能信息")]
    [HorizontalGroup("技能信息/行4", Width = 0.5f)]
    [LabelText("行动点消耗")]
    public int actionPointTakes; //技能消耗的行动点


    [BoxGroup("技能信息")]
    [PreviewField(80)]
    [HorizontalGroup("技能信息/行5", Width = 150), LabelText("图标")]
    public Sprite icon; //技能图标


    [TextArea]
    [BoxGroup("技能信息")]
    [HorizontalGroup("技能信息/行6")]
    [LabelText("效果描述")]
    public string description_Effects; //技能效果描述

    [TextArea]
    [BoxGroup("技能信息")]

    [HorizontalGroup("技能信息/行7")]
    [LabelText("背景描述")]
    public string description_BG; //技能背景描述
}
