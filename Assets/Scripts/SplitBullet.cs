using UnityEngine;

public class SplitBullet : MonoBehaviour
{
    public float speed = 4f;
    private float splitTime = 1f;
    private float timer = 0f;

    private Rigidbody rigidBody;
    public GameObject childBulletPref;

    private GameManager gm;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.linearVelocity = transform.forward * speed;
        gm = FindFirstObjectByType<GameManager>();
        gm.clearBullet += destroyThis;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= splitTime)
        {
            timer = 0;
            Instantiate(childBulletPref, transform.position, transform.rotation * Quaternion.Euler(0, -25, 0));
            Instantiate(childBulletPref, transform.position, transform.rotation);
            Instantiate(childBulletPref, transform.position, transform.rotation * Quaternion.Euler(0, 25, 0));
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        gm.clearBullet -= destroyThis;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.Hit();
            Destroy(gameObject);
        }
    }

    private void destroyThis()
    {
        Destroy(gameObject);
    }
}
