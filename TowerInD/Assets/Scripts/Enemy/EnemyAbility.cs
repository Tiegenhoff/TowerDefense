using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyAbilityType { Watchtower, Barracks, Windmill, Bastion, Bell, Cistern, Furnace, Jammer, Citadel }

// All values can be adjusted per enemy prefab. The abilities are simulation-time based,
// so they naturally stop while the level is paused.
[RequireComponent(typeof(EnemyModifiers), typeof(Pathing))]
public class EnemyAbility : MonoBehaviour
{
    public EnemyAbilityType ability;
    [Min(.1f)] public float radius = 2.5f;
    [Min(.1f)] public float interval = 6f;
    [Min(0f)] public float duration = 1.5f;
    [Tooltip("Watchtower speed bonus. Multiplicative with slows.")]
    public float speedBonus = .2f;
    [Tooltip("Jammer attack-speed penalty; multiple jammers do not stack.")]
    [Range(0, .9f)] public float jamPenalty = .25f;
    [Tooltip("Steel furnace's damage multiplier after it is heated.")]
    public float heatedMultiplier = 1.75f;
    public GameObject swarmerPrefab;
    [Tooltip("Optional sprite used for the cistern's wet trail.")]
    public Sprite wetTrailSprite;
    [Tooltip("Optional visible ring when a windmill's deflector is active.")]
    public Sprite shieldSprite;
    [Min(1)] public int spawnCount = 2;
    [Min(1)] public int maxLivingSwarmers = 6;
    private readonly List<GameObject> spawned = new List<GameObject>();
    private static readonly HashSet<EnemyAbility> active = new HashSet<EnemyAbility>();
    private float shieldUntil;
    private Pathing path;
    private GameObject shieldVisual;

    public string Description()
    {
        switch (ability)
        {
            case EnemyAbilityType.Watchtower: return "Boosts nearby enemy movement speed.";
            case EnemyAbilityType.Barracks: return "Spawns a capped group of fast, no-drop swarmers.";
            case EnemyAbilityType.Windmill: return "Periodically blocks non-piercing projectiles.";
            case EnemyAbilityType.Bastion: return "Wide, durable projectile-blocking wall.";
            case EnemyAbilityType.Bell: return "Periodically clears nearby slows and burns.";
            case EnemyAbilityType.Cistern: return "Leaves wet ground that extinguishes Steel heat.";
            case EnemyAbilityType.Furnace: return "Heating increases its non-Fire damage taken to x1.75.";
            case EnemyAbilityType.Jammer: return "Reduces nearby towers' attack rate.";
            case EnemyAbilityType.Citadel: return "Three health layers: Steel, Brick, then Wood.";
            default: return "";
        }
    }
    public bool BlocksSmallProjectile => ability == EnemyAbilityType.Windmill && Time.time < shieldUntil;
    private void OnEnable()
    {
        active.Add(this); path = GetComponent<Pathing>();
        if (ability == EnemyAbilityType.Windmill && shieldSprite != null)
        {
            shieldVisual = new GameObject("Deflector Active");
            shieldVisual.transform.SetParent(transform, false);
            SpriteRenderer ring = shieldVisual.AddComponent<SpriteRenderer>();
            ring.sprite = shieldSprite; ring.color = new Color(.45f, .85f, 1f, .65f); ring.sortingOrder = 2;
            float width = Mathf.Max(.001f, shieldSprite.bounds.size.x);
            float height = Mathf.Max(.001f, shieldSprite.bounds.size.y);
            shieldVisual.transform.localScale = new Vector3(1.2f / width, 1.2f / height, 1f);
        }
        if (ability == EnemyAbilityType.Barracks || ability == EnemyAbilityType.Windmill ||
            ability == EnemyAbilityType.Bell || ability == EnemyAbilityType.Cistern)
            StartCoroutine(AbilityLoop());
    }
    private void Update() { if (shieldVisual != null) shieldVisual.SetActive(BlocksSmallProjectile); }
    private void OnDisable()
    {
        active.Remove(this); StopAllCoroutines();
        if (shieldVisual != null) Destroy(shieldVisual);
        shieldVisual = null;
    }

