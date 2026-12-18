using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [SerializeField] private float bulletSpeed;
    private Rigidbody bulletRb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletRb = GetComponent<Rigidbody>();
        transform.Rotate(90,0,0);
        transform.Rotate(Random.Range(-2, 2), 0, Random.Range(-2, 2));
        bulletRb.AddForce(transform.up*bulletSpeed, ForceMode.Impulse);
        Invoke("DestroyBullet", 2f);
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Target"))
        {
            Destroy(other.gameObject);
        }
        Destroy(gameObject);
    }

    void DestroyBullet()
    {
        Destroy(gameObject);
    }
}
