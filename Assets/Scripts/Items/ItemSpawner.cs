using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public ItemBase[] itemPrefabs;

    private GameManager _gameManager;

    private float radius;
    [SerializeField] float spawnRateMin = 2f;
    [SerializeField] float spawnRateMax = 4f;
    private float spawnRate;
    private float timer = 0;

    void Start()
    {
        _gameManager = FindAnyObjectByType<GameManager>();
        radius = GetComponent<SphereCollider>().radius / 2;
        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            timer = 0;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);

            Vector3 rdmPos = new(Random.Range(-radius, radius), 0, Random.Range(-radius, radius));
            int idx = Random.Range(0, itemPrefabs.Length);
            ItemBase ItemGO = Instantiate(itemPrefabs[idx], rdmPos, transform.rotation);
            ItemGO.Initialize(_gameManager);
        }

    }
}
