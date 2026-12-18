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
        transform.Rotate(90,0,0);//rotate to face forwards rather than up
        missileRb.AddForce(transform.up*missileSpeed, ForceMode.Impulse);//add force selected in editor
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        //only destroy if it hits wall or terrain, destroy on wall.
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
