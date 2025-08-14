using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMenuHandler : MonoBehaviour
{
    public InputField NameInput;

    public void StartGame()
    {
        ScoreData.Instance.PlayerName = NameInput.text;
        SceneManager.LoadScene(1); // indice de la escena principal
    }

    public void Exit()
    {
        Application.Quit();
    }
}
