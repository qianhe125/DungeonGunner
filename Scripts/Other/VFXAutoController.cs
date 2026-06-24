using Sirenix.OdinInspector;
using System;
using System.Collections;
using UnityEngine;

public class VFXAutoController : MonoBehaviour
{
    [Header("等待时间或者等待动画结束")] public bool waitTimeDestroy = true;
    [SerializeField][ShowIf("@waitTimeDestroy")] private float delayDestroy = 1f;

    [SerializeField] private bool randomOffset = true;

    [SerializeField] private bool randomRotation = true;

    [SerializeField] private bool canFade;
    [SerializeField][ShowIf("@canFade")] private float fadeSpeed;

    [SerializeField][ShowIf("@randomOffset")] private Vector2 xOffset = new Vector2(-.3f, .3f);
    [SerializeField][ShowIf("@randomOffset")] private Vector2 yOffset = new Vector2(-.3f, .3f);

    [SerializeField][ShowIf("@randomRotation")] private float minRotation;
    [SerializeField][ShowIf("@randomRotation")] private float maxRotation;

    private SpriteRenderer spr;
    public SpriteRenderer Sprite => spr;
    public Action OnDestroyToDo;

    private void Awake()
    {
        spr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        if (canFade)
        {
            StartCoroutine(FadeCo());
        }
        PlayRandomOffset();
        PlayRandomRotation();
        if (waitTimeDestroy)
        {
            Invoke("WaitTimeDestroy", delayDestroy);
        }
    }

    private void WaitTimeDestroy()
    {
        OnDestroyToDo?.Invoke();
        Destroy(gameObject);
    }

    private IEnumerator FadeCo()
    {
        Color targetColor = Color.white;
        while (targetColor.a > 0)
        {
            targetColor.a -= fadeSpeed * Time.deltaTime;
            spr.color = targetColor;
            yield return null;
        }
        spr.color = targetColor;
    }

    private void PlayRandomOffset()
    {
        if (!randomOffset)
            return;
        var XOffset = UnityEngine.Random.Range(xOffset.x, xOffset.y);
        var YOffset = UnityEngine.Random.Range(yOffset.x, yOffset.y);
        transform.position += new Vector3(XOffset, YOffset);
    }

    private void PlayRandomRotation()
    {
        if (!randomRotation) return;
        var zRotation = UnityEngine.Random.Range(minRotation, maxRotation);
        transform.Rotate(0, 0, zRotation);
    }
}