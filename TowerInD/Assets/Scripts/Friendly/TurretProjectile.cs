using System.Collections.Generic;
using UnityEngine;

public class TurretProjectile : MonoBehaviour
{
    private Vector2 direction;
    private Transform target;
    private float speed, damage, trueDamage, maxDistance, travelled;
    private DamageType damageType;
    private bool piercing;
    private float splinterChance, splinterDamage;
    private readonly HashSet<EnemyModifiers> hit = new HashSet<EnemyModifiers>();
    private Vector3 previous;

    public void Configure(Vector2 dir, Transform trackedTarget, float projectileSpeed, float shotDamage,
        float trueAmount, DamageType type, bool canPierce, float range, float chance, float splash)
    {
        direction = dir.normalized; target = trackedTarget; speed = Mathf.Max(.1f, projectileSpeed);
        damage = shotDamage; trueDamage = trueAmount; damageType = type; piercing = canPierce;
        maxDistance = Mathf.Max(.5f, range); splinterChance = chance; splinterDamage = splash;
        previous = transform.position;
        BulletTrackingScript old = GetComponent<BulletTrackingScript>();
        if (old != null) old.enabled = false;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
    }

    private void Update()
    {
        if (target != null && hit.Count == 0) direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
        Vector3 next = transform.position + (Vector3)(direction * speed * Time.deltaTime);
        float distance = Vector2.Distance(previous, next);
        RaycastHit2D[] contacts = Physics2D.CircleCastAll(previous, .12f, direction, distance);
        foreach (RaycastHit2D contact in contacts)
        {
            EnemyModifiers enemy = contact.collider.GetComponentInParent<EnemyModifiers>();
            if (enemy == null || enemy.IsDefeated || !hit.Add(enemy)) continue;
            Vector3 hitPosition = enemy.transform.position;
            enemy.ApplyDamage(damage, damageType, trueDamage);
            if (splinterChance > 0f && Random.value < splinterChance)
            {
                HashSet<EnemyModifiers> seen = new HashSet<EnemyModifiers>();
                foreach (Collider2D other in Physics2D.OverlapCircleAll(hitPosition, .7f))
                {
                    EnemyModifiers nearby = other.GetComponentInParent<EnemyModifiers>();
                    if (nearby != null && nearby != enemy && seen.Add(nearby)) nearby.ApplyDamage(splinterDamage, damageType);
                }
            }
            if (!piercing) { Destroy(gameObject); return; }
        }
        transform.position = next; previous = next; travelled += distance;
        if (travelled >= maxDistance) Destroy(gameObject);
    }
}
