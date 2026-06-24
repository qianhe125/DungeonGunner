using LitJson;
using System.IO;
using UnityEngine;
public  enum JsonType
{
    JsonUtility,

    LitJson,
}
public enum FilePath
{
    PersistentDataPath,

    StreamingAssetsPath,

    DataPath,
}

public class JsonManager : PersistentSingleton<JsonManager>
{
    /// <summary>
    /// 对数据进行存储
    /// </summary>
    /// <param name="data"></param>
    /// <param name="fileName"></param>
    /// <param name="type"></param>
    /// <exception cref="System.NotImplementedException"></exception>
    public void SaveData(object data,string fileName,JsonType type=JsonType.LitJson)
    {
        string path = Application.persistentDataPath + "/" + fileName + ".json";

        string jsonStr = type switch
        {
            JsonType.JsonUtility => JsonUtility.ToJson(data),
            JsonType.LitJson => JsonMapper.ToJson(data),
            _ => throw new System.NotImplementedException(),
        };
        File.WriteAllText(path, jsonStr);
        Debug.Log(Application.persistentDataPath + "/" + fileName+"------已保存成功");
    }
    /// <summary>
    /// 加载数据类,该类一定要有类的默认构造,查找的优先级是PersistentDataPath->StreamingAssetsPath->DataPath
    /// </summary>
    /// <typeparam name="T">想要加载的类名</typeparam>
    /// <param name="fileName">加载对象的文件名</param>
    /// <param name="type"></param>
    /// <returns></returns>
    public T LoadData<T>(string fileName, FilePath path,JsonType type = JsonType.LitJson) where T : new()
    {
        string pathStr = path switch
        {
            FilePath.PersistentDataPath => Application.persistentDataPath + "/" + fileName + ".json",
            FilePath.StreamingAssetsPath => Application.streamingAssetsPath + "/" + fileName + ".json",
            FilePath.DataPath => Application.dataPath + "/" + fileName + ".json",
            _ => throw new System.NotImplementedException(),
        };
        if (File.Exists(pathStr))
        {
            Debug.Log(pathStr + "------" + fileName + "加载成功");
        }
        else
        {
            Debug.LogError(pathStr + "------" + fileName + "加载失败");
        }
        
        string jsonStr=File.ReadAllText(pathStr);
        T data = type switch
        {
            JsonType.JsonUtility => JsonUtility.FromJson<T>(jsonStr),
            JsonType.LitJson => JsonMapper.ToObject<T>(jsonStr),
            _ => throw new System.NotImplementedException(),
        };
        return data;
    }
    public bool CheckData<T>(string fileName, FilePath path) where T : new()
    {
        string pathStr = path switch
        {
            FilePath.PersistentDataPath => Application.persistentDataPath + "/" + fileName + ".json",
            FilePath.StreamingAssetsPath => Application.streamingAssetsPath + "/" + fileName + ".json",
            FilePath.DataPath => Application.dataPath + "/" + fileName + ".json",
            _ => throw new System.NotImplementedException(),
        };
        if(File.Exists(pathStr))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
