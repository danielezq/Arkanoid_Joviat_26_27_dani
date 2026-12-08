using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Escena")]
    public Ball ball;
    public Player player;
    public BrickManager brickManager;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI numLifesText;
    public TextMeshProUGUI levelText;
    public GameObject panelWin;
    public GameObject panelLose;

    [Header("Puntuació")]
    public int pointsPerHit = 10;       // punts = pointsPerHit * resistència del brick * nivell
    public int pointsPerPowerUp = 25;

    [Header("Power-ups")]
    public GameObject[] powerUpPrefabs;
    [Range(0f, 1f)] public float powerUpChance = 0.2f;
    public int extraBalls = 2;
    public float wideFactor = 1.5f;
    public float wideDuration = 10f;
    public float piercingDuration = 8f;

    [Header("Sons")]
    public AudioSource audioSource;
    public AudioClip paddleSound;
    public AudioClip wallSound;
    public AudioClip brickHitSound;
    public AudioClip brickBreakSound;
    public AudioClip powerUpSound;
    public AudioClip lifeLostSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    private List<Ball> balls = new List<Ball>();
    private Vector3 ballStartPos;
    private int bricksLeft;
    private bool gameEnded = false;
    private Coroutine piercingRoutine;
    private bool piercingActive = false;
    private GameObject messageLabel;

    void Start()
    {
        panelWin.SetActive(false);
        panelLose.SetActive(false);

        bricksLeft = brickManager.CreateBricks(this, GameData.level);

        ballStartPos = ball.transform.position;
        messageLabel = ball.lblMessage; // la pilota original es pot destruir amb multibola
        balls.Add(ball);
        ball.ResetBall(ballStartPos);

        UpdateUI();
    }

    private void UpdateUI()
    {
        scoreText.text = "Score: " + GameData.score;
        numLifesText.text = "Lives: " + GameData.lives;
        levelText.text = "Level: " + GameData.level;
    }

    public void AddScore(int points)
    {
        GameData.score += points;
        GameData.TrySaveBestScore(GameData.score);
        UpdateUI();
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // ---------- Bricks ----------

    public void BrickDestroyed(Brick brick)
    {
        if (gameEnded) return;

        AddScore(pointsPerHit * brick.GetMaxHits() * GameData.level);
        PlaySound(brickBreakSound);
        TrySpawnPowerUp(brick.transform.position);

        bricksLeft--;
        if (bricksLeft <= 0)
        {
            Win();
        }
    }

    private void TrySpawnPowerUp(Vector3 position)
    {
        if (powerUpPrefabs.Length == 0 || Random.value > powerUpChance) return;

        GameObject prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
        GameObject o = Instantiate(prefab, position, Quaternion.identity);
        o.GetComponent<PowerUp>().gm = this;
    }

    // ---------- Pilotes i vides ----------

    public void BallLost(Ball lostBall)
    {
        if (gameEnded) return;

        balls.Remove(lostBall);

        // Amb multibola només es perd una vida quan cau l'última pilota
        if (balls.Count > 0)
        {
            Destroy(lostBall.gameObject);
            return;
        }

        GameData.lives--;
        UpdateUI();
        ResetPowerUpEffects();
        lostBall.SetPiercing(false);

        if (GameData.lives <= 0)
        {
            Destroy(lostBall.gameObject);
            Lose();
        }
        else
        {
            PlaySound(lifeLostSound);
            balls.Add(lostBall);
            lostBall.ResetBall(ballStartPos);
        }
    }

    // ---------- Power-ups ----------

    public void ApplyPowerUp(PowerUpType type)
    {
        if (gameEnded) return;

        PlaySound(powerUpSound);
        AddScore(pointsPerPowerUp);

        switch (type)
        {
            case PowerUpType.MultiBall:
                SpawnExtraBalls();
                break;
            case PowerUpType.ExtraLife:
                GameData.lives++;
                UpdateUI();
                break;
            case PowerUpType.WidePaddle:
                player.Enlarge(wideFactor, wideDuration);
                break;
            case PowerUpType.PiercingBall:
                if (piercingRoutine != null) StopCoroutine(piercingRoutine);
                piercingRoutine = StartCoroutine(PiercingRoutine());
                break;
        }
    }

    private void SpawnExtraBalls()
    {
        if (balls.Count == 0) return;
        Ball source = balls[0];

        for (int i = 0; i < extraBalls; i++)
        {
            Ball newBall = Instantiate(source, source.transform.position, Quaternion.identity);

            // Les pilotes no xoquen entre elles
            foreach (Ball other in balls)
            {
                Physics2D.IgnoreCollision(newBall.GetComponent<Collider2D>(), other.GetComponent<Collider2D>());
            }

            float angle = Random.Range(-45f, 45f);
            newBall.Launch(Quaternion.Euler(0, 0, angle) * Vector2.up);
            newBall.SetPiercing(piercingActive);
            balls.Add(newBall);
        }
    }

    private IEnumerator PiercingRoutine()
    {
        SetPiercing(true);
        yield return new WaitForSeconds(piercingDuration);
        SetPiercing(false);
        piercingRoutine = null;
    }

    private void SetPiercing(bool active)
    {
        piercingActive = active;
        brickManager.SetPiercing(active);
        foreach (Ball b in balls)
        {
            b.SetPiercing(active);
        }
    }

    private void ResetPowerUpEffects()
    {
        if (piercingRoutine != null) StopCoroutine(piercingRoutine);
        piercingRoutine = null;
        SetPiercing(false);
        player.ResetSize();
    }

    // ---------- Final de nivell i de partida ----------

    private void Win()
    {
        gameEnded = true;
        EndGameCleanup();
        PlaySound(winSound);
        panelWin.SetActive(true);
    }

    private void Lose()
    {
        gameEnded = true;
        EndGameCleanup();
        PlaySound(loseSound);
        GameData.TrySaveBestScore(GameData.score);
        panelLose.SetActive(true);
    }

    // Elimina totes les pilotes i els power-ups que encara cauen
    private void EndGameCleanup()
    {
        StopAllCoroutines();
        messageLabel.SetActive(false);
        foreach (Ball b in balls)
        {
            if (b != null) Destroy(b.gameObject);
        }
        balls.Clear();

        foreach (PowerUp p in FindObjectsByType<PowerUp>(FindObjectsSortMode.None))
        {
            Destroy(p.gameObject);
        }
        player.ResetSize();
    }

    // Botó del panell de victòria
    public void NextLevel()
    {
        GameData.level++;
        SceneManager.LoadScene("GameScene");
    }

    // Botó del panell de derrota
    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
