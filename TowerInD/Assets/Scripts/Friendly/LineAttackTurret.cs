using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineAttackTurret : MonoBehaviour
{
    public float turretRadius = 4f;
    public float attackDelay = 3f;
    public float lineDuration = 1.5f;
    public float lineWidth = .12f;
    public float damage = 6f;
    public DamageType damageType = DamageType.Steel;
    public GameObject towerRadiusPrefab;
    private Material activeLineMaterial;
    private IEnumerator Start()
    {
        while (true)
        {
            Collider2D[] candidates = Physics2D.OverlapCircleAll(transform.position, turretRadius);
            EnemyModifiers target = null;
            foreach (Collider2D c in candidates)
            {
                target = c.GetComponentInParent<EnemyModifiers>();
                if (target != null && !target.IsDefeated) break;
                target = null;
            }
            if (target == null) { yield return new WaitForSeconds(.1f); continue; }
            Vector2 start = transform.position;
            Vector2 direction = ((Vector2)target.transform.position - start).normalized;
            Vector2 end = start + direction * turretRadius;
            GameObject effect = new GameObject("Line Attack");
            effect.transform.SetParent(transform, false);
            LineRenderer line = effect.AddComponent<LineRenderer>();
            Shader shader = Shader.Find("Sprites/Default");
            Material lineMaterial = shader != null ? new Material(shader) : null;
            activeLineMaterial = lineMaterial;
            if (lineMaterial != null) line.material = lineMaterial;
            line.sortingOrder = 2;
            line.positionCount = 2;
            line.startWidth = line.endWidth = Mathf.Max(.01f, lineWidth);
            line.startColor = line.endColor = Color.cyan;
            line.SetPosition(0, new Vector3(start.x, start.y, -1f));
            line.SetPosition(1, new Vector3(end.x, end.y, -1f));
            HashSet<EnemyModifiers> hit = new HashSet<EnemyModifiers>();
            float duration = Mathf.Clamp(lineDuration, .01f, Mathf.Max(.02f, attackDelay) * .95f);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                foreach (RaycastHit2D result in Physics2D.CircleCastAll(start, lineWidth * .5f, direction, turretRadius))
                {
                    EnemyModifiers enemy = result.collider.GetComponentInParent<EnemyModifiers>();
                    if (enemy != null && hit.Add(enemy)) enemy.ApplyDamage(damage, damageType);
                }
                elapsed += Time.deltaTime;
                yield return null;
            }
            Destroy(effect);
            if (lineMaterial != null) Destroy(lineMaterial);
            activeLineMaterial = null;
            yield return new WaitForSeconds(Mathf.Max(.02f, attackDelay - duration));
        }
    }

    private void OnDestroy()
    {
        if (activeLineMaterial != null) Destroy(activeLineMaterial);
    }
}
