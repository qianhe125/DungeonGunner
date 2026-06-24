using System;
using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
public class SceneTool : PersistentSingleton<SceneTool>
{
    public static SceneTool instance;
     
    public static event Action LoadingStarted;

    public static event Action<float> IsLoading;

    public static event Action LoadingSucceed;

    public static event UnityAction LoadingCompleted;
    //是否有加载场景
    public static bool ShowLoadingScreen
    {
        get;
        private set;
    }
    //是否成功加载
    public static bool IsSceneLoaded
    {
        get;
        private set;
    }
    //场景实例字段
    public static SceneInstance loadSceneInstance;

    /// <summary>
    /// 场景加载的携程调用
    /// </summary>
    /// <param name="sceneKey">Object可以直接通过资源或者字符串访问</param>
    /// <param name="showLoadingScreen"></param>
    /// <param name="loadSceneAdditively"></param>
    /// <param name="activateOnLoad"></param>
    /// <returns></returns>
    public static async void LoadAddressableSceneCoroutine(object sceneKey,bool showLoadingScreen, bool loadSceneAdditively = false, bool activateOnLoad = true)
    {
        LoadSceneMode loadSceneMode = loadSceneAdditively ? LoadSceneMode.Additive : LoadSceneMode.Single;
        //activateOnLoad会影响LoadSceneAsync是否调用Competed
        var asyncOperationHandle = Addressables.LoadSceneAsync(sceneKey, loadSceneMode, activateOnLoad);

        //开始加载时执行的委托
        LoadingStarted?.Invoke();
        ShowLoadingScreen = showLoadingScreen;
        //场景加载过程中执行的委托
        while(asyncOperationHandle.Status!=AsyncOperationStatus.Succeeded)
        {
            IsLoading?.Invoke(asyncOperationHandle.PercentComplete);

            await Awaitable.EndOfFrameAsync();
        }
        await Awaitable.WaitForSecondsAsync(1f);
        //将场景激活
        SceneManager.SetActiveScene(asyncOperationHandle.Result.Scene);
        //是否立刻执行,如果activateOnLoad为true会在上一步自动执行激活
        if (activateOnLoad)
        {
            LoadingCompleted?.Invoke();
        }
        else
        {
            //不立即执行调用的方法
            LoadingSucceed?.Invoke();
            IsSceneLoaded = true;
            loadSceneInstance = asyncOperationHandle.Result;
        }
            
    }
    /// <summary>
    /// 重新激活场景调用的方法
    /// </summary>
    public static void ActivateLoadedScene()
    {
        loadSceneInstance.ActivateAsync().completed += _ =>
        {
            IsSceneLoaded = false;
            loadSceneInstance = default;
            LoadingCompleted?.Invoke();
        };
    }
    /// <summary>
    /// 将当前激活的场景关闭
    /// </summary>
    /// <returns></returns>
    public static async Awaitable UnLoadSceneTask()
    {
        await SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
    }

    /// <summary>
    /// 外部调用的加载场景的方法
    /// </summary>
    /// <param name="sceneKey">场景Key值</param>
    /// <param name="showLoadingScreen">是否有加载过渡场景</param>
    /// <param name="loadSceneAdditively">是否单独加载某一场景</param>
    /// <param name="activateOnLoad">是否直接加载并显示</param>
    public static void LoadAddressableScene(object sceneKey, bool showLoadingScreen, bool loadSceneAdditively = false, bool activateOnLoad = true)
    {
       LoadAddressableSceneCoroutine(sceneKey, showLoadingScreen,  loadSceneAdditively, activateOnLoad);
    }

    ///// <summary>
    ///// 
    ///// </summary>
    ///// <param name="sceneKey">场景Key值</param>
    ///// <param name="loadSceneAdditively">是否单独加载某一场景</param>
    ///// <param name="activateOnLoad">是否直接加载</param>
    //public static void LoadAddressableScene(string sceneKey,bool loadSceneAdditively=false,bool activateOnLoad=true)
    //{
    //    LoadSceneMode loadSceneMode = loadSceneAdditively ? LoadSceneMode.Additive : LoadSceneMode.Single;
    //    //activateOnLoad会影响LoadSceneAsync是否自动调用Competed,默认是自动会调用完成加载
    //    Addressables.LoadSceneAsync(sceneKey, loadSceneMode, activateOnLoad);
    //}

}
