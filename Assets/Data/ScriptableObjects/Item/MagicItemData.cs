using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 魔法物品ScriptableObject类
/// </summary>
[CreateAssetMenu(fileName = "New Equipment", menuName = "RPG/Item/Magic")]
public class MagicItemData : ItemBaseData
{
    [BoxGroup("学习技能")]
    [LabelText("技能")]
    public SkillBaseData magicItemSkill;
}
