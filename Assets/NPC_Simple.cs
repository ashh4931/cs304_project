using UnityEngine;

public class NPC_Simple : MonoBehaviour
{
    public float speed = 2.0f;
    public float range = 5.0f;
    private float startX;
    private int direction = 1;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
        if (Mathf.Abs(transform.position.x - startX) >= range)
        {
            direction *= -1;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
