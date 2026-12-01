using UnityEngine;

public enum UpgradePath { None, Wood, Brick, Steel }
public enum TowerKind { Basic, Bomb, Slow, Beam, Sniper, Buffer, Area }

public class TurretUpgrade : MonoBehaviour
{
    public TowerKind kind = TowerKind.Basic;
    public int placementWoodCost = 5;
    public int pathCost = 4;
    public int upgradeCost = 3;
    public UpgradePath path;
    public int firstLevel, secondLevel, thirdLevel;
    private BulletScript turret;
    private SlowTurret slow;
    private LineAttackTurret beam;
    private BufferTurret buffer;
    private float originalRange, originalDelay, originalSlow, originalBeamDuration, originalBeamWidth;
    private int woodSpent, brickSpent, steelSpent;
    private EnemyModifiers lastSniperTarget;
    private int consecutiveHits;
    public float SniperHitMultiplier(EnemyModifiers enemy)
    {
        if (kind != TowerKind.Sniper || enemy == null) return 1f;
        if (lastSniperTarget == enemy) consecutiveHits++;
        else { lastSniperTarget = enemy; consecutiveHits = 0; }
        float result = 1f;
        if (path == UpgradePath.Steel)
        {
            result += .15f * secondLevel * consecutiveHits;
            if (enemy.enemyHealth / Mathf.Max(.001f, enemy.MaxHealth) < .35f) result += .25f * thirdLevel;
        }
        return result;
    }
    public int TotalLevels => firstLevel + secondLevel + thirdLevel;
    public int WoodRefund => woodSpent / 2;
    public int BrickRefund => brickSpent / 2;
    public int SteelRefund => steelSpent / 2;
    public string PathMaterial => path.ToString();

