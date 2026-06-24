using Sirenix.OdinInspector;
using UnityEngine;
/// <summary>
/// 更方便的继承Mono的基类
/// </summary>
/// <typeparam name="T"></typeparam>
public class SerializedSingleton<T> : SerializedMonoBehaviour where T:SerializedMonoBehaviour
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<T>();
            }
            return instance;
        }
    }

    protected SerializedSingleton() { }
}
