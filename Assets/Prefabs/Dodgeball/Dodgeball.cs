using UnityEngine;

public class Dodgeball : MonoBehaviour
{
    public float speed = 10.0f;

    public Vector3 moveDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime * moveDirection);
    }

    void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        if (other.CompareTag("Target"))
        {
            Destroy(other.gameObject);
        }
    }
}
