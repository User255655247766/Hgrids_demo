using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class ItemBaseData : ScriptableObject
{
    [BoxGroup("物品信息", centerLabel: false)]
    [HorizontalGroup("物品信息/行1", Width = 0.5f)]
    public int id;
    [BoxGroup("物品信息")]
    [HorizontalGroup("物品信息/行2", Width = 0.5f)]
    [LabelText("物品名称")]
    public string itemName;

    [BoxGroup("物品信息")]
    [HorizontalGroup("物品信息/行3", Width = 0.5f)]
    [LabelText("价值")]
    public float value; //物品价值 

    [BoxGroup("物品信息")]
    [HorizontalGroup("物品信息/行4", Width = 0.5f)]
    [LabelText("重量")]
    public float weight; //物品重量 

    [BoxGroup("物品信息")]
    [PreviewField(80)]
    [HorizontalGroup("物品信息/行5", Width = 150), LabelText("图标")]
    public Sprite icon;

    [BoxGroup("物品信息")]
    [PreviewField(80)]
    [HorizontalGroup("物品信息/行5", Width = 150), LabelText("无背景图标")]
    public Sprite iconWithoutBG; 
    
    [BoxGroup("物品信息")] 
    [TextArea] 
    [HorizontalGroup("物品信息/行6")] 
    [LabelText("物品描述")] 
    public string description; 
}
