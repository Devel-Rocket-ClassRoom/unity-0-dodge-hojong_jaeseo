using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [SerializeField]
    private float spawnRateMin = 0.5f;
    [SerializeField]
    private float spawnRateMax = 3f;

    [SerializeField]
    private GameObject[] bulletPrefab;

    private Transform target;
    private float spawnRate;
    private float timeAfterSpawn;

    private void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        target = go?.transform;

        spawnRate = Random.Range(spawnRateMin, spawnRateMax);

    }

    private void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);

            int idx = Random.Range(0, bulletPrefab.Length);
            GameObject bulletGO = Instantiate(bulletPrefab[idx], transform.position, transform.rotation);
            bulletGO.transform.LookAt(target);
        }
    }
}