    private void Awake()
    {
        turret = GetComponent<BulletScript>(); slow = GetComponent<SlowTurret>();
        beam = GetComponent<LineAttackTurret>(); buffer = GetComponent<BufferTurret>();
        if (turret != null) { originalRange = turret.turretRadius; originalDelay = turret.delay; }
        else if (slow != null) { originalRange = slow.turretRadius; originalSlow = slow.speedMultiplier; }
        else if (beam != null) { originalRange = beam.turretRadius; originalDelay = beam.attackDelay; originalBeamDuration = beam.lineDuration; originalBeamWidth = beam.lineWidth; }
        else if (buffer != null) originalRange = buffer.turretRadius;
    }
    public void RecordPlacementCost(int amount) { woodSpent += Mathf.Max(0, amount); }
    public bool ChoosePath(UpgradePath choice, LevelPlay level)
    {
        if (path != UpgradePath.None || choice == UpgradePath.None || level == null || kind == TowerKind.Area) return false;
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
        level.AddMaterial("Wood", WoodRefund); level.AddMaterial("Brick", BrickRefund); level.AddMaterial("Steel", SteelRefund);
        woodSpent = brickSpent = steelSpent = 0;
    }
    private void RefreshStats()
    {
        float range = originalRange, rate = 1f;
        if (kind == TowerKind.Basic)
        {
            if (path == UpgradePath.Wood) rate = 1.25f * (1f + .25f * firstLevel);
            if (path == UpgradePath.Brick) { rate = .7f * Mathf.Pow(.9f, firstLevel); range *= 1f + .25f * thirdLevel; }
            if (path == UpgradePath.Steel) { rate = 1f + .35f * secondLevel; range *= 1f + .1f * secondLevel + .3f * thirdLevel; }
        }
        else if (kind == TowerKind.Bomb)
        {
            if (path == UpgradePath.Wood) rate = 1.15f * (1f + .15f * firstLevel);
            if (path == UpgradePath.Brick) rate = .75f;
            if (path == UpgradePath.Steel) range *= 1.3f * (1f + .25f * firstLevel);
        }
        else if (kind == TowerKind.Sniper)
        {
            if (path == UpgradePath.Wood) { rate = 1.2f / Mathf.Max(.05f, 1f - .12f * firstLevel); range *= .85f; }
        }
        else if (kind == TowerKind.Slow && slow != null)
        {
            float strength = 1f - originalSlow;
            if (path == UpgradePath.Wood) { range *= 1.25f; strength += .07f * firstLevel; }
            if (path == UpgradePath.Brick) strength += .2f + .1f * firstLevel;
            if (path == UpgradePath.Steel) { range *= 1.1f; strength += .1f + .09f * firstLevel; }
            slow.turretRadius = range; slow.speedMultiplier = Mathf.Clamp(1f - strength, .05f, 1f);
        }
        else if (kind == TowerKind.Beam && beam != null)
        {
            beam.lineWidth = originalBeamWidth; beam.lineDuration = originalBeamDuration;
            if (path == UpgradePath.Wood) { beam.lineWidth *= 1.25f * (1f + .2f * thirdLevel); beam.lineDuration += .75f * firstLevel; }
            if (path == UpgradePath.Brick) { beam.lineWidth *= 1.2f; range *= 1f + .15f * thirdLevel; }
            if (path == UpgradePath.Steel) { range *= 1.15f * (1f + .15f * thirdLevel); rate = 1f / Mathf.Max(.05f, 1f - .2f * secondLevel); }
            beam.turretRadius = range; beam.attackDelay = originalDelay / rate;
            beam.damageType = path == UpgradePath.Steel ? DamageType.Steel : DamageType.Fire;
        }
        else if (kind == TowerKind.Buffer && buffer != null)
        {
            float per = path == UpgradePath.Wood ? .1f : path == UpgradePath.Brick ? .12f : path == UpgradePath.Steel ? .14f : 0f;
            buffer.turretRadius = range * (1f + per * firstLevel);
        }
        if (turret != null) { turret.turretRadius = range; turret.delay = originalDelay / Mathf.Max(.01f, rate); }
    }
    public float DamageMultiplier
    {
        get
        {
            if (kind == TowerKind.Basic)
            {
                if (path == UpgradePath.Brick) return 2f * (1f + .5f * firstLevel) * (secondLevel == 0 ? 1f : 2f / 3f);
                if (path == UpgradePath.Steel) return (1f + .3f * firstLevel) * (thirdLevel > 0 ? 1.1f : 1f);
            }
            if (kind == TowerKind.Bomb)
            {
                if (path == UpgradePath.Brick) return 1.6f * (1f + .3f * firstLevel);
                if (path == UpgradePath.Steel) return 1.3f * (1f + .15f * firstLevel + .4f * thirdLevel);
            }
            if (kind == TowerKind.Beam && path == UpgradePath.Brick) return 1.2f;
            if (kind == TowerKind.Beam && path == UpgradePath.Steel) return 1f + .2f * firstLevel;
            if (kind == TowerKind.Sniper && path == UpgradePath.Brick) return 1.35f * (1f + .25f * firstLevel);
            if (kind == TowerKind.Sniper && path == UpgradePath.Steel) return 1f + .2f * firstLevel;
            return 1f;
        }
    }
    public float TrueDamageFraction => kind == TowerKind.Basic && path == UpgradePath.Steel ? .15f * firstLevel : kind == TowerKind.Sniper && path == UpgradePath.Steel ? .1f * firstLevel : 0f;
    public bool Piercing => kind == TowerKind.Basic && path == UpgradePath.Steel && thirdLevel > 0 || kind == TowerKind.Sniper && path == UpgradePath.Brick && thirdLevel > 0;
    public DamageType ShotType => kind == TowerKind.Bomb ? DamageType.Explosive : kind == TowerKind.Beam && path != UpgradePath.Steel ? DamageType.Fire : kind == TowerKind.Basic && path == UpgradePath.Brick && secondLevel > 0 ? DamageType.Fire : path == UpgradePath.Steel && (kind == TowerKind.Basic || kind == TowerKind.Sniper || kind == TowerKind.Beam) ? DamageType.Steel : kind == TowerKind.Sniper && path == UpgradePath.Brick && secondLevel > 0 ? DamageType.Explosive : DamageType.Basic;
}

