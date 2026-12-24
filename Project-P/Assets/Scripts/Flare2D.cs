using UnityEngine;

public class Flare2D : MonoBehaviour
{
    public float lifeTime = 4f;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (rb != null)
        {
            rb.linearVelocity = (-transform.right * 8f) + (Vector3.down * 4f);
        }
        Destroy(gameObject, lifeTime);
    }
}
