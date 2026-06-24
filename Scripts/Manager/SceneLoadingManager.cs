using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoadingManager:MonoBehaviour
{
    private static SceneLoadingManager Instance;

    public Image progressBar;
    public GameObject loaderCanvas;
    public GameObject slider;
    private Animator animator;

    private float targetValue;
    private void Awake()
    {
        if(Instance==null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this);
        }
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        progressBar.fillAmount= 0;
    }

    public void EnterToStartScene()
    {
        LoadScene("StartGame");
    }
    
    public async void LoadScene(string sceneName)
    {
        var scene=SceneManager.LoadSceneAsync(sceneName);
        scene.allowSceneActivation = false;

        loaderCanvas.SetActive(true);

        animator.SetBool("isFadeOut", true);
        animator.SetBool("isFadeIn", false);

        while(scene.progress<0.9f)
        {
            await Awaitable.WaitForSecondsAsync(0.5f);
            targetValue=scene.progress;
        }
        await Awaitable.WaitForSecondsAsync(1f);
        scene.allowSceneActivation = true;
        progressBar.fillAmount = 1f;
        await Awaitable.WaitForSecondsAsync(0.2f);
        slider.SetActive(false);

        animator.SetBool("isFadeOut", false);
        animator.SetBool("isFadeIn", true);
        await Awaitable.WaitForSecondsAsync(1f);

        loaderCanvas.SetActive(false);
    }

    private void Update()
    {
        if(progressBar.fillAmount!=1)
        {
            progressBar.fillAmount = Mathf.MoveTowards(progressBar.fillAmount, targetValue, Time.deltaTime * 3);
        }
        
    }
}
