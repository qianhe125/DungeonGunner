using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    AudioSource audioSource;
    Coroutine playingCoroutine;
    public SoundData soundData
    {
        get; private set;
    }

    private void Awake()
    {
        if(gameObject.GetComponent<AudioSource>() != null )
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            audioSource=gameObject.GetComponent<AudioSource>();
        }
    }
    public void Initialize(SoundData data)
    {
        soundData = data;
        audioSource.clip = data.clip;
        audioSource.outputAudioMixerGroup = data.mixerGroup;
        audioSource.loop = data.loop;
        audioSource.playOnAwake=data.playAwake;
    }

    public void Play()
    {
        if (playingCoroutine != null)
        {
            StopCoroutine(playingCoroutine);
        }
        audioSource.Play();
        playingCoroutine = StartCoroutine(WaitSoundToEnd());
    }
    public void Stop()
    {
        if (playingCoroutine != null)
        {
            StopCoroutine(playingCoroutine);
            playingCoroutine = null;
        }
        audioSource.Stop();
        SoundManager.Instance.ReturnToPool(this);
    }

   IEnumerator WaitSoundToEnd()
    {
        while(audioSource.isPlaying)
        {
            yield return null;
        }
        SoundManager.Instance.ReturnToPool(this);
    }

    public void WithRandomPitch(float minPitch=-0.05f,float maxPitch =0.05f)
    {
        audioSource.pitch += UnityEngine.Random.Range(minPitch, maxPitch);
    }
}
