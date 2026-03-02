using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Jobs;

public class PipeMove : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 5;
    [SerializeField] private float Deadzone = -30;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;

        if (transform.position.x < Deadzone)
        {
            Debug.Log("Pipe Deleted");
            Destroy(gameObject);
        }

    }
}
