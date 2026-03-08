using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void NewGame()
    {
        PlayerPrefs.SetInt("Night", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Night1");
    }

    public void ContinueGame()
    {
        int night = PlayerPrefs.GetInt("Night", 1);
        SceneManager.LoadScene("Night" + night);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}