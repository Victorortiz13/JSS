using UnityEngine;

public class Damage : MonoBehaviour
{
    public float damage = 20f;
    public string targetTag = "";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(targetTag))
        {
            if (collision.TryGetComponent(out Health targetHealth))
            {
                targetHealth.TakeDamage(damage);
                Debug.Log("Hit");
                Destroy(gameObject);
            }
        }
    }

}
