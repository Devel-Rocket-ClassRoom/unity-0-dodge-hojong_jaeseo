using UnityEngine;

public class DefaultBullet : MonoBehaviour
{
    public float speed = 8f;
    private Rigidbody rigidBody;

    private GameManager gm;
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.linearVelocity = transform.forward * speed;
        gm = FindFirstObjectByType<GameManager>();
        gm.clearBullet += destroyThis;

        Destroy(gameObject, 3f);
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
