using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;

public class CharacterDataEditor : OdinMenuEditorWindow
{
    NewData newData;
    [MenuItem("Tools/Data/Character Data")]
    private static void OpenWindow()
    {
        GetWindow<CharacterDataEditor>().Show();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (newData != null)
        {
            DestroyImmediate(newData.characterData);
        }
    }

    protected override void OnBeginDrawEditors()
    {
        OdinMenuTreeSelection selected = this.MenuTree.Selection;
        SirenixEditorGUI.BeginHorizontalToolbar();
        {
            GUILayout.FlexibleSpace();
            if (SirenixEditorGUI.ToolbarButton("删除数据"))
            {
                CharacterData data = selected.SelectedValue as CharacterData;
                string path = AssetDatabase.GetAssetPath(data);
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.SaveAssets();
            }
        }
        SirenixEditorGUI.EndHorizontalToolbar();
    }
    protected override OdinMenuTree BuildMenuTree()
    {
        OdinMenuTree tree = new OdinMenuTree();

        newData = new NewData();
        tree.Add("创建新的角色信息", newData);
        tree.AddAllAssetsAtPath("Character Data", "Assets/Data/ScriptableObjects/Player", typeof(CharacterData)); 
        return tree;
    } 
}

public class NewData
{
    [InlineEditor(ObjectFieldMode = InlineEditorObjectFieldModes.Hidden)]
    public CharacterData characterData;

    public NewData()
    {
        characterData = ScriptableObject.CreateInstance<CharacterData>();
        characterData.characterName = "New Charcter";
    }

    [Button("保存数据")]
    private void SaveData()
    {
        AssetDatabase.CreateAsset(characterData, "Assets/Data/ScriptableObjects/Player/" + characterData.characterName + ".asset");
        AssetDatabase.SaveAssets();
    }
}
