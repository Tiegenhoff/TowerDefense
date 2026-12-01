using UnityEngine;

// Auras stack multiplicatively. Range applies to attack range, not other buffers' aura radii.
public class BufferTurret : MonoBehaviour
{
    public float turretRadius = 3f;
    public float baseDamageBonus = .05f;
    public GameObject towerRadiusPrefab;
    private float EffectiveRange()
    {
        // Use other fields' unbuffed radii to avoid recursive aura calculations.
        float mult = 1f;
        foreach (BufferTurret other in FindObjectsByType<BufferTurret>(FindObjectsSortMode.None))
        {
            if (other == this || !other.isActiveAndEnabled || Vector2.Distance(other.transform.position, transform.position) > other.turretRadius) continue;
            TurretUpgrade u = other.GetComponent<TurretUpgrade>();
            if (u == null || u.path == UpgradePath.None) continue;
            float per = u.path == UpgradePath.Wood ? .06f : u.path == UpgradePath.Brick ? .08f : .1f;
            mult *= 1f + per * u.firstLevel;
        }
        return turretRadius * mult;
    }
    public float CurrentRange => EffectiveRange();
    public bool Covers(Vector3 position) => isActiveAndEnabled && Vector2.Distance(transform.position, position) <= EffectiveRange();
    // The general portion is independent of the target's material and can be shown in the HUD.
    public static float GeneralDamageMultiplier(Transform source)
    {
        if (source == null) return 1f;
        float mult = 1f;
        foreach (BufferTurret b in FindObjectsByType<BufferTurret>(FindObjectsSortMode.None))
        {
            if (b.transform == source || !b.Covers(source.position)) continue;
            TurretUpgrade u = b.GetComponent<TurretUpgrade>();
            float bonus = b.baseDamageBonus;
            if (u != null && u.path != UpgradePath.None)
            {
                float per = u.path == UpgradePath.Wood ? .06f : u.path == UpgradePath.Brick ? .08f : .1f;
                bonus += per * u.secondLevel;
            }
            mult *= 1f + bonus;
        }
        return mult;
    }
    public static float AttackDamageMultiplier(Transform source, EnemyModifiers enemy)
    {
        if (source == null) return 1f;
        float mult = 1f;
        foreach (BufferTurret b in FindObjectsByType<BufferTurret>(FindObjectsSortMode.None))
        {
            if (b.transform == source || !b.Covers(source.position)) continue;
            TurretUpgrade u = b.GetComponent<TurretUpgrade>();
            float bonus = b.baseDamageBonus;
            if (u != null && u.path != UpgradePath.None)
            {
                float rate = u.path == UpgradePath.Wood ? .06f : u.path == UpgradePath.Brick ? .08f : .1f;
                float typed = u.path == UpgradePath.Wood ? .05f : u.path == UpgradePath.Brick ? .07f : .09f;
                bonus += rate * u.secondLevel;
                bool match = u.path == UpgradePath.Wood && enemy.materialType == EnemyMaterialType.Wood ||
                    u.path == UpgradePath.Brick && enemy.materialType == EnemyMaterialType.Brick ||
                    u.path == UpgradePath.Steel && enemy.materialType == EnemyMaterialType.Steel;
                if (match) bonus += typed * (1 + u.secondLevel);
            }
            mult *= 1f + bonus;
        }
        return mult;
    }
    public static float AttackRangeMultiplier(Transform source)
    {
        if (source == null) return 1f;
        float mult = 1f;
        foreach (BufferTurret b in FindObjectsByType<BufferTurret>(FindObjectsSortMode.None))
        {
            if (b.transform == source || !b.Covers(source.position)) continue;
            TurretUpgrade u = b.GetComponent<TurretUpgrade>();
            if (u == null || u.path == UpgradePath.None) continue;
            float per = u.path == UpgradePath.Wood ? .06f : u.path == UpgradePath.Brick ? .08f : .1f;
            mult *= 1f + per * u.firstLevel;
        }
        return mult;
    }
    public static void RewardKill(Transform source)
    {
        if (source == null) return;
        LevelPlay level = FindFirstObjectByType<LevelPlay>();
        if (level == null) return;
        foreach (BufferTurret b in FindObjectsByType<BufferTurret>(FindObjectsSortMode.None))
        {
            if (!b.Covers(source.position) || b.transform == source) continue;
            TurretUpgrade u = b.GetComponent<TurretUpgrade>();
            if (u == null || u.path == UpgradePath.None || u.thirdLevel == 0) continue;
            level.AddMaterial(u.path.ToString(), u.thirdLevel);
        }
    }
}
