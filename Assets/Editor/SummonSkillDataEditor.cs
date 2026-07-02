using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class SummonSkillDataEditor : OdinMenuEditorWindow
{
    CreateNewSummonSkillData createNewSummonSkillData;

   
    [MenuItem("Tools/DataManger/Skill Data/SummonSkill Data")]
    private static void OpenWindow()
    {
        GetWindow<SummonSkillDataEditor>().Show(); 
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (createNewSummonSkillData != null)
        {
            DestroyImmediate(createNewSummonSkillData.summonSkillData); 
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
                SummonSkillData asset = selected.SelectedValue as SummonSkillData;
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

        createNewSummonSkillData = new CreateNewSummonSkillData();
        tree.Add("Create New Data", createNewSummonSkillData);
        tree.AddAllAssetsAtPath("SummonSkill Data", "Assets/Data/ScriptableObjects/Skill/", typeof(SummonSkillData)); //AddAllAssetsAtPathɨ��ָ��·���µ�ָ��������Դ

        return tree;
    }
}


public class CreateNewSummonSkillData
{
    [InlineEditor(ObjectFieldMode = InlineEditorObjectFieldModes.Hidden)]
    public SummonSkillData summonSkillData;

    public CreateNewSummonSkillData()
    {
        summonSkillData = ScriptableObject.CreateInstance<SummonSkillData>();
        summonSkillData.skillName = "New SummonSkill Data";
    }

    [Button("Save Data")]
    private void SavaUnitData()
    {
        AssetDatabase.CreateAsset(summonSkillData, "Assets/Data/ScriptableObjects/Skill/" + summonSkillData.skillName + ".asset");
        AssetDatabase.SaveAssets();
    }
}
