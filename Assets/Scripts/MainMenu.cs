using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;

    void Start()
    {
        bestScoreText.text = "Best score: " + GameData.GetBestScore();
    }

    // Botó "Play": sempre comença amb la puntuació, les vides i el nivell inicials
    public void PlayGame()
    {
        GameData.NewGame();
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
