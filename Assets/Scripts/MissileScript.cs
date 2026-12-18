using UnityEngine;

public class MissileScript : MonoBehaviour
{
    [SerializeField] private float missileSpeed;
    [SerializeField] private GameObject explosion;
    private Rigidbody missileRb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        missileRb = GetComponent<Rigidbody>();
        transform.Rotate(90,0,0);
        missileRb.AddForce(transform.up*missileSpeed, ForceMode.Impulse);
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            Destroy(other.gameObject);
            Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Terrain"))
        {
            Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
