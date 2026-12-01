using UnityEngine;
using TMPro;
using System.Collections;

public enum EnemyMaterialType { Wood, Brick, Steel }
public enum DamageType { Basic, Fire, Steel, Explosive }

public class EnemyModifiers : MonoBehaviour
{
    public string enemyType;
    public EnemyMaterialType materialType;
    private bool fireWeakened;

    private float damageTakenBonus;
    private float bonusUntil;
    public float MaxHealth => maxHealth;
    public void ApplyBurn(float damage, Transform source) { StartCoroutine(Burn(damage, source)); }
    private IEnumerator Burn(float damage, Transform source)
    {
        for (int i = 0; i < 2; i++)
        {
            yield return new WaitForSeconds(1f);
            if (defeated) yield break;
            ApplyDamage(damage, DamageType.Fire, 0, source);
        }
    }
    public void ApplyTemporaryBonus(float bonus, float seconds)
    {
        if (Time.time >= bonusUntil || bonus >= damageTakenBonus) damageTakenBonus = bonus;
        bonusUntil = Mathf.Max(bonusUntil, Time.time + seconds);
    }
    public void ApplySharedDamage(float amount, Transform source)
    {
        if (defeated || amount <= 0f) return;
        enemyHealth -= amount;
        if (enemyHealth <= 0f) { BufferTurret.RewardKill(source); Defeat(); }
    }
    public void ApplyDamage(float amount, DamageType type, float trueDamage = 0f, Transform source = null)
    {
        if (defeated || amount < 0f) return;
        float multiplier = 1f;
        switch (materialType)
        {
            case EnemyMaterialType.Wood:
                if (type == DamageType.Fire || type == DamageType.Steel) multiplier = 2f;
                else if (type == DamageType.Explosive) multiplier = 3f;
                break;
            case EnemyMaterialType.Brick:
                if (type == DamageType.Fire) multiplier = .25f;
                else if (type == DamageType.Explosive) multiplier = 2f;
                else if (type == DamageType.Basic) multiplier = .3f;
                break;
            case EnemyMaterialType.Steel:
                if (type == DamageType.Fire) multiplier = .75f;
                else if (type == DamageType.Steel) multiplier = .4f;
                else if (type == DamageType.Basic) multiplier = .15f;
                if (fireWeakened && type != DamageType.Fire) multiplier *= 1.5f;
                if (type == DamageType.Fire && amount > 0f) fireWeakened = true;
                break;
        }
        float aura = BufferTurret.AttackDamageMultiplier(source, this);
        float slow = SlowTurret.DamageMultiplier(this, type);
        float mark = Time.time < bonusUntil ? 1f + damageTakenBonus : 1f;
        float finalDamage = amount * multiplier * aura * slow * mark + Mathf.Max(0f, trueDamage);
        enemyHealth -= finalDamage;
        SlowTurret.ShareDamage(this, finalDamage, source);
        if (enemyHealth <= 0f) { BufferTurret.RewardKill(source); Defeat(); }
    }
    public string[] enemyWeaknesses;
    public string[] enemyStrengths;
    public float enemyHealth;
    [Tooltip("Leave empty to tint all sprite renderers on this enemy.")]
    public SpriteRenderer[] healthSprites;
    public Color lowHealthColor = Color.red;
    private Color[] originalColors;
    private float maxHealth;
    private bool defeated;
    private LevelPlay level;
    private TextMeshPro healthLabel;
    public bool IsDefeated => defeated;

    private void Awake()
    {
        maxHealth = Mathf.Max(enemyHealth, 0.001f);
        if (healthSprites == null || healthSprites.Length == 0)
            healthSprites = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[healthSprites.Length];
        for (int i = 0; i < healthSprites.Length; i++)
            if (healthSprites[i] != null) originalColors[i] = healthSprites[i].color;
    }

    private void Start()
    {
        level = FindFirstObjectByType<LevelPlay>();
    }

    private void Update()
    {
        if (level != null && level.showEnemyHealth)
        {
            if (healthLabel == null)
            {
                GameObject label = new GameObject("Enemy Health Number");
                healthLabel = label.AddComponent<TextMeshPro>();
                healthLabel.fontSize = 3;
                healthLabel.alignment = TextAlignmentOptions.Center;
                healthLabel.color = Color.white;
                healthLabel.rectTransform.sizeDelta = new Vector2(5f, 1f);
                healthLabel.transform.localScale = Vector3.one * 0.3f;
                healthLabel.sortingOrder = 100;
            }
            if (!healthLabel.gameObject.activeSelf) healthLabel.gameObject.SetActive(true);
            healthLabel.text = Mathf.Max(0f, enemyHealth).ToString("0.#") + " / " + maxHealth.ToString("0.#");
            healthLabel.transform.position = transform.position + new Vector3(0, 0.7f, -0.1f);
        }
        else if (healthLabel != null && healthLabel.gameObject.activeSelf)
            healthLabel.gameObject.SetActive(false);
        float damageFraction = 1f - Mathf.Clamp01(enemyHealth / maxHealth);
        for (int i = 0; i < healthSprites.Length; i++)
            if (healthSprites[i] != null)
            {
                Color tint = Color.Lerp(originalColors[i], lowHealthColor, damageFraction);
                tint.a = originalColors[i].a;
                healthSprites[i].color = tint;
            }
        if (enemyHealth <= 0) Defeat();
    }

    private void OnDestroy()
    {
        if (healthLabel != null) Destroy(healthLabel.gameObject);
    }

    public void Defeat()
    {
        if (defeated) return;
        SlowTurret.OnDeath(this);
        defeated = true;
        EnemyMaterialDrop drop = GetComponent<EnemyMaterialDrop>();
        if (drop != null) drop.DropMaterial();
        Destroy(gameObject);
    }
}
