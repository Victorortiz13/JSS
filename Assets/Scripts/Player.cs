using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class Player : Health
{
    public Rigidbody2D rb;
    public float flyStrength;
    public GameObject bullet;
    public Transform bulletPos;
    public Transform playerPos;
    public float fireRate = 1.0f;
    private float fireTime;
    private bool gameOver;
    public GameObject boomAnim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Update()
    {
        PlayerInput();
        fireTime += Time.deltaTime;
    }

    void PlayerInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) && gameOver == false)
        {
            rb.linearVelocity = Vector2.up * flyStrength;
        }

        if (Input.GetKey(KeyCode.Space) && gameOver == false)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            Shooting();

        }
        else
        {
            rb.gravityScale = 1.25f;

        }
    }

    void Shooting()
    {
        if (fireTime > fireRate)
        {
            Instantiate(bullet, bulletPos.position, bullet.transform.rotation);
            fireTime = 0;

        }
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Death Zone") && gameOver == false)
        {
            Die();
        }

        if (currentHealth <= 0f)
        {
            Die();
        }

    }

    public override void Die()
    {
        gameOver = true;
        Debug.Log("Game Over!");
        boomAnim.transform.position = playerPos.position;
        boomAnim.SetActive(true);
        gameObject.SetActive(false);

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.forward * 500f);
    }


}
