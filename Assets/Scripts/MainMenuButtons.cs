
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtons : MonoBehaviour
{
    // Загрузка сцены с индексом 1
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    // Выход из игры
    public void ExitGame()
    {
        Debug.Log("Выход из игры");

        Application.Quit();
    }
}
