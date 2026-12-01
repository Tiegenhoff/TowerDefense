// Author: Brandon Birman
// Current Revision Date: 11/24/2026
// Purpose: Track enemy targets within a circle of the turret and fire a projectile at them
// References: Most of this code was created by Austin for a similiar purpose

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class BulletScript : MonoBehaviour
{
    public GameObject bulletPrefab; //the bullet in question
    public GameObject towerRadiusPrefab; // Sprite for turret radius
    public int bulletCount; //amount of bullets spawned
    public int radius; //360 how much room to spawn the bullets
    public float turretRadius; // How far the turret scans for targets
    public bool AimAtPlr; //else random
    public int repeatShot; //direct follow up shots
    public float repeatShotDelay; //delay between repeat shots
    public float delay; //time between sending another round of bullets
    public float velocity; //speed of the bullets
    public GameObject player; // enemy being targeted

    // Start BulletRoutine() without any call from another function, can remove if spawning function calls startBulletRoutine() instead
    private void Start()
    {
        StartCoroutine(BulletRoutine());
    }

    public void startBulletRoutine()
    {
        StartCoroutine(BulletRoutine());
    }

    IEnumerator BulletRoutine()
    {

        while (true)
        {
            // Checks if any enemies exist within the turret's radius
            player = FindTarget(turretRadius * BufferTurret.AttackRangeMultiplier(transform));
            if (player == null)
            {
                //Debug.Log("No enemies present");
                yield return new WaitForSeconds(0.1f);
                continue;
            }

            TurretUpgrade upgrade = GetComponent<TurretUpgrade>();
            if (upgrade != null)
            {
                FireUpgradeable(upgrade);
                yield return StartCoroutine(EnemyAbility.AttackWait(transform, delay));
                continue;
            }

                float defAngle = GetAngle(AimAtPlr);
            float angle;

            for (int i = 0; i < repeatShot + 1; i++)
            {
                //need to split the area into say bullet count and then get the middle of each of those areas.
                angle = defAngle - (radius / 2);
                for (int j = 0; j < bulletCount; j++)
                {
                    angle += (radius / bulletCount) / 2;
                    //spawn bullet
                    //Vector2 offset = Vector2.zero;
                    //offset = (angle > 90 && angle < 270) ? -offset : offset;
                    Vector3 angleSet = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f);

                    GameObject bullet = Instantiate(bulletPrefab, (transform.position + angleSet), Quaternion.identity, transform);

                    if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D rd)) {
                        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                        rb.AddForce(angleSet * velocity, ForceMode2D.Impulse);
                    }

                    angle += (radius / bulletCount)/2;
                }
                yield return new WaitForSeconds(repeatShotDelay);
            }
            yield return StartCoroutine(EnemyAbility.AttackWait(transform, delay));
        }
    }

    private void FireUpgradeable(TurretUpgrade upgrade)
    {
        if (player == null || bulletPrefab == null) return;
        if (upgrade.kind == TowerKind.Bomb) { FireBomb(upgrade); return; }
        BulletTrackingScript template = bulletPrefab.GetComponent<BulletTrackingScript>();
        if (template == null) return;
        Vector2 dir = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
        float baseDamage = template.bulletDamage * upgrade.DamageMultiplier * (upgrade.kind == TowerKind.Sniper ? 5f : 1f);
        if (upgrade.kind == TowerKind.Sniper && upgrade.path == UpgradePath.Wood && Random.value < .08f * upgrade.secondLevel) baseDamage *= 2f;
        Shoot(upgrade, dir, player.transform, baseDamage, template.bulletDamage * (upgrade.kind == TowerKind.Sniper ? 5f : 1f) * upgrade.TrueDamageFraction);
        if (upgrade.kind == TowerKind.Basic && upgrade.path == UpgradePath.Wood && upgrade.secondLevel > 0)
        {
            float sideDamage = Mathf.Round(baseDamage * .3f * upgrade.secondLevel);
            Shoot(upgrade, Rotate(dir, -20f), null, sideDamage, 0f);
            Shoot(upgrade, Rotate(dir, 20f), null, sideDamage, 0f);
        }
        if (upgrade.kind == TowerKind.Basic && upgrade.path == UpgradePath.Brick && upgrade.secondLevel > 0)
            for (int i = 0; i < upgrade.secondLevel * 2; i++)
                Shoot(upgrade, Rotate(dir, Random.Range(-20f, 20f)), null, baseDamage, 0f);
    }

    private void Shoot(TurretUpgrade upgrade, Vector2 direction, Transform target, float damage, float trueDamage)
    {
        GameObject shot = Instantiate(bulletPrefab, transform.position + (Vector3)(direction * .3f), Quaternion.identity);
        TurretProjectile projectile = shot.AddComponent<TurretProjectile>();
        float chance = upgrade.kind == TowerKind.Basic && upgrade.path == UpgradePath.Wood ? .15f * upgrade.thirdLevel : 0f;
        projectile.Configure(direction, target, velocity, damage, trueDamage, upgrade.ShotType, upgrade.Piercing,
            turretRadius * BufferTurret.AttackRangeMultiplier(transform) * 2f, chance, damage * chance, upgrade);
    }

    private void FireBomb(TurretUpgrade upgrade)
    {
        CannonTrackingScript cannon = bulletPrefab.GetComponent<CannonTrackingScript>();
        if (cannon == null || player == null) return;
        Vector2 direction = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
        int count = upgrade.path == UpgradePath.Brick && upgrade.thirdLevel > 0 ? 3 : 1;
        float fraction = count > 1 ? .25f + .1f * upgrade.thirdLevel : 1f;
        float blast = cannon.explosionRadius;
        if (upgrade.path == UpgradePath.Wood) blast *= 1f + .1f * upgrade.secondLevel;
        if (upgrade.path == UpgradePath.Brick) blast *= 1.2f * (1f + .2f * upgrade.secondLevel);
        if (upgrade.path == UpgradePath.Steel) blast *= 1f + .25f * upgrade.secondLevel;
        for (int i = 0; i < count; i++)
        {
            Vector2 dir = Rotate(direction, i == 1 ? -15f : i == 2 ? 15f : 0f);
            float distance = Vector2.Distance(transform.position, player.transform.position);
            Vector3 impact = transform.position + (Vector3)(dir * distance);
            GameObject obj = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            BombProjectile bomb = obj.AddComponent<BombProjectile>();
            bomb.Configure(impact, cannon.speed, cannon.bulletDamage * upgrade.DamageMultiplier * fraction,
                blast, upgrade.path == UpgradePath.Wood ? upgrade.thirdLevel : 0, upgrade);
        }
    }

    private Vector2 Rotate(Vector2 direction, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        return new Vector2(direction.x * Mathf.Cos(r) - direction.y * Mathf.Sin(r),
            direction.x * Mathf.Sin(r) + direction.y * Mathf.Cos(r));
    }

    float GetAngle(bool plyrORandom)
    {
        float angle = 0;
        if (plyrORandom)
        {
            Vector3 plyrPos = player.transform.position;
            plyrPos.z = 0f;

            Vector2 direction = (plyrPos - transform.position).normalized;
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }
        else
        {
            angle = Random.Range(0f, 360f);
        }

        return angle;
    }

    // Checks within a circle radius from the turret for enemies
    GameObject FindTarget(float turretRadius)
    {
        Targeting targeting = GetComponent<Targeting>();
        if (targeting == null) targeting = gameObject.AddComponent<Targeting>();
        EnemyModifiers target = targeting.Find(turretRadius);
        return target != null ? target.gameObject : null;
    }
}
