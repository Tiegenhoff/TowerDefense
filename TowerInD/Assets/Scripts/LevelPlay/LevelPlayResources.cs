using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class LevelPlay : MonoBehaviour
{
    [Header("Lives and Materials")]
    [Min(0)] public int startingLives = 100;
    public float lives { get; private set; }
    public TMP_Text livesText;
    public TMP_Text materialTotalText;
    [Tooltip("UI object to shake when a life is lost.")]
    public RectTransform healthShakeTarget;
    public float shakeDuration = 0.3f;
    public float shakeStrength = 8f;

    [Serializable] private class MaterialEntry { public string id; public int amount; }
    [Serializable] private class MaterialSave { public List<MaterialEntry> entries = new List<MaterialEntry>(); }
    private MaterialSave materials = new MaterialSave();
    private Coroutine shakeRoutine;
    private Vector2 shakeOrigin;
    private bool shaking;
    private readonly Dictionary<Vector3Int, GameObject> placedUnits = new Dictionary<Vector3Int, GameObject>();
    private GameObject selectedRadius;
    [Header("Enemy Health Display")]
    public bool showEnemyHealth;
    [SerializeField] private TMP_Text healthToggleLabel;

    public void ToggleEnemyHealth()
    {
        showEnemyHealth = !showEnemyHealth;
        if (healthToggleLabel != null)
            healthToggleLabel.text = showEnemyHealth ? "Enemy HP: ON" : "Enemy HP: OFF";
    }

    private void InitializeLevelResources()
    {
        lives = Mathf.Max(0, startingLives);
        materials = new MaterialSave();
        RefreshResourceUI();
        CreateLevelMenus();
        if (lives <= 0) ShowGameOver();
    }

    public int GetMaterialAmount(string id)
    {
        MaterialEntry entry = materials.entries.Find(item => item.id == id);
        return entry == null ? 0 : entry.amount;
    }

    public void AddMaterial(string id, int amount)
    {
        if (string.IsNullOrWhiteSpace(id) || amount <= 0) return;
        MaterialEntry entry = materials.entries.Find(item => item.id == id);
        if (entry == null) { entry = new MaterialEntry { id = id }; materials.entries.Add(entry); }
        entry.amount += amount;
        RefreshResourceUI();
    }

    public void LoseLives(float amount)
    {
        if (amount <= 0 || lives <= 0) return;
        lives = Mathf.Max(0f, lives - amount);
        RefreshResourceUI();
        if (healthShakeTarget != null)
        {
            if (shakeRoutine != null) StopCoroutine(shakeRoutine);
            if (!shaking) shakeOrigin = healthShakeTarget.anchoredPosition;
            shaking = true;
            shakeRoutine = StartCoroutine(ShakeHealth());
        }
        if (lives <= 0) ShowGameOver();
    }

    private void RefreshResourceUI()
    {
        if (livesText != null) livesText.text = lives.ToString("0.##");
        if (materialTotalText != null)
        {
            int total = 0;
            foreach (MaterialEntry entry in materials.entries) total += entry.amount;
            materialTotalText.text = total.ToString();
        }
    }

    private IEnumerator ShakeHealth()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration && healthShakeTarget != null)
        {
            elapsed += Time.unscaledDeltaTime;
            healthShakeTarget.anchoredPosition = shakeOrigin + UnityEngine.Random.insideUnitCircle * shakeStrength;
            yield return null;
        }
        if (healthShakeTarget != null) healthShakeTarget.anchoredPosition = shakeOrigin;
        shaking = false;
        shakeRoutine = null;
    }

    private void RegisterPlacedUnit(GameObject unit, Vector3Int cell)
    {
        cell.z = 0;
        placedUnits[cell] = unit;
    }

    private void Update()
    {
        if (placingTurrets || mainCamera == null || groundTilemap == null) return;
        Vector2 position;
        int pointerId = -1;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            position = Touchscreen.current.primaryTouch.position.ReadValue();
            pointerId = Touchscreen.current.primaryTouch.touchId.ReadValue();
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            position = Mouse.current.position.ReadValue();
        else return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointerId)) return;

        Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(position.x, position.y, -mainCamera.transform.position.z));
        Vector3Int cell = groundTilemap.WorldToCell(world);
        cell.z = 0;
        if (selectedRadius != null) Destroy(selectedRadius);
        GameObject unit;
        if (!placedUnits.TryGetValue(cell, out unit) || unit == null) return;
        GameObject prefab = null;
        float radius = 0f;
        BulletScript bullet = unit.GetComponent<BulletScript>();
        SlowTurret slow = unit.GetComponent<SlowTurret>();
        PulseTurret pulse = unit.GetComponent<PulseTurret>();
        SlowTurretScript legacy = unit.GetComponent<SlowTurretScript>();
        if (bullet != null) { prefab = bullet.towerRadiusPrefab; radius = bullet.turretRadius; }
        else if (slow != null) { prefab = slow.towerRadiusPrefab; radius = slow.turretRadius; }
        else if (pulse != null) { prefab = pulse.towerRadiusPrefab; radius = pulse.turretRadius; }
        else if (legacy != null) { prefab = legacy.towerRadiusPrefab; radius = legacy.turretRadius; }
        if (prefab != null)
        {
            selectedRadius = Instantiate(prefab, unit.transform.position, Quaternion.identity);
            selectedRadius.transform.localScale = new Vector3(radius * 2, radius * 2, 1);
            selectedRadius.transform.SetParent(unit.transform, true);
        }
    }
}
