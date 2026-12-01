using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Periodically damages every enemy in range.
public class PulseTurret : MonoBehaviour
{
    public float turretRadius = 2f;
    public float pulseDelay = 2f;
    public float damage = 10f;
    public DamageType damageType = DamageType.Basic;
    public LayerMask enemyLayers = ~0;
    public GameObject towerRadiusPrefab;
    public GameObject pulseEffectPrefab;
    private GameObject radiusVisual;

    private void OnEnable()
    {
        StartCoroutine(PulseRoutine());
    }

    private IEnumerator PulseRoutine()
    {
        while (true)
        {
            yield return StartCoroutine(EnemyAbility.AttackWait(transform, pulseDelay));
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, Mathf.Max(0f, turretRadius * BufferTurret.AttackRangeMultiplier(transform)), enemyLayers);
            HashSet<Pathing> enemies = new HashSet<Pathing>();
            foreach (Collider2D hit in hits)
            {
                Pathing enemy = hit.GetComponentInParent<Pathing>();
                if (enemy != null && enemy.isActiveAndEnabled) enemies.Add(enemy);
            }
            if (enemies.Count == 0) continue;
            if (pulseEffectPrefab != null)
            {
                GameObject effect = Instantiate(pulseEffectPrefab, transform.position, Quaternion.identity);
                Destroy(effect, 2f);
            }
            foreach (Pathing enemy in enemies)
            {
                EnemyModifiers stats = enemy.GetComponent<EnemyModifiers>();
                if (stats != null) stats.ApplyDamage(damage, damageType, 0, transform);
                else
                {
                    EnemyMaterialDrop drop = enemy.GetComponent<EnemyMaterialDrop>();
                    if (drop != null) drop.DropMaterial();
                    Destroy(enemy.gameObject);
                }
            }
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (radiusVisual != null) Destroy(radiusVisual);
        radiusVisual = null;
    }
}
