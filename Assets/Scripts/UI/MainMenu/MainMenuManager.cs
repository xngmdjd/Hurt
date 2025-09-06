using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public SceneName startingSceneName;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Scene3_MainMenu" || SceneManager.GetActiveScene().name == "Scene4_GameEnd")
        {
            if (Player.Instance != null)
                Player.Instance.gameObject.SetActive(false);

            if (TimeManager.Instance != null)
                TimeManager.Instance.enabled = false;
        }
    }

    public void PlayGame()
    {
        if (Player.Instance != null)
            Player.Instance.gameObject.SetActive(true);

        if (TimeManager.Instance != null)
            TimeManager.Instance.enabled = true;

        SaveLoadManager.Instance.LoadDataFromFileOriginal();
    }

    public void LoadGame()
    {
        if (Player.Instance != null)
            Player.Instance.gameObject.SetActive(true);

        if (TimeManager.Instance != null)
            TimeManager.Instance.enabled = true;
        SaveLoadManager.Instance.LoadDataFromFile();
    }

    public void ReturnToMainMenu()
    {
        if (Player.Instance != null)
            Player.Instance.gameObject.SetActive(true);

        if (TimeManager.Instance != null)
            TimeManager.Instance.enabled = true;

        SceneControllerManager.Instance.FadeAndLoadScene("Scene3_MainMenu", Vector3.zero);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
