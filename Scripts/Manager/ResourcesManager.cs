using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

/// <summary>
/// Addressable资源的加载中心
/// </summary>
public class ResourcesManager : PersistentSingleton<ResourcesManager>
{
    /// <summary>
    /// 不用传递函数委托的参数类型,得到加载好的对象
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="address"></param>
    public async Task<T> LoadResources<T>(string address)
    {
        var op = Addressables.LoadAssetAsync<T>(address);
        await op.Task;
        return op.Result;
    }
    /// <summary>
    /// 传递函数委托的参数类型,在内部执行委托
    /// </summary>
    /// <typeparam name="T">泛型约束</typeparam>
    /// <param name="address">地址名</param>
    /// <param name="action">对加载出来的物体的操作</param>
    public async void LoadResources<T>(string address, UnityAction<T> action)
    {
        var op = Addressables.LoadAssetAsync<T>(address);
        while (op.Status != AsyncOperationStatus.Succeeded)
        {
            await op.Task;
        }
        action?.Invoke(op.Result);
    }
    /// <summary>
    /// 不用传递函数委托的参数类型,得到加载好的带有该标签的对象
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="label"></param>
    /// <returns></returns>
    public static async Task<List<T>> LoadResourcesByLabel<T>(string label) where T : UnityEngine.Object
    {
        var op = Addressables.LoadAssetsAsync<T>(label, null);
        while (op.Status != AsyncOperationStatus.Succeeded)
        {
            await op.Task;
        }
        return new List<T>(op.Result); 
    }
    /// <summary>
    /// 传递所有带有该参数的委托,在内部执行所有的参数的方法
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="label"></param>
    /// <returns></returns>
    public static async void LoadResourcesByLabel<T>(string label, UnityAction<IList<T>> action)
    {
        var op = Addressables.LoadAssetsAsync<T>(label, null);
        while (op.Status != AsyncOperationStatus.Succeeded)
        {
            await op.Task;
        }
        action?.Invoke(op.Result);
    }
}
