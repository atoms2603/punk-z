using UnityEngine;

public class WarningZoneRenderer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float blinkSpeed = 6f;
    [SerializeField] private float minAlpha = 0.2f;
    [SerializeField] private float maxAlpha = 0.6f;

    private float _radius;

    public void Setup(Vector2 position, float radius)
    {
        transform.position = position;
        _radius = radius;

        float diameter = radius * 2f;
        transform.localScale = new Vector3(diameter, diameter, 1f);
    }

    public void TurnOffWarningZone()
    {
        transform.localScale = Vector3.zero;
    }

    public void DestroyZone()
    {
        Destroy(gameObject);
    }

    private void Update()
    {
        float t = Mathf.PingPong(Time.time * blinkSpeed, 1f);
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, t);

        Color c = sprite.color;
        c.a = alpha;
        sprite.color = c;
    }
}