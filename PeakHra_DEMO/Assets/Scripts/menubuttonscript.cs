using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class playbuttonscript : MonoBehaviour
{
    public GameObject LoadingScreen;

    public void load_scene() 
    {
       LoadingScreen.SetActive(true);

        StartCoroutine(LoadGameScene());
    }

    private IEnumerator LoadGameScene()
    {
        yield return null;

        AsyncOperation loadingOperation =
            SceneManager.LoadSceneAsync(1);

        while (!loadingOperation.isDone)
        {
            yield return null;
        }
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    void Start()
    {
        
    }

    void Update()
    {
       
    }
}
