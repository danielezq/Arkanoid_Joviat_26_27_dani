using UnityEngine;

public enum PowerUpType
{
    MultiBall,
    ExtraLife,
    WidePaddle,
    PiercingBall
}

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float fallSpeed = 3f;

    [HideInInspector] public GameManager gm;

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * fallSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<Player>() != null)
        {
            gm.ApplyPowerUp(type);
            Destroy(gameObject);
        }
    }
}
