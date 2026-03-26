using System;
using Mono.Cecil.Cil;
using UnityEngine;

public class BoardSlowItem : ItemBase
{
    public float downScale = 0.4f;

    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            base.OnTriggerEnter(other); // destroy
            triggered?.Invoke(downScale);
        }
    }

    public override void Initialize(GameManager manager)
    {
        triggered += manager.ChangeBoaredSpeed;
    }
}