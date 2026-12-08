using UnityEngine;

// Dades de la partida que s'han de conservar quan es canvia d'escena
// (nivell, punts i vides) i el rècord, que es guarda amb PlayerPrefs.
public static class GameData
{
    public const int StartingLives = 3;
    private const string BestScoreKey = "BestScore";

    public static int level = 1;
    public static int score = 0;
    public static int lives = StartingLives;

    public static void NewGame()
    {
        level = 1;
        score = 0;
        lives = StartingLives;
    }

    public static int GetBestScore()
    {
        return PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    // Guarda el rècord només si s'ha superat.
    public static void TrySaveBestScore(int newScore)
    {
        if (newScore > GetBestScore())
        {
            PlayerPrefs.SetInt(BestScoreKey, newScore);
            PlayerPrefs.Save();
        }
    }
}
