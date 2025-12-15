using UnityEngine;

public class EnemigoScript : MonoBehaviour
{
    private Rigidbody2D rigidbody2D;
    public float movementSpeed = 0.5f;
    public GameManagerScript gameManagerScript;

    public bool IsGameOver = false;
   


    private GameObject message;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        //Aparecer en la posición 6.5 en Y y random en X
        transform.position = new Vector2(Random.Range(-7.0f, 7.0f), 6.5f);
        

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void FixedUpdate()
    {
        //Lo movemos hacia abajo
        rigidbody2D.AddForce(Vector2.down * movementSpeed);
    }
    /*
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Hemos colisionado, soy " + name);
        Debug.Log("He colisionado con " + collision.gameObject.name);
    }
    */

    private void OnTriggerEnter2D(Collider2D collider)
    {
        

        Destroy(gameObject);

        Debug.Log("Hemos colisionado, soy " + name);
        Debug.Log("He colisionado con " + collider.gameObject.name);
    }
    


}
