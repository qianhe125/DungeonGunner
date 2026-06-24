using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SoundManager : BaseSingleton<SoundManager>
{
    IObjectPool<SoundEmitter> soundEmitterPool;
    [SerializeField] List<SoundEmitter> activeSoundEmitters = new List<SoundEmitter>();

    //public Dictionary<SoundData, int> Counts = new Dictionary<SoundData, int>();
    public Queue<SoundEmitter> frequentSoundEmitter = new Queue<SoundEmitter>();

    [SerializeField] SoundEmitter soundEmitterPrefab;
    [SerializeField] bool collectionCheck = true;

    [SerializeField] int defaultCapacity = 10;
    [SerializeField] int maxCapacity = 100;
    [SerializeField] int maxSoundInstances = 30;

    private void Start()
    {
        InitializePool();
    }
    public SoundBuilder CreateSound()
    {
        return new SoundBuilder(this);
    }

    private void InitializePool()
    {
        soundEmitterPool = new ObjectPool<SoundEmitter>(
            CreateSoundEmitter,
            OnTakeFromPool,
            OnReturnToPool,
            OnDestroyObj,
            collectionCheck,
            defaultCapacity,
            maxCapacity
            );
    }
    public bool CanPlaySound(SoundData soundData)
    {
        //if(Counts.ContainsKey(soundData))
        //{
        //    return Counts[soundData] >= maxSoundInstances ? false : true;
        //}
        if (!soundData.frequentSound)
        { return true; }
        if (frequentSoundEmitter.Count > maxSoundInstances && frequentSoundEmitter.TryDequeue(out var soundEmitter))
        {
            try
            {
                soundEmitter.Stop();
                return true;
            }
            catch
            {
                Debug.Log("此音效发射器已经被释放");
                return false;
            }
        }
        return true;
    }

    public SoundEmitter Get()
    {
        return soundEmitterPool.Get();
    }

    public void ReturnToPool(SoundEmitter soundEmitter)
    {
        soundEmitterPool.Release(soundEmitter);
    }

    private void OnDestroyObj(SoundEmitter emitter)
    {
        Destroy(emitter.gameObject);
    }

    private void OnReturnToPool(SoundEmitter emitter)
    {
        //if (Counts.TryGetValue(emitter.soundData, out var count))
        //{
        //    Counts[emitter.soundData] -= count > 0 ? 1 : 0;
        //}
        emitter.gameObject.SetActive(false);
        activeSoundEmitters.Remove(emitter);
    }

    private void OnTakeFromPool(SoundEmitter emitter)
    {
        emitter.gameObject.SetActive(true);
        activeSoundEmitters.Add(emitter);
    }

    private SoundEmitter CreateSoundEmitter()
    {
        var soundEmitter = Instantiate(soundEmitterPrefab);
        soundEmitter.gameObject.SetActive(false);
        return soundEmitter;
    }
}
