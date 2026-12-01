using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaAttackTurret : MonoBehaviour
{
    public float turretRadius = 3f;
    public float attackDelay = 2f;
    public float damage = 4f;
    public DamageType damageType = DamageType.Basic;
    public GameObject towerRadiusPrefab;
    private IEnumerator Start()
    {
        while (true)
        {
            yield return StartCoroutine(EnemyAbility.AttackWait(transform, attackDelay));
            HashSet<EnemyModifiers> hit = new HashSet<EnemyModifiers>();
            foreach (Collider2D collider in Physics2D.OverlapCircleAll(transform.position, turretRadius * BufferTurret.AttackRangeMultiplier(transform)))
            {
                EnemyModifiers enemy = collider.GetComponentInParent<EnemyModifiers>();
                if (enemy != null && hit.Add(enemy)) enemy.ApplyDamage(damage, damageType, 0, transform);
            }
        }
    }
}
