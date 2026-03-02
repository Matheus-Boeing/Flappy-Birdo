using UnityEngine;

public class Spawner : MonoBehaviour
{

    [SerializeField] private GameObject Pipe;
    [SerializeField] private float spawnRate = 2;
    private float timer = 0;
    [SerializeField] private float Altura = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawnpipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else 
        {
            Spawnpipe();
            timer = 0;
        }
    }
    void Spawnpipe() 
    {
        float PontoMaisBaixo = transform.position.y - Altura;
        float PontoMaisAlto = transform.position.y + Altura;

        Instantiate(Pipe, new Vector3(transform.position.x, Random.Range(PontoMaisAlto, PontoMaisBaixo),0), transform.rotation);
    }



}

