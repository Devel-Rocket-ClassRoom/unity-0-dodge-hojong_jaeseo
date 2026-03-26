using UnityEngine;

public class MoveUpItem : ItemBase
{
    public float upScale = 1.5f;

    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            base.OnTriggerEnter(other); // destroy
            triggered?.Invoke(upScale);
        }
    }

    public override void Initialize(GameManager manager)
    {
        triggered += manager.ChangePlayerSpeed;
    }
}