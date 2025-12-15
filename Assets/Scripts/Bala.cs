using UnityEngine;

public class Bala : MonoBehaviour
{
    private Rigidbody2D rigidbody2D;
    
    private Vector2 startPosition;
    public float bulletSpeed = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.Translate(Vector3.up * bulletSpeed * Time.deltaTime);
    }
    private void FixedUpdate()
    {
        
        
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
            Destroy(gameObject);
    }
}
