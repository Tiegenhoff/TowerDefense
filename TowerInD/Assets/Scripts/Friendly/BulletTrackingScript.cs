// Author: Brandon Birman
// Current Revision Date: 11/24/2026
// Purpose: Track enemy targets within a circle of the turret and fire a projectile at them
// References: None

using UnityEngine;

public class BulletTrackingScript : MonoBehaviour
{
    private GameObject enemy;
    private GameObject turret;
    private Collider2D enemyCollider;
    private Rigidbody2D bulletCollider;
    private EnemyModifiers enemyStats;
    private Transform enemyTransform;
    public string bulletType;
    private float speed;
    public float bulletDamage;

    void Start()
    {
        // Set turret as parent object of the bullet
        turret = transform.parent.gameObject;

        // Get enemy gameobject and its collider from the turret's target
        enemy = turret.GetComponent<BulletScript>().player;
        enemyTransform = enemy.transform;
        enemyCollider = enemy.GetComponent<Collider2D>();
        bulletCollider = GetComponent<Rigidbody2D>();
        enemyStats = enemy.GetComponent<EnemyModifiers>();

        // Get bullet's speed
        speed = gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude;

    }

    private static DamageType ParseDamageType(string value)
    {
        DamageType result;
        if (string.Equals(value, "explosives", System.StringComparison.OrdinalIgnoreCase)) return DamageType.Explosive;
        return System.Enum.TryParse(value, true, out result) ? result : DamageType.Basic;
    }

    void Update()
    {
        // If the enemy exists, face and move towards it
        if (enemy != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemy.transform.position, speed * Time.deltaTime);
            Vector3 enemyDirection = enemyTransform.position - transform.position;
            // An improvement in tracking, aims a little ahead of the center of the enemy, towards edge of map
            enemyDirection.x += 0.25f;
            enemyDirection.y += 0.25f;
            float angle = Mathf.Atan2(enemyDirection.y, enemyDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle - 90f));
        }
        // otherwise, destroy bullet after 0.01 seconds
        else
        {
            Destroy(gameObject, 0.01f);
            enabled = false;
        }

        // Self destruct after 0.01 seconds if enemy no longer exists
        if (enemy == null)
        {
            Destroy(gameObject, 0.01f);
            enabled = false;
        }

        // If bullet and enemy are touching, both destruct
        else if (bulletCollider.IsTouching(enemyCollider))
        { 
            EnemyAbility blocker = enemyStats != null ? enemyStats.GetComponent<EnemyAbility>() : null;
            if (enemyStats != null && (blocker == null || !blocker.BlocksSmallProjectile))
                enemyStats.ApplyDamage(bulletDamage, ParseDamageType(bulletType), 0, turret != null ? turret.transform : null);
            Destroy(gameObject);
            enabled = false;
        }
    }
}