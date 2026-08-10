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
    /// <summary>
    /// 保存为json文件
    /// </summary>
    /// <param name="data">保存对象</param>
    /// <param name="fileName">文件名</param>
    /// <param name="type">使用JsonUtility还是LitJson</param>
    public void SaveJson(object data,string fileName,JsonType type)
    {
        string path =Application.persistentDataPath + "/" + fileName+".json";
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

    /// <summary>
    /// 加载json文件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="fileName">文件名</param>
    /// <param name="type">使用JsonUtility还是LitJson</param>
    /// <returns></returns>
    public T LoadJson<T>(string fileName, JsonType type)where T : new() 
    {

        string path = Application.streamingAssetsPath + "/" + fileName + ".json";
        if(!File.Exists(path))
        {
            path = Application.persistentDataPath + "/" + fileName + ".json";
        }
        if (!File.Exists(path))
            return new T();

        T data = default(T);
        Debug.Log($"尝试加载路径：{path}");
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
