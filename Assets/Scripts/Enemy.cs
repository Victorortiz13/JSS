using UnityEngine;

public class Enemy : Health
{
    public float fireRate = 1.0f;
    private float fireTime;
    public GameObject bullet;
    public Transform bulletPos;
    public BoxCollider2D spottedBox;
    public BoxCollider2D hitBox;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
          

    }

    void Shooting()
    {
        if (fireTime > fireRate)
        {
            Instantiate(bullet, bulletPos.position, bullet.transform.rotation);
            fireTime = 0;

        }
    }

    // Update is called once per frame
    void Update()
    {
        fireTime += Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Spotted!");
            Shooting();
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

}
