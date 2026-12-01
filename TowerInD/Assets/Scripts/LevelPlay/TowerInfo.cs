using System.Text;
using UnityEngine;

// Shared formatting for the placed-unit menu and the sidebar's prefab preview.
public static class TowerInfo
{
    public static string DisplayName(GameObject unit)
    {
        if (unit == null) return "Unit";
        TurretUpgrade u = unit.GetComponent<TurretUpgrade>();
        if (u == null) return unit.name.Replace("(Clone)", "");
        return u.kind == TowerKind.Basic ? "Basic Turret" : u.kind == TowerKind.Bomb ? "Bomb Turret" :
            u.kind == TowerKind.Slow ? "Slow Turret" : u.kind == TowerKind.Beam ? "Line Turret" :
            u.kind == TowerKind.Sniper ? "Sniper Turret" : u.kind == TowerKind.Buffer ? "Buffer Turret" : "Area Turret";
    }
    public static string Stats(GameObject unit, bool placed)
    {
        if (unit == null) return "";
        TurretUpgrade upgrade = unit.GetComponent<TurretUpgrade>();
        BulletScript bullet = unit.GetComponent<BulletScript>();
        LineAttackTurret beam = unit.GetComponent<LineAttackTurret>();
        AreaAttackTurret area = unit.GetComponent<AreaAttackTurret>();
        PulseTurret pulse = unit.GetComponent<PulseTurret>();
        SlowTurret slow = unit.GetComponent<SlowTurret>();
        BufferTurret buffer = unit.GetComponent<BufferTurret>();
        float range = 0f, damage = 0f, period = 0f, trueDamage = 0f;
        string type = "None", speed = "N/A", notes = "";
        float multiplier = upgrade != null ? upgrade.DamageMultiplier : 1f;
        if (bullet != null)
        {
            range = bullet.turretRadius; period = bullet.delay;
            BulletTrackingScript shot = bullet.bulletPrefab != null ? bullet.bulletPrefab.GetComponent<BulletTrackingScript>() : null;
            CannonTrackingScript bomb = bullet.bulletPrefab != null ? bullet.bulletPrefab.GetComponent<CannonTrackingScript>() : null;
            if (bomb != null)
            {
                damage = bomb.bulletDamage * multiplier;
                if (upgrade != null && upgrade.kind == TowerKind.Bomb && upgrade.path == UpgradePath.Brick && upgrade.thirdLevel > 0)
                { damage *= .25f + .1f * upgrade.thirdLevel; notes = " per bomb"; }
                type = "Explosive";
            }
            else if (shot != null)
            {
                float baseDamage = shot.bulletDamage * (upgrade != null && upgrade.kind == TowerKind.Sniper ? 5f : 1f);
                damage = baseDamage * multiplier; trueDamage = baseDamage * (upgrade != null ? upgrade.TrueDamageFraction : 0f);
                type = upgrade != null ? upgrade.ShotType.ToString() : "Basic"; notes = " per shot";
            }
            speed = period > 0f ? $"{period:0.##} s/shot" : "N/A";
        }
        else if (beam != null)
        {
            range = beam.turretRadius; damage = beam.damage * multiplier; type = upgrade != null ? upgrade.ShotType.ToString() : beam.damageType.ToString();
            float tick = upgrade != null && upgrade.path == UpgradePath.Brick ? Mathf.Max(.1f, 1f - .15f * upgrade.firstLevel) : 1f;
            speed = $"{tick:0.##} s/tick"; notes = " per tick";
        }
        else if (area != null) { range = area.turretRadius; damage = area.damage; type = area.damageType.ToString(); speed = $"{area.attackDelay:0.##} s/attack"; notes = " per enemy"; }
        else if (pulse != null) { range = pulse.turretRadius; damage = pulse.damage; type = pulse.damageType.ToString(); speed = $"{pulse.pulseDelay:0.##} s/attack"; notes = " per enemy"; }
        else if (slow != null) { range = slow.turretRadius; notes = $" | Slow: {(1f - slow.speedMultiplier) * 100f:0.#}%"; }
        else if (buffer != null) { range = placed ? buffer.CurrentRange : buffer.turretRadius; notes = $" | Base buff: {buffer.baseDamageBonus * 100f:0.#}%"; }
        if (placed && buffer == null) range *= BufferTurret.AttackRangeMultiplier(unit.transform);
        if (placed && type != "None") damage *= BufferTurret.GeneralDamageMultiplier(unit.transform);
        string power = type == "None" ? "None" : damage.ToString("0.##") + notes + (trueDamage > 0 ? $" + {trueDamage:0.##} true" : "");
        return $"Damage: {power} | Type: {type}\nRange: {range:0.##} | Speed: {speed}" + (type == "None" ? notes : "\nDamage before enemy type and situational effects.");
    }
    public static string Preview(GameObject prefab)
    {
        if (prefab == null) return "";
        TurretUpgrade u = prefab.GetComponent<TurretUpgrade>();
        StringBuilder text = new StringBuilder();
        text.Append("<b>").Append(DisplayName(prefab)).Append("</b>\n");
        text.Append(Stats(prefab, false)).Append("\n");
        if (u == null) return text.Append("No upgrade paths available.").ToString();
        text.Append("Placement: ").Append(u.placementWoodCost).Append(" Wood\n");
        if (u.kind == TowerKind.Area) return text.Append("No upgrade paths available yet.").ToString();
        text.Append("Choose one path; up to four upgrades total.\n");
        for (int path = 0; path < 3; path++)
        {
            UpgradePath chosen = (UpgradePath)(path + 1);
            text.Append("\n<b>").Append(chosen).Append(" path</b> — ").Append(u.pathCost).Append(' ').Append(chosen).Append("\n");
            text.Append(TowerUpgradeCatalog.PathDescription(u.kind, path)).Append('\n');
            for (int slot = 0; slot < 3; slot++)
                text.Append("\n<b>").Append(TowerUpgradeCatalog.Name(u.kind, chosen, slot)).Append("</b> — ").Append(u.upgradeCost).Append(' ').Append(chosen).Append("\n").Append(TowerUpgradeCatalog.Description(u.kind, chosen, slot)).Append('\n');
        }
        return text.ToString();
    }
}
