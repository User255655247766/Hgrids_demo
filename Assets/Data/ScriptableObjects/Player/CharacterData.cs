using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "New CharacterData", menuName = "CharacterData")]
public class CharacterData : SerializedScriptableObject
{
    [BoxGroup("基本信息")]
    [HorizontalGroup("基本信息/名称",Width =0.5f)]
    [LabelText("角色名称")]
    [LabelWidth(100)]
    public string characterName;

    [BoxGroup("基本信息")]
    [HorizontalGroup("基本信息/图片行",Width =125),LabelText("头像")]
    [PreviewField(120)]
    public Sprite portrait;

    [BoxGroup("基本信息")]
    [HorizontalGroup("基本信息/图片行",Width =125),LabelText("立绘")]
    [PreviewField(120),HideLabel]
    public Sprite bustPortrait;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行1")]
    [LabelText("等级")]
    [LabelWidth(60)]
    public int level = 1;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行1")]
    [LabelText("最大HP")]
    [LabelWidth(60)]
    public int maxHp = 5;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行1")]
    [LabelText("当前HP")]
    [LabelWidth(60)]
    public int hp = 5;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行2")]
    [LabelText("力量")]
    [LabelWidth(60)]
    public int strength = 8;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行2")]
    [LabelText("灵巧")]
    [LabelWidth(60)]
    public int finesse = 8;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行2")]
    [LabelText("智力")]
    [LabelWidth(60)]
    public int intelligence = 8;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行3")]
    [LabelText("体质")]
    [LabelWidth(60)]
    public int constitution = 8;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行3")]
    [LabelText("魅力")]
    [LabelWidth(60)]
    public int charisma = 8;

    [BoxGroup("属性参数")]
    [HorizontalGroup("属性参数/行3")]
    [LabelText("感知")]
    [LabelWidth(60)]
    public int wits = 8;

    [BoxGroup("移动参数")]
    [HorizontalGroup("移动参数/行1")]
    [LabelText("行走速度")]
    [LabelWidth(80)]
    public float walkSpeed;

    [BoxGroup("移动参数")]
    [HorizontalGroup("移动参数/行1")]
    [LabelText("奔跑速度")]
    [LabelWidth(80)]
    public float runSpeed;

    [BoxGroup("移动参数")]
    [HorizontalGroup("移动参数/行1")]
    [LabelText("转向速度")]
    [LabelWidth(80)]
    public float rotateSpeed;

    [BoxGroup("位置信息")]
    [HorizontalGroup("位置信息/行1")]
    [LabelText("Q")]
    [LabelWidth(20)]
    public int q;

    [BoxGroup("位置信息")]
    [HorizontalGroup("位置信息/行1")]
    [LabelText("R")]
    [LabelWidth(20)]
    public int r;

    [BoxGroup("位置信息")]
    [HorizontalGroup("位置信息/行1")]
    [LabelText("高度")]
    [LabelWidth(60)]
    public int heightOrder;

    [BoxGroup("位置信息")]
    [HorizontalGroup("位置信息/行1")]
    [LabelText("S")]
    [LabelWidth(20)]
    [ReadOnly]
    [ShowInInspector]
    public int s => -q - r;

    [BoxGroup("战斗参数")]
    [HorizontalGroup("战斗参数/行1")]
    [LabelText("攻击距离")]
    [LabelWidth(60)]
    public int attackDistance = 1;

    [BoxGroup("战斗参数")]
    [HorizontalGroup("战斗参数/行1")]
    [LabelText("护甲等级")]
    [LabelWidth(60)]
    public int armorClass = 10;

    [BoxGroup("战斗参数")]
    [HorizontalGroup("战斗参数/行2")]
    [LabelText("先攻")]
    [LabelWidth(60)]
    public int initiative = 1;

    [BoxGroup("战斗参数")]
    [HorizontalGroup("战斗参数/行2")]
    [LabelText("行动点数")]
    [LabelWidth(60)]
    public float actionPoint = 0;

    [BoxGroup("战斗参数")]
    [HorizontalGroup("战斗参数/行3")]
    [LabelText("攻击类型")]
    [LabelWidth(60)]
    [ValueDropdown("GetAttackTypeOptions")]
    
    public AttackType attackType = AttackType.strength;

    [BoxGroup("战斗参数")]
    [HorizontalGroup("战斗参数/行3")]
    [LabelText("熟练加值")]
    [LabelWidth(60)]
    public int proficiency = 0;

    private ValueDropdownList<AttackType> GetAttackTypeOptions()
    {
        return new ValueDropdownList<AttackType>
        {
            { "力量", AttackType.strength },
            { "灵巧", AttackType.finesse },
            { "智力", AttackType.intelligence }
        };
    }
}

public enum AttackType
{
    strength,       // 物理攻击
    finesse,        // 敏捷攻击
    intelligence   // 魔法攻击
}