using System;
using Mono.Cecil.Cil;
using UnityEngine;

public class ClearBulletItem : ItemBase
{
    GameManager gm;
    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
    }

    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            base.OnTriggerEnter(other); // destroy
            gm?.CallClearBulletEvent();
        }
    }
}