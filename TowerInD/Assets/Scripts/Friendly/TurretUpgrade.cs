using UnityEngine;

public enum UpgradePath { None, Wood, Brick, Steel }

// Attach to the basic turret. Costs are deliberately editable placeholders.
[RequireComponent(typeof(BulletScript))]
public class TurretUpgrade : MonoBehaviour
{
    public int placementWoodCost = 5;
    public int pathCost = 5;
    public int upgradeCost = 5;
    public UpgradePath path;
    public int firstLevel, secondLevel, thirdLevel;
    private BulletScript turret;
    private float originalRange, originalDelay;
    private int woodSpent, brickSpent, steelSpent;
    public int TotalLevels => firstLevel + secondLevel + thirdLevel;

    private void Awake()
    {
        turret = GetComponent<BulletScript>();
        originalRange = turret.turretRadius;
        originalDelay = turret.delay;
    }
    public void RecordPlacementCost(int amount) { woodSpent += Mathf.Max(0, amount); }
    public string PathMaterial => path.ToString();
    public bool ChoosePath(UpgradePath choice, LevelPlay level)
    {
        if (path != UpgradePath.None || choice == UpgradePath.None || level == null) return false;
        if (!level.TrySpendMaterial(choice.ToString(), pathCost)) return false;
        path = choice; RecordCost(choice, pathCost); RefreshStats(); return true;
    }
    public bool Upgrade(int slot, LevelPlay level)
    {
        if (path == UpgradePath.None || TotalLevels >= 4 || slot < 0 || slot > 2 || level == null) return false;
        if (!level.TrySpendMaterial(PathMaterial, upgradeCost)) return false;
        if (slot == 0) firstLevel++; else if (slot == 1) secondLevel++; else thirdLevel++;
        RecordCost(path, upgradeCost); RefreshStats(); return true;
    }
    private void RecordCost(UpgradePath type, int amount)
    {
        if (type == UpgradePath.Wood) woodSpent += amount;
        else if (type == UpgradePath.Brick) brickSpent += amount;
        else if (type == UpgradePath.Steel) steelSpent += amount;
    }
    public void Refund(LevelPlay level)
    {
        if (level == null) return;
        level.AddMaterial("Wood", woodSpent / 2);
        level.AddMaterial("Brick", brickSpent / 2);
        level.AddMaterial("Steel", steelSpent / 2);
        woodSpent = brickSpent = steelSpent = 0;
    }
    private void RefreshStats()
    {
        turret.turretRadius = originalRange;
        float attackRate = 1f;
        if (path == UpgradePath.Wood) attackRate = 1.25f * (1f + .25f * firstLevel);
        if (path == UpgradePath.Brick)
        {
            attackRate = .7f * Mathf.Pow(.9f, firstLevel);
            turret.turretRadius *= 1f + .25f * thirdLevel;
        }
        if (path == UpgradePath.Steel)
        {
            attackRate = 1f + .35f * secondLevel;
            turret.turretRadius *= 1f + .1f * secondLevel + .3f * thirdLevel;
        }
        turret.delay = originalDelay / Mathf.Max(.01f, attackRate);
    }
    public float DamageMultiplier
    {
        get
        {
            if (path == UpgradePath.Brick)
                return 2f * (1f + .5f * firstLevel) * (secondLevel == 0 ? 1f : Mathf.Max(0f, 1f - 1f / 3f - (secondLevel - 1) / 9f));
            if (path == UpgradePath.Steel) return (1f + .3f * firstLevel) * (thirdLevel > 0 ? 1.1f : 1f);
            return 1f;
        }
    }
    public float TrueDamageFraction => path == UpgradePath.Steel ? .15f * firstLevel : 0f;
    public bool Piercing => path == UpgradePath.Steel && thirdLevel > 0;
    public DamageType ShotType => path == UpgradePath.Brick && secondLevel > 0 ? DamageType.Fire : path == UpgradePath.Steel ? DamageType.Steel : DamageType.Basic;
}
