using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class SwayOnClick : MonoBehaviour
{
    public float amplitude = 0.6f;   // 摆动幅度（左右移动量，世界单位）
    public float speed = 1.2f;       // 摆动速度（越大越快）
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
        transform.position = startPos + new Vector3(Mathf.Sin(t) * amplitude, 0f, 0f);
    }
}
