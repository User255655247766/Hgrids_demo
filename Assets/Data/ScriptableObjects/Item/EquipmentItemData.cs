using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Sirenix.OdinInspector;
[CreateAssetMenu(fileName = "New Equipment", menuName = "Item/Equipment")]
public class EquipmentItemData : ItemBaseData
{
    [BoxGroup("装备信息", centerLabel: false)]
    [HorizontalGroup("装备信息/装备类型", Width = 0.5f)]
    [LabelText("装备类型")]
    [ValueDropdown("GetEquipmentTypeOptions")]
    public EquipmentType type;
    [HorizontalGroup("装备信息/装备类型", Width = 0.5f)]
    [LabelText("装备品质")]
    [ValueDropdown("GetRarityOptions")]
    public Rarity rarity;

    [BoxGroup("装备信息/属性加值", centerLabel: false)]
    [HorizontalGroup("装备信息/属性加值/行1", Width = 0.5f)]
    [LabelText("最大生命值")]
    public int maxHpModifier = 0;
    [HorizontalGroup("装备信息/属性加值/行1", Width = 0.5f)]
    [LabelText("攻击距离")]
    public int attackDistanceModifier = 0;

    [HorizontalGroup("装备信息/属性加值/行2", Width = 0.5f)]
    [LabelText("力量")]
    public int strengthModifier = 0;
    [HorizontalGroup("装备信息/属性加值/行2", Width = 0.5f)]
    [LabelText("灵巧")]
    public int finesseModifier = 0;
    [HorizontalGroup("装备信息/属性加值/行3", Width = 0.5f)]
    [LabelText("智力")]
    public int intelligenceModifier = 0;
    [HorizontalGroup("装备信息/属性加值/行3", Width = 0.5f)]
    [LabelText("体质")]
    public int constitutionModifier = 0;
    [HorizontalGroup("装备信息/属性加值/行4", Width = 0.5f)]
    [LabelText("魅力")]
    public int charismaModifier = 0;
    [HorizontalGroup("装备信息/属性加值/行4", Width = 0.5f)]
    [LabelText("感知")]
    public int witsModifier = 0;

    // [HorizontalGroup("装备信息/属性加/行5", Width = 0.5f)]
    // [LabelText("伤害骰子个数")]
    // public int damageDiceCountModifier = 0;
    // [HorizontalGroup("装备信息/属性加/行5", Width = 0.5f)]
    // [LabelText("伤害骰子面数")]
    // public int damageDiceSidesModifier = 0;

    [HorizontalGroup("装备信息/属性加值/行5", Width = 0.5f)]
    [LabelText("护甲等级")]
    public int armorClassModifier = 0;
    
    [HorizontalGroup("装备信息/属性加值/行5", Width = 0.5f)]
    [LabelText("先攻")]
    public int initiativeModifier = 0;
    
    [HorizontalGroup("装备信息/属性加值/行6",Width = 0.5f)]
    [LabelText("速度")]
    public float speedModifier = 0;

    // [BoxGroup("附加Buff")]
    // [LabelText("Buff列表")]
    // public List<Buff> equipmentItemBuffs;
    
    [HorizontalGroup("装备信息/属性加值/行7", Width = 0.5f)]
    [LabelText("基础伤害加值")]
    public int baseDamageModifier = 0;

    [HorizontalGroup("装备信息/属性加值/行7", Width = 0.5f)]
    [LabelText("伤害浮动加值")]
    public float damageVarianceModifier = 0f;

    public int damageDiceCountModifier => baseDamageModifier;          
    public int damageDiceSidesModifier => Mathf.RoundToInt(damageVarianceModifier * 100);   
    [BoxGroup("附加技能")]
    [LabelText("技能列表")]
    public List<SkillBaseData> equipmentItemSkills;

    [LabelText("模型")]
    public GameObject model;
    [LabelText("武器类型")]
    [ValueDropdown("GetWeaponTypeOptions")]
    public WeaponType weaponType;

    private ValueDropdownList<WeaponType> GetWeaponTypeOptions()
    {
        return new ValueDropdownList<WeaponType>
        {
            { "剑", WeaponType.Sword },
            { "弓", WeaponType.Bow },
            { "法杖", WeaponType.Staff }
        };
    }

    private ValueDropdownList<EquipmentType> GetEquipmentTypeOptions()
    {
        return new ValueDropdownList<EquipmentType>
        {
            { "头盔", EquipmentType.Helmet },
            { "胸甲", EquipmentType.Chest },
            { "手套", EquipmentType.Glowes },
            { "腰带", EquipmentType.Belt },
            { "靴子", EquipmentType.Boots },
            { "项链", EquipmentType.Amulet },
            { "戒指", EquipmentType.Ring },
            { "裤腿", EquipmentType.Leggings },
            { "武器", EquipmentType.Weapon }
        };
    }

    private ValueDropdownList<Rarity> GetRarityOptions()
    {
        return new ValueDropdownList<Rarity>
        {
            { "普通", Rarity.Common },
            { "不常见", Rarity.Uncommon },
            { "稀有", Rarity.Rare },
            { "传奇", Rarity.Legendary },
            { "独特", Rarity.Unique }
        };
    }
}


public enum EquipmentType
{
    Helmet,
    Chest,
    Glowes,
    Belt,
    Boots,
    Amulet,
    Ring,
    Leggings,
    Weapon
}

public enum WeaponType
{
    Sword,
    Bow,
    Staff
}

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Legendary,
    Unique
}