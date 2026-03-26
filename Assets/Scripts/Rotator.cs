using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] float _rotationSpeed = 60f;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        transform.Rotate(0f, _rotationSpeed * Time.deltaTime * gameManager.boardSpdRatio, 0f);
    }

}
