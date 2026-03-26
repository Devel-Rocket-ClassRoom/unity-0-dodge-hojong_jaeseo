using System;
using UnityEngine;

public abstract class ItemBase : MonoBehaviour
{
    private float rotationSpeed = 30f;

    public Action<float> triggered;

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
        transform.position = new Vector3(transform.position.x, 1 + Mathf.Sin(Time.time) * 0.5f, transform.position.z);
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }

    public virtual void Initialize(GameManager manager) { }
}
