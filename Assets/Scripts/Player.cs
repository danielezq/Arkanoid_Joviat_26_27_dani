using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    public KeyCode keyLeft;
    public KeyCode keyRight;

    public GameObject border_right;
    public GameObject border_left;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector3 originalScale;
    private float velocityX;
    private Coroutine enlargeRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
    }

    private void FixedUpdate()
    {
        float direction = 0f;
        if (Input.GetKey(keyRight)) direction += 1f;
        if (Input.GetKey(keyLeft)) direction -= 1f;

        float oldX = rb.position.x;
        float newX = oldX + direction * speed * Time.fixedDeltaTime;

        // Que la pala no entri dins de les parets
        float halfWidth = GetHalfWidth();
        float minX = border_left.GetComponent<Collider2D>().bounds.max.x + halfWidth;
        float maxX = border_right.GetComponent<Collider2D>().bounds.min.x - halfWidth;
        newX = Mathf.Clamp(newX, minX, maxX);

        rb.MovePosition(new Vector2(newX, rb.position.y));
        velocityX = (newX - oldX) / Time.fixedDeltaTime;
    }

    public float GetVelocityX()
    {
        return velocityX;
    }

    public float GetHalfWidth()
    {
        return sr.bounds.extents.x;
    }

    // Power-up pala ampliada. Si ja estava activa es reinicia la durada.
    public void Enlarge(float factor, float duration)
    {
        if (enlargeRoutine != null) StopCoroutine(enlargeRoutine);
        enlargeRoutine = StartCoroutine(EnlargeRoutine(factor, duration));
    }

    private IEnumerator EnlargeRoutine(float factor, float duration)
    {
        transform.localScale = new Vector3(originalScale.x * factor, originalScale.y, originalScale.z);
        yield return new WaitForSeconds(duration);
        transform.localScale = originalScale;
        enlargeRoutine = null;
    }

    public void ResetSize()
    {
        if (enlargeRoutine != null) StopCoroutine(enlargeRoutine);
        enlargeRoutine = null;
        transform.localScale = originalScale;
    }
}
