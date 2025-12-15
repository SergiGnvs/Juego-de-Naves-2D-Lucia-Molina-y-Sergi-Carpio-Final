using TMPro;
using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    public GameObject EnemigoPrefab;
    public int maxEnemigos = 5;
    public Canvas canvas;
    


    private GameObject message;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //textComponent.text = "Game Over";
        //Bucle de creación de Enemigos
        for (int i = 0; i < maxEnemigos; i++)
        {
            
            GameObject Enemigo = Instantiate(EnemigoPrefab);
            
            //Obtener un componente -> GetComponent
            EnemigoScript os = Enemigo.GetComponent<EnemigoScript>();
            //Obtener el componente del script
            GameManagerScript gms = gameObject.GetComponent<GameManagerScript>();
            //Conectar
            os.gameManagerScript = gms;
        }
        canvas.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        
        canvas.gameObject.SetActive(true);


        Debug.Log("Hemos colisionado, soy " + name);
        Debug.Log("He colisionado con " + collider.gameObject.name);
    }

}
