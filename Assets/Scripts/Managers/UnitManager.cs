using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    public static UnitManager Instance;

    private readonly HashSet<Transform> allies  = new HashSet<Transform>();
    private readonly HashSet<Transform> enemies = new HashSet<Transform>();
    private readonly HashSet<Transform> towers  = new HashSet<Transform>();
    private readonly HashSet<Transform> minions = new HashSet<Transform>();
    private Transform lich;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Register(UnitIdentity id)
    {
        if (!id) return;
        var t = id.transform;

        switch (id.team)
        {
            case UnitTeam.Player: allies.Add(t); break;
            case UnitTeam.Minion: minions.Add(t); allies.Add(t); break;
            case UnitTeam.Tower:  towers.Add(t); allies.Add(t); break;
            case UnitTeam.Lich:   lich = t; allies.Add(t); break;
            case UnitTeam.Enemy:
            default: enemies.Add(t); break;
        }
    }

    public void Unregister(UnitIdentity id)
    {
        if (!id) return;
        var t = id.transform;

        allies.Remove(t);
        enemies.Remove(t);
        towers.Remove(t);
        minions.Remove(t);
        if (lich == t) lich = null;
    }

    public Transform GetNearestEnemy(Vector3 pos)
    {
        Transform best = null;
        float bd = float.MaxValue;
        foreach (var e in enemies)
        {
            if (!e) continue;
            float d = (e.position - pos).sqrMagnitude;
            if (d < bd) { bd = d; best = e; }
        }
        return best;
    }

    public Transform GetNearestEnemyInRange(Vector3 pos, float range)
    {
        float r2 = range * range;
        Transform best = null;
        float bd = float.MaxValue;
        foreach (var e in enemies)
        {
            if (!e) continue;
            float d = (e.position - pos).sqrMagnitude;
            if (d <= r2 && d < bd) { bd = d; best = e; }
        }
        return best;
    }

    public Transform GetNearestAlly(Vector3 pos)
    {
        Transform best = null;
        float bd = float.MaxValue;
        foreach (var a in allies)
        {
            if (!a) continue;
            float d = (a.position - pos).sqrMagnitude;
            if (d < bd) { bd = d; best = a; }
        }
        return best;
    }
}
