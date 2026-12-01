using System.Collections.Generic;
using UnityEngine;

public class BombProjectile : MonoBehaviour
{
    private Vector3 impact;
    private float speed, damage, radius;
    private int burnLevel;
    private TurretUpgrade owner;
    public void Configure(Vector3 point, float projectileSpeed, float power, float blastRadius, int burning, TurretUpgrade source)
    {
        impact = point; speed = Mathf.Max(.1f, projectileSpeed); damage = power; radius = blastRadius; burnLevel = burning; owner = source;
        CannonTrackingScript old = GetComponent<CannonTrackingScript>(); if (old != null) old.enabled = false;
        Rigidbody2D rb = GetComponent<Rigidbody2D>(); if (rb != null) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
    }
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, impact, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, impact) > .01f) return;
        HashSet<EnemyModifiers> hit = new HashSet<EnemyModifiers>();
        Transform source = owner != null ? owner.transform : null;
        foreach (Collider2D c in Physics2D.OverlapCircleAll(impact, radius))
        {
            EnemyModifiers enemy = c.GetComponentInParent<EnemyModifiers>();
            if (enemy == null || !hit.Add(enemy)) continue;
            enemy.ApplyDamage(damage, DamageType.Explosive, 0, source);
            if (burnLevel > 0 && !enemy.IsDefeated) enemy.ApplyBurn(damage * .1f * burnLevel, source);
        }
        Destroy(gameObject);
    }
}