    private IEnumerator AbilityLoop()
    {
        if (ability == EnemyAbilityType.Windmill) shieldUntil = Time.time + Mathf.Max(0f, duration);
        while (true)
        {
            float delay = ability == EnemyAbilityType.Cistern ? .4f : Mathf.Max(.1f, interval);
            yield return new WaitForSeconds(delay);
            if (ability == EnemyAbilityType.Barracks) SpawnSwarmers();
            else if (ability == EnemyAbilityType.Windmill) shieldUntil = Time.time + Mathf.Max(0f, duration);
            else if (ability == EnemyAbilityType.Bell) CleanseNearby();
            else if (ability == EnemyAbilityType.Cistern) LeaveWater();
        }
    }
    private void SpawnSwarmers()
    {
        if (swarmerPrefab == null || path == null) return;
        spawned.RemoveAll(item => item == null);
        int count = Mathf.Min(Mathf.Max(0, spawnCount), Mathf.Max(0, maxLivingSwarmers - spawned.Count));
        for (int i = 0; i < count; i++)
        {
            GameObject child = Instantiate(swarmerPrefab, transform.position, Quaternion.identity);
            Pathing childPath = child.GetComponent<Pathing>();
            if (childPath == null || !childPath.BeginPassageFrom(path)) { Destroy(child); continue; }
            spawned.Add(child);
        }
    }
    private void CleanseNearby()
    {
        HashSet<EnemyModifiers> seen = new HashSet<EnemyModifiers>();
        foreach (Collider2D c in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            EnemyModifiers enemy = c.GetComponentInParent<EnemyModifiers>();
            if (enemy == null || enemy.IsDefeated || !seen.Add(enemy)) continue;
            Pathing movement = enemy.GetComponent<Pathing>();
            if (movement != null) movement.CleanseSlows(duration);
            enemy.CleanseBurns();
        }
    }
    private void LeaveWater()
    {
        GameObject trail = new GameObject("Wet Trail");
        trail.transform.position = transform.position;
        WetTrail wet = trail.AddComponent<WetTrail>();
        wet.radius = radius; wet.wetDuration = duration; wet.lifetime = Mathf.Max(1f, interval); wet.sprite = wetTrailSprite;
    }
    public static float MovementMultiplier(Vector3 position)
    {
        float factor = 1f;
        foreach (EnemyAbility a in active)
            if (a != null && a.ability == EnemyAbilityType.Watchtower && Vector2.Distance(a.transform.position, position) <= a.radius)
                factor = Mathf.Max(factor, 1f + Mathf.Max(0f, a.speedBonus));
        return factor;
    }
    public static float TurretAttackRate(Transform turret)
    {
        if (turret == null) return 1f;
        float rate = 1f;
        foreach (EnemyAbility a in active)
            if (a != null && a.ability == EnemyAbilityType.Jammer && Vector2.Distance(a.transform.position, turret.position) <= a.radius)
                rate = Mathf.Min(rate, 1f - Mathf.Clamp(a.jamPenalty, 0f, .9f));
        return rate;
    }
    public static IEnumerator AttackWait(Transform turret, float cooldown)
    {
        float progress = 0f;
        while (progress < Mathf.Max(.02f, cooldown))
        {
            if (turret == null) yield break;
            progress += Time.deltaTime * TurretAttackRate(turret);
            yield return null;
        }
    }
}

public class WetTrail : MonoBehaviour
{
    public float radius = 1f, wetDuration = 2f, lifetime = 4f;
    public Sprite sprite;
    private float expires, nextScan;
    private void Start()
    {
        expires = Time.time + Mathf.Max(.1f, lifetime);
        if (sprite != null)
        {
            SpriteRenderer visual = gameObject.AddComponent<SpriteRenderer>();
            visual.sprite = sprite;
            visual.color = new Color(.25f, .65f, 1f, .16f);
            visual.sortingOrder = 1;
            float width = Mathf.Max(.001f, sprite.bounds.size.x);
            float height = Mathf.Max(.001f, sprite.bounds.size.y);
            transform.localScale = new Vector3(2f * radius / width, 2f * radius / height, 1f);
        }
    }
    private void Update()
    {
        if (Time.time >= expires) { Destroy(gameObject); return; }
        if (Time.time < nextScan) return;
        nextScan = Time.time + .2f;
        HashSet<EnemyModifiers> seen = new HashSet<EnemyModifiers>();
        foreach (Collider2D c in Physics2D.OverlapCircleAll(transform.position, Mathf.Max(.1f, radius)))
        {
            EnemyModifiers enemy = c.GetComponentInParent<EnemyModifiers>();
            if (enemy != null && !enemy.IsDefeated && seen.Add(enemy)) enemy.ApplyWet(wetDuration);
        }
    }
}
