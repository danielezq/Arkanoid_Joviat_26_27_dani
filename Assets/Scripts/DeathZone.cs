using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public GameManager gm;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ball ball = other.gameObject.GetComponent<Ball>();
        if (ball != null)
        {
            gm.BallLost(ball);
            return;
        }

        // Els power-ups que cauen fora de la zona de joc desapareixen sense efecte
        if (other.gameObject.GetComponent<PowerUp>() != null)
        {
            Destroy(other.gameObject);
        }
    }
}
