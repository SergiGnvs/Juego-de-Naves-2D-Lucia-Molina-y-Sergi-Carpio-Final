using System.Collections;
using UnityEngine;

public class PruebaScript : MonoBehaviour
{
    public GameObject EnemigoPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(GenerateEnemigo), 0.0f, 2.0f);
        //
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GenerateEnemigo()
    {
        GameObject enemy = Instantiate(EnemigoPrefab);
    }
    IEnumerator CorrutinaGenerateEnemy()
    {
        yield return new WaitForSeconds(Random.Range(2,10));
        GenerateEnemigo();
        //StartCoroutine(CorrutinaGenerateEnemigo);
    }
}
