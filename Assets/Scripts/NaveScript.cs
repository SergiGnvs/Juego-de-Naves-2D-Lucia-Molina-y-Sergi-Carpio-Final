using UnityEngine;

public class NaveScript : MonoBehaviour
{
    public GameObject BalaPrefab;
    public Transform arma;
    //Atributo para almacenar una referencia al componente
    private Rigidbody2D rbNave2D;
    public float movementSpeed = 10.0f;
    public float cooldown = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Recuperar el componente
        rbNave2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        cooldown -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Disparar();
        }
    }
    //Las f�sicas tienen que ir aqu�
    private void FixedUpdate()
    {
        //Valor entre -1 (Izquierda) y +1 (Derecha) que indica si se ha pulsado el teclado, movido el joystick etc
        float movement = Input.GetAxis("Horizontal");
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.right * movement * movementSpeed;


        //rigidbody2D.AddForce(Vector2.right * movement * movementSpeed);
        
    }

    void Disparar()
    {
        if(cooldown <= 0)
        {
            GameObject bala = Instantiate(BalaPrefab, arma.position, Quaternion.identity);
            cooldown = 1;
        }
        
        
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        
        Destroy(gameObject);

       
    }
}

