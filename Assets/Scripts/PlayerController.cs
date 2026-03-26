using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float rollSpeedMultiplier = 0.7f;
    public float rollDuration = 0.3f;
    public float rollCooldown = 1.5f;

    private int hp = 3;
    private float lastHit = 1;
    private float rollTimer = 0f;
    private float rollCooldownTimer = 0f;
    private bool isRolling = false;
    private Vector3 rollDirection;
    private Vector3 rollAxis;
    private Quaternion uprightRotation;

    private Rigidbody rigidBody;
    private new Renderer renderer;
    public GameManager gameManager;
    public TextMeshProUGUI hpText;

    private void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        renderer = GetComponent<Renderer>();
        uprightRotation = transform.rotation;
    }

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 direction = new(h, 0f, v);
        direction = Vector3.ClampMagnitude(direction, gameManager.playerMoveSpdRatio * 1.2f);

        rollCooldownTimer -= Time.deltaTime;

        if (isRolling)
        {
            rollTimer -= Time.deltaTime;
            rigidBody.linearVelocity = rollDirection * speed * rollSpeedMultiplier * gameManager.playerMoveSpdRatio;

            float rotateAngle = 360f / rollDuration * Time.deltaTime;
            transform.Rotate(rollAxis, rotateAngle, Space.World);

            if (rollTimer <= 0f)
            {
                isRolling = false;
                transform.rotation = uprightRotation;
            }
        }
        else
        {
            rigidBody.linearVelocity = direction * speed * gameManager.playerMoveSpdRatio;

            if (rollCooldownTimer <= 0f && Input.GetKeyDown(KeyCode.Space))
            {
                Vector3 rollDir = direction.normalized;
                if (rollDir == Vector3.zero)
                    rollDir = transform.forward;

                isRolling = true;
                rollTimer = rollDuration;
                rollCooldownTimer = rollCooldown;
                rollDirection = rollDir;
                rollAxis = Vector3.Cross(Vector3.up, rollDir).normalized;
            }
        }

        lastHit += Time.deltaTime;
        if (lastHit < 1)
        {
            renderer.enabled = !renderer.enabled;
        }
        else
        {
            renderer.enabled = true;
        }
    }

    public void Hit()
    {
        if (isRolling) return;

        if (lastHit > 1)
        {
            hp -= 1;
            lastHit = Time.deltaTime;
            hpText.text = new string('♥', hp);

            if (hp <= 0)
            {
                gameObject.SetActive(false);
                gameManager?.EndGame();
            }

            lastHit = 0;
        }
    }
}
