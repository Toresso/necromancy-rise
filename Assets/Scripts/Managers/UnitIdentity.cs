using UnityEngine;

public enum UnitTeam
{
    Player,
    Enemy,
    Tower,
    Minion,
    Lich
}

public class UnitIdentity : MonoBehaviour
{
    public UnitTeam team = UnitTeam.Enemy;

    private void OnEnable()
    {
        if (UnitManager.Instance) UnitManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        if (UnitManager.Instance) UnitManager.Instance.Unregister(this);
    }
}
