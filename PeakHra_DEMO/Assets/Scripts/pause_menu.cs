using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class pause_menu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;


    public void continue_button()
    {
        Time.timeScale = 1;
        pauseMenu.SetActive(false);
    }

    public void pause_button()
    {
        Time.timeScale = 0;
        pauseMenu.SetActive(true);
    }

    public void restart_button()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void main_menu_button()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Main_menu");
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {

            if (pauseMenu.activeSelf)
            {
                continue_button();
            }
            else
            {
                pause_button();
            }

        }
    }
}
