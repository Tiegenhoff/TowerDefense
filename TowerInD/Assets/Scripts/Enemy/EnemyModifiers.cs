using UnityEngine;
using TMPro;

public enum EnemyMaterialType { Wood, Brick, Steel }
public enum DamageType { Basic, Fire, Steel, Explosive }

public class EnemyModifiers : MonoBehaviour
{
    public string enemyType;
    public EnemyMaterialType materialType;
    private bool fireWeakened;

    public void ApplyDamage(float amount, DamageType type, float trueDamage = 0f)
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
        enemyHealth -= amount * multiplier + Mathf.Max(0f, trueDamage);
        if (enemyHealth <= 0f) Defeat();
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
        defeated = true;
        EnemyMaterialDrop drop = GetComponent<EnemyMaterialDrop>();
        if (drop != null) drop.DropMaterial();
        Destroy(gameObject);
    }
}
