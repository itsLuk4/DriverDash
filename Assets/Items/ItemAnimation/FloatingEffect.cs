using UnityEngine;

public class FloatingEffect : MonoBehaviour
{
    [Header("Package Marker")]
    public PackageType itemType;
    
    public float speed = 1.5f;
    public float height = 0.045f;

    private Vector2 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    
    void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * speed) * height;
        transform.position = new Vector2(transform.position.x, newY);
    }
}
