using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class BobOnClick : MonoBehaviour
{
    public float amplitude = 0.4f;   
    public float speed = 1.5f;       
    public Color hoverTint = new Color(1f, 1f, 1f, 0.85f);

    bool active = false;
    float t = 0f;
    Vector3 startPos;
    SpriteRenderer sr;
    Color baseColor;

    void Awake()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    void OnMouseEnter() { sr.color = hoverTint; }
    void OnMouseExit() { sr.color = baseColor; }

    void OnMouseDown() { active = !active; if (!active) transform.position = startPos; }

    void Update()
    {
        if (!active) return;
        t += Time.deltaTime * speed;
        transform.position = startPos + new Vector3(0f, Mathf.Sin(t) * amplitude, 0f);
    }
}
