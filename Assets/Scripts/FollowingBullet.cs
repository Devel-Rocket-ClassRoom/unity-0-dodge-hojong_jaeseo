using UnityEngine;

public class FollowingBullet : MonoBehaviour
{
    public float speed = 6f;

    private Rigidbody rigidBody;
    private GameObject target;

    private GameManager gm;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();

        target = GameObject.FindWithTag("Player");

        Destroy(gameObject, 5f);
        gm = FindFirstObjectByType<GameManager>();
        gm.clearBullet += destroyThis;
    }

    void Update()
    {
        transform.LookAt(target?.transform);
        rigidBody.linearVelocity = transform.forward * speed;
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
