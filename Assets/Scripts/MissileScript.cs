using UnityEngine;

public class MissileScript : MonoBehaviour
{
    [SerializeField] private float missileSpeed;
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
        }
        Destroy(gameObject);
    }
}
