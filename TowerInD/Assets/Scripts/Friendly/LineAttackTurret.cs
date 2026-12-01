using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineAttackTurret : MonoBehaviour
{
    public float turretRadius = 3f;
    public float attackDelay = 3f;
    public float lineDuration = 1.5f;
    public float lineWidth = .12f;
    public float damage = 6f;
    public DamageType damageType = DamageType.Fire;
    public GameObject towerRadiusPrefab;
    private Material activeLineMaterial;
    private readonly HashSet<Pathing> slowed = new HashSet<Pathing>();
    private IEnumerator Start()
    {
        while (true)
        {
            Targeting selector = GetComponent<Targeting>();
            if (selector == null) selector = gameObject.AddComponent<Targeting>();
            float range = turretRadius * BufferTurret.AttackRangeMultiplier(transform);
            EnemyModifiers target = selector.Find(range);
            if (target == null) { yield return new WaitForSeconds(.1f); continue; }
            Vector2 start = transform.position;
            Vector2 direction = ((Vector2)target.transform.position - start).normalized;
            GameObject effect = new GameObject("Line Attack"); effect.transform.SetParent(transform, false);
            LineRenderer line = effect.AddComponent<LineRenderer>();
            Shader shader = Shader.Find("Sprites/Default");
            activeLineMaterial = shader != null ? new Material(shader) : null;
            if (activeLineMaterial != null) line.material = activeLineMaterial;
            line.sortingOrder = 2; line.positionCount = 2;
            line.startWidth = line.endWidth = Mathf.Max(.01f, lineWidth);
            line.startColor = line.endColor = new Color(1f, .45f, .05f);
            line.SetPosition(0, new Vector3(start.x, start.y, -1f));
            Vector2 end = start + direction * range;
            line.SetPosition(1, new Vector3(end.x, end.y, -1f));
            Dictionary<EnemyModifiers, float> entered = new Dictionary<EnemyModifiers, float>();
            Dictionary<EnemyModifiers, float> nextDamage = new Dictionary<EnemyModifiers, float>();
            float elapsed = 0f;
            TurretUpgrade u = GetComponent<TurretUpgrade>();
            float interval = u != null && u.path == UpgradePath.Brick ? Mathf.Max(.1f, 1f - .15f * u.firstLevel) : 1f;
            while (elapsed < Mathf.Max(.01f, lineDuration))
            {
                HashSet<EnemyModifiers> current = new HashSet<EnemyModifiers>();
                HashSet<Pathing> insideSlow = new HashSet<Pathing>();
                foreach (RaycastHit2D result in Physics2D.CircleCastAll(start, lineWidth * .5f, direction, range))
                {
                    EnemyModifiers enemy = result.collider.GetComponentInParent<EnemyModifiers>();
                    if (enemy == null || enemy.IsDefeated || !current.Add(enemy)) continue;
                    if (!entered.ContainsKey(enemy)) { entered[enemy] = Time.time; nextDamage[enemy] = Time.time + interval; }
                    if (u != null && u.path == UpgradePath.Wood && u.thirdLevel > 0)
                    {
                        Pathing path = enemy.GetComponent<Pathing>();
                        if (path != null) { path.SetBeamSlow(this, Mathf.Clamp01(1f - .1f * u.thirdLevel)); insideSlow.Add(path); }
                    }
                    if (u != null && u.path == UpgradePath.Brick && u.secondLevel > 0 && Time.time - entered[enemy] >= 1f)
                        enemy.ApplyTemporaryBonus(.15f * u.secondLevel, u.secondLevel);
                    if (Time.time >= nextDamage[enemy])
                    {
                        float ramp = u != null && u.path == UpgradePath.Wood ? 1f + .1f * u.secondLevel * Mathf.Floor(elapsed) : 1f;
                        enemy.ApplyDamage(damage * (u != null ? u.DamageMultiplier : 1f) * ramp, damageType, 0, transform);
                        nextDamage[enemy] += interval;
                    }
                }
                List<EnemyModifiers> exited = new List<EnemyModifiers>();
                foreach (EnemyModifiers e in entered.Keys) if (e == null || !current.Contains(e)) exited.Add(e);
                foreach (EnemyModifiers e in exited) { entered.Remove(e); nextDamage.Remove(e); }
                foreach (Pathing p in slowed) if (p != null && !insideSlow.Contains(p)) p.RemoveBeamSlow(this);
                slowed.Clear(); foreach (Pathing p in insideSlow) slowed.Add(p);
                elapsed += Time.deltaTime; yield return null;
            }
            ClearSlow(); Destroy(effect);
            if (activeLineMaterial != null) Destroy(activeLineMaterial); activeLineMaterial = null;
            yield return StartCoroutine(EnemyAbility.AttackWait(transform, attackDelay));
        }
    }
    private void ClearSlow() { foreach (Pathing p in slowed) if (p != null) p.RemoveBeamSlow(this); slowed.Clear(); }
    private void OnDisable() { ClearSlow(); }
    private void OnDestroy() { if (activeLineMaterial != null) Destroy(activeLineMaterial); }
}
