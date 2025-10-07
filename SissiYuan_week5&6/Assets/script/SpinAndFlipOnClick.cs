using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class MirrorFlipOnClick : MonoBehaviour
{
    public Color hoverTint = new Color(1f, 1f, 1f, 0.85f);
    public float flipInterval = 0.4f;
    private bool dancing = false;
    private float timer = 0f;
    private SpriteRenderer sr;
    private Color baseColor;
    private Vector3 originalScale;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        originalScale = transform.localScale;
    }

    void OnMouseEnter() { sr.color = hoverTint; }
    void OnMouseExit() { sr.color = baseColor; }

    void OnMouseDown()
    {
        dancing = !dancing;
        timer = 0f;
    }

    void Update()
    {
        if (!dancing) return;
        timer += Time.deltaTime;
        if (timer >= flipInterval)
        {
            transform.localScale = new Vector3(
                transform.localScale.x * -1,
                originalScale.y,
                originalScale.z
            );
            timer = 0f;
        }
    }
}
