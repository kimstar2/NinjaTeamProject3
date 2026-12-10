using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;

public abstract class AbstractAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected AbstractBoss boss;

    protected bool GetBoss()
    {
        if (boss != null) return true;
        if (Self == null || Self.Value == null) return false;

        boss = Self.Value.GetComponent<AbstractBoss>();
        return boss != null;
    }
}
