using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolMgr : SerializedSingleton<PoolMgr>
{
    public GameObject preCard;

    public GameObject preBuff;

    private ObjectPool<GameObject> pool;

    public int defaultSize=10;

    public int maxSize = 20;

    private void Start()
    {
        pool = new ObjectPool<GameObject>
        (
            ActionCreateFunc,
            ActionOnGet,
            ActionOnRelease,
            ActionOnDestroy,
            false,
            15,
            30
        );
       

        PreLoadCardObjs(10);
    }

    
    private void ActionOnDestroy(GameObject obj)
    {
        Destroy(obj);
    }
    //释放时重置脚本
    private void ActionOnRelease(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(transform);
    }

    private void ActionOnGet(GameObject obj)
    {
        obj.SetActive(true);
        obj.transform.SetParent(null);
        BoxCollider2D boxCollider2D = obj.GetComponent<BoxCollider2D>();
        boxCollider2D.enabled = true;
    }
   

    private GameObject ActionCreateFunc()
    {
        return Instantiate(preCard,transform);
    }

    private GameObject obj;
    public void PreLoadCardObjs(int count)
    {
        var objs = new List<GameObject>();
        for (int i = 0; i < count; i++)
        {
            obj = pool.Get();
            obj.name = "Card_" +( i+1);
            objs.Add(obj);
        }
        foreach(var obj in objs)
        {
            pool.Release(obj);
        }
    }
    

    public GameObject GetCardObj()
    {
        return pool.Get();
    }
    
    public void ReturnCardObj(GameObject obj)
    {
        obj.transform.SetParent(transform);
        pool.Release(obj);
    }
}
