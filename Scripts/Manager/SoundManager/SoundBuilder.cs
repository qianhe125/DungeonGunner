using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundBuilder : MonoBehaviour
{
    [SerializeField] SoundManager soundManager;
    [SerializeField] SoundData soundData;
    Vector3 position=Vector3.zero;
    bool randomPitch;

    public SoundBuilder(SoundManager  soundManager)
    {
        this.soundManager = soundManager;
    }
    public SoundBuilder WithSoundData(SoundData soundData)
    {
        this.soundData= soundData;
        return this;
    }
    public SoundBuilder WithSoundPosition(Vector3 position)
    {
        this.position = position;
        return this;
    }
    public SoundBuilder WithRandomPitch()
    {
        randomPitch = true;
        return this;
    }
    public void Play()
    {
        if(!SoundManager.Instance.CanPlaySound(soundData))
        {
            return;
        }
        SoundEmitter soundEmitter = soundManager.Get();
        soundEmitter.Initialize(soundData);
        soundEmitter.transform.position= position;
        soundEmitter.transform.SetParent(soundManager.transform);

       if(randomPitch)
        {
            soundEmitter.WithRandomPitch();
        }
        //soundManager.Counts[soundData] = soundManager.Counts.TryGetValue(soundData, out var count) ? count + 1 : 1;
        if(soundData.frequentSound)
        {
            soundManager.frequentSoundEmitter.Enqueue(soundEmitter);
        }
        soundEmitter.Play();
    }
 }
