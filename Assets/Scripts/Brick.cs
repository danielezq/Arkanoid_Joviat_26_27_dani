using UnityEngine;

public class Brick : MonoBehaviour
{
    [HideInInspector] public GameManager gm;

    [Tooltip("Color segons la resistència: [0] = 1 impacte, [1] = 2 impactes, [2] = 3 impactes")]
    public Color[] typeColors = { new Color(0.3f, 0.85f, 1f), new Color(1f, 0.8f, 0.2f), new Color(0.9f, 0.25f, 0.3f) };
    [Tooltip("Sprite d'esquerdes segons el dany rebut: [0] = 1 impacte rebut, [1] = 2 impactes rebuts")]
    public Sprite[] crackSprites;
    public SpriteRenderer crackRenderer;

    private SpriteRenderer sr;
    private int maxHits = 1;
    private int hitsLeft = 1;
    private bool destroyed = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Setup(GameManager manager, int hits)
    {
        gm = manager;
        maxHits = Mathf.Clamp(hits, 1, typeColors.Length);
        hitsLeft = maxHits;
        UpdateVisual();
    }

    public int GetMaxHits()
    {
        return maxHits;
    }

    // Rebot normal: el brick perd resistència
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<Ball>() != null)
        {
            Hit();
        }
    }

    public void Hit()
    {
        hitsLeft--;
        if (hitsLeft <= 0)
        {
            Break();
        }
        else
        {
            UpdateVisual();
            gm.PlaySound(gm.brickHitSound);
        }
    }

    // Pilota perforant: el collider és trigger i el brick es destrueix directament
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<Ball>() != null)
        {
            Break();
        }
    }

    private void Break()
    {
        if (destroyed) return; // evita comptar el mateix brick dues vegades
        destroyed = true;
        gm.BrickDestroyed(this);
        Destroy(gameObject);
    }

    public void SetPiercing(bool piercing)
    {
        GetComponent<Collider2D>().isTrigger = piercing;
    }

    private void UpdateVisual()
    {
        int damage = maxHits - hitsLeft;

        // El color del tipus s'enfosqueix a mesura que rep impactes
        Color baseColor = typeColors[maxHits - 1];
        sr.color = Color.Lerp(baseColor, Color.black, damage * 0.25f);

        if (crackRenderer != null)
        {
            if (damage > 0 && crackSprites.Length > 0)
            {
                crackRenderer.sprite = crackSprites[Mathf.Min(damage - 1, crackSprites.Length - 1)];
                crackRenderer.enabled = true;
            }
            else
            {
                crackRenderer.enabled = false;
            }
        }
    }
}
