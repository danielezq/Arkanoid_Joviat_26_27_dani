using System.Collections.Generic;
using UnityEngine;

public class BrickManager : MonoBehaviour
{
    public GameObject brickPrefab;

    [Min(1)] public int columns = 9;
    [Min(1)] public int baseRows = 3;
    [Min(1)] public int maxRows = 8;
    [Min(0f)] public float spacing = 0.1f;

    [Header("Probabilitat de bricks resistents (augmenta amb el nivell)")]
    public float resistantChancePerLevel = 0.15f;
    public float maxResistantChance = 0.7f;

    private List<Brick> bricks = new List<Brick>();

    // Crea la graella de bricks segons el nivell i retorna quants n'ha creat.
    // La primera fila queda a la posició del BrickManager i les altres van cap avall.
    public int CreateBricks(GameManager gm, int level)
    {
        bricks.Clear();

        if (brickPrefab == null)
        {
            Debug.LogError("Cal assignar el prefab del brick al BrickManager.", this);
            return 0;
        }

        SpriteRenderer brickRenderer = brickPrefab.GetComponent<SpriteRenderer>();
        Vector3 brickSize = Vector3.Scale(brickRenderer.sprite.bounds.size, brickPrefab.transform.localScale);
        float stepX = Mathf.Abs(brickSize.x) + spacing;
        float stepY = Mathf.Abs(brickSize.y) + spacing;

        // Dificultat: més files i més bricks resistents a cada nivell
        int rows = Mathf.Min(baseRows + level - 1, maxRows);
        float resistantChance = Mathf.Min(resistantChancePerLevel * level, maxResistantChance);

        float startX = -(columns - 1) * stepX / 2f;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GameObject o = Instantiate(brickPrefab, transform);
                o.transform.localPosition = new Vector3(startX + column * stepX, -row * stepY, 0f);

                int hits = 1;
                if (Random.value < resistantChance)
                {
                    // Dels resistents, els de 3 impactes només a partir del nivell 2
                    hits = (level >= 2 && Random.value < 0.4f) ? 3 : 2;
                }

                Brick brick = o.GetComponent<Brick>();
                brick.Setup(gm, hits);
                bricks.Add(brick);
            }
        }

        return bricks.Count;
    }

    public void SetPiercing(bool piercing)
    {
        foreach (Brick brick in bricks)
        {
            if (brick != null) brick.SetPiercing(piercing);
        }
    }
}
