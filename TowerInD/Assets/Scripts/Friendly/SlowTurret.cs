using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowTurret : MonoBehaviour
{
    public float turretRadius = 1.5f;
    [Range(.05f, 1f)] public float speedMultiplier = .8f;
    public float scanInterval = .1f;
    public LayerMask enemyLayers = ~0;
    public GameObject towerRadiusPrefab;
    public Sprite resinSprite;
    private readonly HashSet<Pathing> affected = new HashSet<Pathing>();
    private GameObject radiusVisual;
    private float nextQuake;
    private bool quakeEnabled;
    private float EffectiveRange => turretRadius * BufferTurret.AttackRangeMultiplier(transform);
    public bool Affects(EnemyModifiers enemy) => enemy != null && affected.Contains(enemy.GetComponent<Pathing>());

    private void OnEnable()
    {
        if (towerRadiusPrefab != null)
        {
            radiusVisual = Instantiate(towerRadiusPrefab, transform.position, Quaternion.identity, transform);
            foreach (SpriteRenderer sr in radiusVisual.GetComponentsInChildren<SpriteRenderer>()) sr.color = new Color(.5f, .85f, 1f, .3f);
        }
        nextQuake = Time.time + 20f;
        StartCoroutine(ScanEnemies());
    }
    private void Update()
    {
        if (radiusVisual == null) return;
        SpriteRenderer sr = radiusVisual.GetComponentInChildren<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;
        Vector3 size = sr.sprite.bounds.size, parent = transform.lossyScale;
        radiusVisual.transform.localScale = new Vector3(2 * EffectiveRange / Mathf.Max(.001f, size.x * Mathf.Abs(parent.x)), 2 * EffectiveRange / Mathf.Max(.001f, size.y * Mathf.Abs(parent.y)), 1);
    }
    private IEnumerator ScanEnemies()
    {
        while (true)
        {
            HashSet<Pathing> inside = new HashSet<Pathing>();
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, Mathf.Max(0f, EffectiveRange), enemyLayers))
            {
                Pathing enemy = hit.GetComponentInParent<Pathing>();
                if (enemy == null || !enemy.isActiveAndEnabled) continue;
                inside.Add(enemy);
                enemy.SetSlow(this, speedMultiplier);
            }
            foreach (Pathing enemy in affected) if (enemy != null && !inside.Contains(enemy)) enemy.RemoveSlow(this);
            affected.Clear();
            foreach (Pathing enemy in inside)
                affected.Add(enemy);
            TurretUpgrade upgrade = GetComponent<TurretUpgrade>();
            bool canQuake = upgrade != null && upgrade.path == UpgradePath.Brick && upgrade.thirdLevel > 0;
            if (canQuake && !quakeEnabled) nextQuake = Time.time + 20f;
            quakeEnabled = canQuake;
            if (canQuake && Time.time >= nextQuake)
            {
                HashSet<Pathing> frozen = new HashSet<Pathing>();
                foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, EffectiveRange * 2, enemyLayers))
                {
                    Pathing enemy = hit.GetComponentInParent<Pathing>();
                    if (enemy != null && frozen.Add(enemy)) enemy.Freeze(1f);
                }
                nextQuake = Time.time + Mathf.Max(1f, 20f - 3f * (upgrade.thirdLevel - 1));
            }
            yield return new WaitForSeconds(Mathf.Max(.02f, scanInterval));
        }
    }
    private void OnDisable()
    {
        StopAllCoroutines();
        foreach (Pathing enemy in affected) if (enemy != null) enemy.RemoveSlow(this);
        affected.Clear();
        if (radiusVisual != null) Destroy(radiusVisual);
    }
    public static float DamageMultiplier(EnemyModifiers enemy, DamageType type)
    {
        float multiplier = 1f;
        foreach (SlowTurret field in FindObjectsByType<SlowTurret>())
        {
            if (!field.Affects(enemy)) continue;
            TurretUpgrade upgrade = field.GetComponent<TurretUpgrade>();
            if (upgrade == null) continue;
            if (upgrade.path == UpgradePath.Wood && upgrade.secondLevel > 0)
            {
                if (type == DamageType.Fire) multiplier *= 1f + .25f * upgrade.secondLevel;
                if (enemy.materialType == EnemyMaterialType.Steel) multiplier *= 1f + .1f * upgrade.secondLevel;
            }
            if (upgrade.path == UpgradePath.Brick && upgrade.secondLevel > 0)
            {
                multiplier *= 1f + (enemy.materialType == EnemyMaterialType.Brick ? .15f : .1f) * upgrade.secondLevel;
                if (type == DamageType.Explosive) multiplier *= 1.5f;
            }
        }
        return multiplier;
    }
    public static void OnDeath(EnemyModifiers enemy)
    {
        foreach (SlowTurret field in FindObjectsByType<SlowTurret>())
        {
            TurretUpgrade upgrade = field.GetComponent<TurretUpgrade>();
            if (upgrade == null || upgrade.path != UpgradePath.Wood || upgrade.thirdLevel <= 0 || !field.Affects(enemy)) continue;
            GameObject resin = new GameObject("Splintering Resin");
            resin.transform.position = enemy.transform.position;
            if (field.resinSprite != null)
            {
                SpriteRenderer sr = resin.AddComponent<SpriteRenderer>();
                sr.sprite = field.resinSprite;
                sr.sortingOrder = 1;
                resin.transform.localScale = Vector3.one * .25f;
            }
            ResinTrap trap = resin.AddComponent<ResinTrap>();
            trap.damage = upgrade.thirdLevel;
            trap.source = field.transform;
        }
    }
    public static void ShareDamage(EnemyModifiers primary, float damage, Transform source)
    {
        foreach (SlowTurret field in FindObjectsByType<SlowTurret>())
        {
            TurretUpgrade upgrade = field.GetComponent<TurretUpgrade>();
            if (upgrade == null || upgrade.path != UpgradePath.Steel || upgrade.secondLevel == 0 || !field.Affects(primary)) continue;
            List<EnemyModifiers> others = new List<EnemyModifiers>();
            foreach (Pathing e in field.affected)
            {
                if (e == null) continue;
                EnemyModifiers stats = e.GetComponent<EnemyModifiers>();
                if (stats != null && stats != primary && !stats.IsDefeated) others.Add(stats);
            }
            if (others.Count == 0) continue;
            float shared = damage * .15f * upgrade.secondLevel / others.Count;
            foreach (EnemyModifiers other in others) other.ApplySharedDamage(shared, source);
        }
    }
}

public class ResinTrap : MonoBehaviour
{
    public float damage;
    public Transform source;
    private float expires;
    private void Start()
    {
        expires = Time.time + 10f;
    }
    private void Update()
    {
        if (Time.time >= expires)
        {
            Destroy(gameObject);
            return;
        }
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, .22f))
        {
            EnemyModifiers enemy = hit.GetComponentInParent<EnemyModifiers>();
            if (enemy == null || enemy.IsDefeated) continue;
            enemy.ApplyDamage(damage, DamageType.Basic, 0, source);
            Destroy(gameObject);
            return;
        }
    }
}
