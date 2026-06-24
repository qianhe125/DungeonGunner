using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine;

public class Player_VFX : Entity_VFX
{
    [PropertyRange(.01f, .2f), SerializeField] private float imageEchoInterval = .05f;
    [SerializeField] private GameObject imageEchoPrefab;
    private Coroutine imageEchoCo;

    public void CreateEffectOf(GameObject effect, Transform target)
    {
        Instantiate(effect, target.position, Quaternion.identity);
    }

    public void ImageEchoEffect(float duration)
    {
        if (imageEchoCo != null)
        {
            StopCoroutine(imageEchoCo);
        }
        imageEchoCo = StartCoroutine(ImageEchoEffectCo(duration));
    }

    private IEnumerator ImageEchoEffectCo(float duration)
    {
        float timeTracker = 0f;
        while (timeTracker < duration)
        {
            CreateImageEcho();
            yield return new WaitForSeconds(imageEchoInterval);
            timeTracker += imageEchoInterval;
        }
    }

    private void CreateImageEcho()
    {
        var controller = Instantiate(imageEchoPrefab, transform.position, transform.rotation).GetComponent<VFXAutoController>();
        controller.Sprite.sprite = this.spr.sprite;
    }
}