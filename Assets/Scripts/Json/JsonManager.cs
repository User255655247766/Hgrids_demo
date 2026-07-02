using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System.IO;

public class JsonManager
{
    private static JsonManager instance = new JsonManager();
    public static JsonManager Instance => instance;

    public void SaveData(object data, string filename, PathType pathType, JsonType type = JsonType.LitJson)
    {
        string pathstr = "";
        if (pathType == PathType.Streaming)
        {
            pathstr = Application.streamingAssetsPath + "/" + filename + ".json";

        }
        else if (pathType == PathType.Persistent)
        {
            pathstr = Application.persistentDataPath + "/" + filename + ".json";
        }

        string jsonstr = "";
        switch (type)
        {
            case JsonType.JsonUtility:
                jsonstr = JsonUtility.ToJson(data, true);
                break;
            case JsonType.LitJson:
                jsonstr = JsonMapper.ToJson(data);
                break;
        }
        File.WriteAllText(pathstr, jsonstr);
    }
    

    public T LoadData<T>(string fileName, PathType pathType, JsonType type = JsonType.LitJson) where T : new()
    {
        
        
        
        string pathStr = "";
        if (pathType == PathType.Streaming)
        {
            pathStr = Application.streamingAssetsPath + "/" + fileName + ".json";
        }
        else if (pathType == PathType.Persistent)
        {
            pathStr = Application.persistentDataPath + "/" + fileName + ".json";
        }

        
        string jsonStr = File.ReadAllText(pathStr);
        
        T data = default(T);
        switch (type)
        {
            case JsonType.JsonUtility:
                data = JsonUtility.FromJson<T>(jsonStr);
                break;
            case JsonType.LitJson:
                data = JsonMapper.ToObject<T>(jsonStr);
                break;
        }
        
        return data;
    }

}
public enum JsonType
{
    JsonUtility,
    LitJson
}




public enum PathType
{
    Streaming,
    Persistent
}

