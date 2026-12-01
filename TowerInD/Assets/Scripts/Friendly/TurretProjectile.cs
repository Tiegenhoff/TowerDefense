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
    private TurretUpgrade owner;
    private int piercesRemaining;

    public void Configure(Vector2 dir, Transform trackedTarget, float projectileSpeed, float shotDamage,
        float trueAmount, DamageType type, bool canPierce, float range, float chance, float splash, TurretUpgrade source = null)
    {
        direction = dir.normalized; target = trackedTarget; speed = Mathf.Max(.1f, projectileSpeed);
        damage = shotDamage; trueDamage = trueAmount; damageType = type; piercing = canPierce;
        maxDistance = Mathf.Max(.5f, range); splinterChance = chance; splinterDamage = splash;
        owner = source;
        piercesRemaining = owner != null && owner.kind == TowerKind.Sniper && owner.path == UpgradePath.Brick ? owner.thirdLevel : int.MaxValue;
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
            EnemyAbility blocker = enemy.GetComponent<EnemyAbility>();
            if (!piercing && blocker != null && blocker.BlocksSmallProjectile)
            {
                Destroy(gameObject);
                return;
            }
            Vector3 hitPosition = enemy.transform.position;
            float shotDamage = damage * (owner != null ? owner.SniperHitMultiplier(enemy) : 1f);
            Transform source = owner != null ? owner.transform : null;
            enemy.ApplyDamage(shotDamage, damageType, trueDamage, source);
            if (owner != null && owner.kind == TowerKind.Sniper && owner.secondLevel > 0)
            {
                if (owner.path == UpgradePath.Wood)
                {
                    EnemyModifiers nearest = null; float min = 1.5f;
                    foreach (Collider2D c in Physics2D.OverlapCircleAll(hitPosition, 1.5f))
                    {
                        EnemyModifiers other = c.GetComponentInParent<EnemyModifiers>();
                        if (other == null || other == enemy || other.IsDefeated) continue;
                        float dist = Vector2.Distance(hitPosition, other.transform.position);
                        if (dist < min) { min = dist; nearest = other; }
                    }
                    if (nearest != null) nearest.ApplyDamage(shotDamage * .15f * owner.secondLevel, damageType, 0f, source);
                }
                else if (owner.path == UpgradePath.Brick)
                {
                    HashSet<EnemyModifiers> splashTargets = new HashSet<EnemyModifiers>();
                    foreach (Collider2D c in Physics2D.OverlapCircleAll(hitPosition, .8f))
                    {
                        EnemyModifiers other = c.GetComponentInParent<EnemyModifiers>();
                        if (other != null && other != enemy && splashTargets.Add(other)) other.ApplyDamage(shotDamage * .15f * owner.secondLevel, DamageType.Explosive, 0f, source);
                    }
                }
            }
            if (splinterChance > 0f && Random.value < splinterChance)
            {
                HashSet<EnemyModifiers> seen = new HashSet<EnemyModifiers>();
                foreach (Collider2D other in Physics2D.OverlapCircleAll(hitPosition, .7f))
                {
                    EnemyModifiers nearby = other.GetComponentInParent<EnemyModifiers>();
                    if (nearby != null && nearby != enemy && seen.Add(nearby)) nearby.ApplyDamage(splinterDamage, damageType, 0f, source);
                }
            }
            if (!piercing || piercesRemaining-- <= 0) { Destroy(gameObject); return; }
        }
        transform.position = next; previous = next; travelled += distance;
        if (travelled >= maxDistance) Destroy(gameObject);
    }
}
