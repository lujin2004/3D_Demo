using LitJson;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum JsonType
{
    JsonUtility,
    LitJson
}
public class JsonMgr : BaseManager<JsonMgr>
{
    public void SaveJson(object data,string fileName,JsonType type)
    {
        string path =Application.persistentDataPath + "/" + fileName;
        string json = "";
        switch (type)
        {
            case JsonType.JsonUtility:
                json = JsonUtility.ToJson(data);
                break;
            case JsonType.LitJson:
                json= JsonMapper.ToJson(data);
                break;
        }
        File.WriteAllText(path, json);
    }

    public T LoadJson<T>(string fileName, JsonType type)where T : new() 
    {

        string path = Application.streamingAssetsPath + "/" + fileName;
        if(File.Exists(path))
        {
            path = Application.persistentDataPath + "/" + fileName;
        }
        if (File.Exists(path))
            return new T();

        T data = default(T);
        string jsonStr=File.ReadAllText(path);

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
