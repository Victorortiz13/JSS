using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public Rigidbody2D rBody;
    public float speed;
    private float leftBound = -12f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rBody.linearVelocity = Vector2.left * speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            Debug.Log("Hit Player");
            Destroy(gameObject);
        }
    }

}
