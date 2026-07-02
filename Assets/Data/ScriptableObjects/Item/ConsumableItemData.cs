using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ConsumableType
{
    [LabelText("治疗药水")]
    HealthPotion,
    [LabelText("法力药水")]
    ManaPotion,
    [LabelText("解毒药水")]
    Antidote,
    [LabelText("强化药水")]
    BuffPotion
}

/// <summary>
/// 消耗品ScriptableObject类
/// </summary>
[CreateAssetMenu(fileName = "New Consumable", menuName = "Item/Consumable")]
public class ConsumableItemData : ItemBaseData
{
    [BoxGroup("消耗品设置")]
    [LabelText("消耗品类型")]
    [ValueDropdown("GetConsumableTypeOptions")]
    public ConsumableType consumableType;

    [BoxGroup("消耗品设置")]
    [LabelText("恢复数值")]
    [Tooltip("治疗或恢复的数值")]
    public int healAmount = 0;

    [BoxGroup("消耗品设置")]
    [LabelText("持续时间（秒）")]
    public float duration = 0f;

    [BoxGroup("消耗品设置")]
    [LabelText("是否立即生效")]
    [Tooltip("True表示使用时立即生效")]
    public bool isInstant = true;

    [BoxGroup("消耗品设置")]
    [LabelText("作用目标")]
    [ValueDropdown("GetTargetOptions")]
    public string targetMode = "self";

    private ValueDropdownList<ConsumableType> GetConsumableTypeOptions()
    {
        return new ValueDropdownList<ConsumableType>
        {
            { "治疗药水", ConsumableType.HealthPotion },
        };
    }

    private ValueDropdownList<string> GetTargetOptions()
    {
        return new ValueDropdownList<string>
        {
            { "自身", "self" },
            { "友方目标", "ally" },
            { "全体友方", "all_allies" }
        };
    }
}