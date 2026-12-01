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
        float multiplier = 1f;
        foreach (BufferTurret other in FindObjectsByType<BufferTurret>())
        {
            if (other == this || !other.isActiveAndEnabled ||
                Vector2.Distance(other.transform.position, transform.position) > other.turretRadius)
                continue;
            TurretUpgrade upgrade = other.GetComponent<TurretUpgrade>();
            if (upgrade == null || upgrade.path == UpgradePath.None)
                continue;
            float bonusPerLevel = upgrade.path == UpgradePath.Wood ? .06f : upgrade.path == UpgradePath.Brick ? .08f : .1f;
            multiplier *= 1f + bonusPerLevel * upgrade.firstLevel;
        }
        return turretRadius * multiplier;
    }
    public float CurrentRange => EffectiveRange();
    public bool Covers(Vector3 position) => isActiveAndEnabled && Vector2.Distance(transform.position, position) <= EffectiveRange();
    // The general portion is independent of the target's material and can be shown in the HUD.
    public static float GeneralDamageMultiplier(Transform source)
    {
        if (source == null)
            return 1f;
        float multiplier = 1f;
        foreach (BufferTurret buffer in FindObjectsByType<BufferTurret>())
        {
            if (buffer.transform == source || !buffer.Covers(source.position))
                continue;
            TurretUpgrade upgrade = buffer.GetComponent<TurretUpgrade>();
            float bonus = buffer.baseDamageBonus;
            if (upgrade != null && upgrade.path != UpgradePath.None)
            {
                float bonusPerLevel = upgrade.path == UpgradePath.Wood ? .06f : upgrade.path == UpgradePath.Brick ? .08f : .1f;
                bonus += bonusPerLevel * upgrade.secondLevel;
            }
            multiplier *= 1f + bonus;
        }
        return multiplier;
    }
    public static float AttackDamageMultiplier(Transform source, EnemyModifiers enemy)
    {
        if (source == null)
            return 1f;
        float multiplier = 1f;
        foreach (BufferTurret buffer in FindObjectsByType<BufferTurret>())
        {
            if (buffer.transform == source || !buffer.Covers(source.position))
                continue;
            TurretUpgrade upgrade = buffer.GetComponent<TurretUpgrade>();
            float bonus = buffer.baseDamageBonus;
            if (upgrade != null && upgrade.path != UpgradePath.None)
            {
                float rate = upgrade.path == UpgradePath.Wood ? .06f : upgrade.path == UpgradePath.Brick ? .08f : .1f;
                float typed = upgrade.path == UpgradePath.Wood ? .05f : upgrade.path == UpgradePath.Brick ? .07f : .09f;
                bonus += rate * upgrade.secondLevel;
                bool match = upgrade.path == UpgradePath.Wood && enemy.materialType == EnemyMaterialType.Wood ||
                    upgrade.path == UpgradePath.Brick && enemy.materialType == EnemyMaterialType.Brick ||
                    upgrade.path == UpgradePath.Steel && enemy.materialType == EnemyMaterialType.Steel;
                if (match)
                    bonus += typed * (1 + upgrade.secondLevel);
            }
            multiplier *= 1f + bonus;
        }
        return multiplier;
    }
    public static float AttackRangeMultiplier(Transform source)
    {
        if (source == null)
            return 1f;
        float multiplier = 1f;
        foreach (BufferTurret buffer in FindObjectsByType<BufferTurret>())
        {
            if (buffer.transform == source || !buffer.Covers(source.position))
                continue;
            TurretUpgrade upgrade = buffer.GetComponent<TurretUpgrade>();
            if (upgrade == null || upgrade.path == UpgradePath.None)
                continue;
            float bonusPerLevel = upgrade.path == UpgradePath.Wood ? .06f : upgrade.path == UpgradePath.Brick ? .08f : .1f;
            multiplier *= 1f + bonusPerLevel * upgrade.firstLevel;
        }
        return multiplier;
    }
    public static void RewardKill(Transform source)
    {
        if (source == null)
            return;
        LevelPlay level = FindAnyObjectByType<LevelPlay>();
        if (level == null)
            return;
        foreach (BufferTurret buffer in FindObjectsByType<BufferTurret>())
        {
            if (!buffer.Covers(source.position) || buffer.transform == source)
                continue;
            TurretUpgrade upgrade = buffer.GetComponent<TurretUpgrade>();
            if (upgrade == null || upgrade.path == UpgradePath.None || upgrade.thirdLevel == 0)
                continue;
            level.AddMaterial(upgrade.path.ToString(), upgrade.thirdLevel);
        }
    }
}
