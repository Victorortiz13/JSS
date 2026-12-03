using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Rigidbody2D rBody;
    public float speed;
    private float rightBound = 12f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rBody.linearVelocity = Vector2.right * speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x > rightBound)
        {
            Destroy(gameObject);
        }

    }

    void OnCollisionEnter2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Hit");
            Destroy(gameObject);
            Destroy(collider.gameObject);
        }
    }

}