public static class TowerUpgradeCatalog
{
    private static readonly string[][] Names = {
        new[] {"Rapid Fire Hopper", "Multi Shot Loader", "Splinter", "CounterWeight Crank", "Flaming Chunks", "Extended Launch", "Tempered Bolts", "Clockwork Spring", "Kinetic Accelerator"},
        new[] {"Fast Fuse", "Black Powder", "Burning Ashes", "Volatile Powder", "Heavy Explosives", "Cluster Bombs", "Artillery", "High Pressure", "Quality Gunpowder"},
        new[] {"Thick Resin", "Resin Oil", "Splintering Resin", "Seismic Weight", "Resonant Frequency", "Quake", "Magnetic Pull", "Magnetic Field", "Magnetosphere"},
        new[] {"Dense Charcoal", "Raging Fire", "Pitch Oil", "Fast Ignition", "Melting Point", "Ejector", "Focus Lens", "Fast Charge", "Crystal Apparatus"},
        new[] {"Rapid Trigger", "Deadeye", "Fragment", "Heavy Caliber", "Explosive Shell", "Overpenetration", "Tungsten Shell", "Drilling Shots", "Executioner"},
        new[] {"Extra Eyes", "Morale Boost", "Carpenter", "Sonar", "Tough Crowd", "Brick Mason", "Forward Recon", "Hardened Will", "Blacksmith"}
    };
    private static readonly string[][] Descriptions = {
        new[] {"+25% attack speed per level.", "Two side shots: +30% of main shot damage per level.", "Each level adds 15% splash chance and 15% splash damage.", "+50% damage and 10% slower attack speed per level.", "Fire damage; shots deal two thirds damage and add two spread shots per level.", "+25% range per level.", "+30% damage and 15% base damage as true damage per level.", "+35% attack speed and 10% range per level.", "+30% range per level; the first level adds 10% damage and piercing."},
        new[] {"+15% attack speed per level.", "+10% blast radius per level.", "Two fire damage ticks: 10% bomb damage per tick per level.", "+30% damage per level.", "+20% blast radius per level.", "Two extra bombs in a V; each bomb deals 25% + 10% per level.", "+25% turret range and +15% damage per level.", "+25% blast radius per level.", "+40% damage per level."},
        new[] {"+7 percentage points of slow per level.", "+25% fire damage and +10% damage against Steel per level within the field.", "Enemies killed while slowed leave resin that damages one enemy.", "+10 percentage points of slow per level.", "+15% damage against Brick, +10% against others per level; Explosive damage gains 50%.", "Freeze enemies within double range for one second every 20 seconds, 3 seconds faster per additional level.", "+9 percentage points of slow per level.", "Share 15% damage per level among other enemies in the field.", "+25% field range per level."},
        new[] {"Beam duration +0.75 seconds per level.", "Damage rises 10% per elapsed second per level.", "+20% width and 10% slow per level while inside.", "Reduce damage tick interval 15% per level.", "After one second inside, enemies take +15% damage for one second per level.", "+15% beam length per level.", "+20% damage per level.", "Decrease cooldown by 20% per level.", "+15% beam length per level."},
        new[] {"Decrease shot cooldown by 12% per level.", "+8% chance to deal double damage per level.", "Ricochet to a nearby enemy for 15% damage per level.", "+25% damage per level.", "Explosive damage and small-area splash for 15% damage per level.", "Shots pierce one extra target per level.", "+20% damage and 10% true damage per level.", "+15% damage per consecutive hit on the same enemy per level.", "+25% damage per level to enemies below 35% health."},
        new[] {"Nearby units gain 6% range and this field gains 10% range per level.", "Nearby units gain 6% damage, plus 5% against Wood, per level.", "Units in range award one extra Wood per kill per level.", "Nearby units gain 8% range and this field gains 12% range per level.", "Nearby units gain 8% damage, plus 7% against Brick, per level.", "Units in range award one extra Brick per kill per level.", "Nearby units gain 10% range and this field gains 14% range per level.", "Nearby units gain 10% damage, plus 9% against Steel, per level.", "Units in range award one extra Steel per kill per level."}
    };
    public static string Name(TowerKind kind, UpgradePath path, int slot)
    {
        int k = (int)kind, p = (int)path - 1;
        return k >= 0 && k < Names.Length && p >= 0 && p < 3 && slot >= 0 && slot < 3 ? Names[k][p * 3 + slot] : "Upgrade " + (slot + 1);
    }
    public static string Description(TowerKind kind, UpgradePath path, int slot)
    {
        int k = (int)kind, p = (int)path - 1;
        return k >= 0 && k < Descriptions.Length && p >= 0 && p < 3 && slot >= 0 && slot < 3 ? Descriptions[k][p * 3 + slot] : "Choose a path first.";
    }
    public static string PathDescription(TowerKind kind, int path)
    {
        string[][] values = {
            new[] {"Attack speed x1.25.", "Attack speed -30%; damage x2.", "Shots become Steel damage."},
            new[] {"Attack speed +15%.", "Attack speed -25%; damage +60%; blast radius +20%.", "Range and damage +30%."},
            new[] {"Field range +25%.", "Slow strength +20 percentage points.", "Field range +10%; slow strength +10 percentage points."},
            new[] {"Beam width +25%.", "Damage and beam width +20%.", "Damage becomes Steel; beam length +15%."},
            new[] {"Attack speed +20%; range -15%.", "Damage +35%.", "Shots become Steel damage."},
            new[] {"Units in range deal 5% more to Wood.", "Units in range deal 7% more to Brick.", "Units in range deal 9% more to Steel."}
        };
        return (int)kind < values.Length && path >= 0 && path < 3 ? values[(int)kind][path] : "No upgrade path.";
    }
}
