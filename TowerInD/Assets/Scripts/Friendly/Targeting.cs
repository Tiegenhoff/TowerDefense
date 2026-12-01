using System.Collections.Generic;
using UnityEngine;

public enum TargetPriority { First, Last, Strongest, Weakest, Nearest }

public class Targeting : MonoBehaviour
{
    public TargetPriority priority = TargetPriority.First;
    public void Cycle() { priority = (TargetPriority)(((int)priority + 1) % 5); }
    public EnemyModifiers Find(float range)
    {
        EnemyModifiers best = null;
        float bestScore = float.NegativeInfinity;
        HashSet<EnemyModifiers> seen = new HashSet<EnemyModifiers>();
        foreach (Collider2D c in Physics2D.OverlapCircleAll(transform.position, Mathf.Max(0f, range)))
        {
            EnemyModifiers enemy = c.GetComponentInParent<EnemyModifiers>();
            if (enemy == null || enemy.IsDefeated || !seen.Add(enemy)) continue;
            Pathing path = enemy.GetComponent<Pathing>();
            float progress = path != null ? path.Progress : 0f;
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            float score = priority == TargetPriority.First ? progress : priority == TargetPriority.Last ? -progress :
                priority == TargetPriority.Strongest ? enemy.enemyHealth : priority == TargetPriority.Weakest ? -enemy.enemyHealth : -distance;
            if (best == null || score > bestScore) { best = enemy; bestScore = score; }
        }
        return best;
    }
}
