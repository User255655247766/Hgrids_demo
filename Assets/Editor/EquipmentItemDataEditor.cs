using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 装备信息编辑器窗口
/// </summary>
public class EquipmentItemDataEditor : OdinMenuEditorWindow
{
    CreateNewEquipmentItemData createNewEquipmentItemData; 

   
    [MenuItem("Tools/DataManger/Item Data/EquipmentItem Data")]
    private static void OpenWindow()
    {
        GetWindow<EquipmentItemDataEditor>().Show(); 
    }

    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (createNewEquipmentItemData != null)
        {
            DestroyImmediate(createNewEquipmentItemData.equipmentItemData); 
        }
    }

   
    protected override void OnBeginDrawEditors()
    {
        OdinMenuTreeSelection selected = this.MenuTree.Selection;

        SirenixEditorGUI.BeginHorizontalToolbar();
        {
            GUILayout.FlexibleSpace();

            if (SirenixEditorGUI.ToolbarButton("Delete Data"))
            {
                EquipmentItemData asset = selected.SelectedValue as EquipmentItemData;
                string path = AssetDatabase.GetAssetPath(asset);
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.SaveAssets();
            }
        }
        SirenixEditorGUI.EndHorizontalToolbar();
    }

  
    protected override OdinMenuTree BuildMenuTree()
    {
        OdinMenuTree tree = new OdinMenuTree();

        createNewEquipmentItemData = new CreateNewEquipmentItemData();
        tree.Add("Create New Data", createNewEquipmentItemData);
        tree.AddAllAssetsAtPath("EquipmentItem Data", "Assets/Data/ScriptableObjects/Item/", typeof(EquipmentItemData)); //AddAllAssetsAtPathɨ��ָ��·���µ�ָ��������Դ

        return tree;
    }
}


public class CreateNewEquipmentItemData
{
    
    [InlineEditor(ObjectFieldMode = InlineEditorObjectFieldModes.Hidden)]
    public EquipmentItemData equipmentItemData;

    public CreateNewEquipmentItemData()
    {
        equipmentItemData = ScriptableObject.CreateInstance<EquipmentItemData>();
        equipmentItemData.itemName = "New EquipmentItem Data";
    }

    [Button("Save Data")]
    private void SavaUnitData()
    {
        AssetDatabase.CreateAsset(equipmentItemData, "Assets/Data/ScriptableObjects/Item/" + equipmentItemData.itemName + ".asset");
        AssetDatabase.SaveAssets();
    }
}
