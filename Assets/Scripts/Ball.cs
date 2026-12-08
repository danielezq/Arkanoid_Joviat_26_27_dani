using UnityEngine;

public class Ball : MonoBehaviour
{
    public GameManager gm;
    public GameObject lblMessage;

    public float speed = 7f;
    [Tooltip("Inclinació màxima (graus) respecte de la vertical en el llançament")]
    public float maxLaunchAngle = 20f;
    [Tooltip("Angle màxim (graus) respecte de la vertical en rebotar a la pala")]
    public float maxBounceAngle = 60f;
    [Tooltip("Quant influeix el moviment de la pala en el rebot (0-1)")]
    public float paddleInfluence = 0.3f;
    [Tooltip("Component vertical mínima de la direcció, per evitar trajectòries horitzontals")]
    public float minVertical = 0.3f;

    public Color normalColor = Color.white;
    public Color piercingColor = new Color(1f, 0.4f, 0.1f);

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool waitingLaunch = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (waitingLaunch && Input.GetKeyDown(KeyCode.Space))
        {
            lblMessage.SetActive(false);
            float angle = Random.Range(-maxLaunchAngle, maxLaunchAngle);
            // Cap avall amb una petita inclinació respecte de la vertical
            Launch(Quaternion.Euler(0, 0, angle) * Vector2.down);
        }
    }

    void FixedUpdate()
    {
        if (waitingLaunch) return;

        // Velocitat sempre constant i mai gairebé horitzontal
        Vector2 dir = rb.linearVelocity.normalized;
        if (dir == Vector2.zero) dir = Vector2.down;
        if (Mathf.Abs(dir.y) < minVertical)
        {
            float signY = dir.y >= 0 ? 1f : -1f;
            float signX = dir.x >= 0 ? 1f : -1f;
            dir = new Vector2(signX * Mathf.Sqrt(1f - minVertical * minVertical), signY * minVertical);
        }
        rb.linearVelocity = dir * speed;
    }

    public void Launch(Vector2 direction)
    {
        waitingLaunch = false;
        rb.linearVelocity = direction.normalized * speed;
    }

    // Torna la pilota a la posició inicial i espera que es premi Espai
    public void ResetBall(Vector3 position)
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = position;
        waitingLaunch = true;
        lblMessage.SetActive(true);
    }

    public void SetPiercing(bool piercing)
    {
        sr.color = piercing ? piercingColor : normalColor;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Player player = other.gameObject.GetComponent<Player>();
        if (player != null)
        {
            BounceOnPaddle(player);
            gm.PlaySound(gm.paddleSound);
        }
        else if (other.gameObject.GetComponent<Brick>() == null)
        {
            // Parets (el so dels bricks el gestiona el propi brick)
            gm.PlaySound(gm.wallSound);
        }
    }

    private void BounceOnPaddle(Player player)
    {
        // On toca la pala: -1 (extrem esquerre) a 1 (extrem dret)
        float halfWidth = player.GetHalfWidth();
        float hitOffset = Mathf.Clamp((transform.position.x - player.transform.position.x) / halfWidth, -1f, 1f);

        // Moviment de la pala en el moment de l'impacte: -1 a 1
        float paddleMove = Mathf.Clamp(player.GetVelocityX() / player.speed, -1f, 1f);

        float factor = Mathf.Clamp(hitOffset + paddleMove * paddleInfluence, -1f, 1f);
        float angle = factor * maxBounceAngle * Mathf.Deg2Rad;

        rb.linearVelocity = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * speed;
    }
}
