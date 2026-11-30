using UnityEngine;

// Put this on an enemy and assign its material sprite in the Inspector.
public class EnemyMaterialDrop : MonoBehaviour
{
    public Sprite materialSprite;
    public Color spriteColor = Color.white;
    public Vector3 spriteScale = Vector3.one;
    public float materialZ = -0.9f;
    public float flySpeed = 0.8f;
    public SpriteRenderer enemySprite;
    [Tooltip("Optional stable material ID. Leave empty to use the sprite name.")]
    public string materialId;
    [Min(1)] public int materialAmount = 1;
    private bool dropped;

    // Called when an enemy is defeated, before it is destroyed.
    public void DropMaterial()
    {
        if (dropped || !isActiveAndEnabled) return;
        dropped = true;
        if (materialSprite == null)
        {
            Debug.LogWarning("Assign a material sprite to " + name + ".", this);
            return;
        }
        LevelPlay level = FindFirstObjectByType<LevelPlay>();
        if (level != null)
            level.AddMaterial(string.IsNullOrWhiteSpace(materialId) ? materialSprite.name : materialId, materialAmount);
        else
            Debug.LogWarning("No LevelPlay found to track the dropped material.", this);

        Camera camera = Camera.main;
        if (camera == null)
        {
            Debug.LogWarning("A camera tagged MainCamera is needed for the material drop.", this);
            return;
        }

        GameObject material = new GameObject("Flying Material");
        material.transform.position = new Vector3(transform.position.x, transform.position.y, materialZ);
        SpriteRenderer sprite = material.AddComponent<SpriteRenderer>();
        sprite.sprite = materialSprite;
        sprite.color = spriteColor;
        SpriteRenderer reference = enemySprite != null ? enemySprite : GetComponentInChildren<SpriteRenderer>();
        if (reference != null)
        {
            sprite.sortingLayerID = reference.sortingLayerID;
            // Draw above the enemy's sorting order so tiles cannot obscure the drop.
            sprite.sortingOrder = reference.sortingOrder + 1;
            Vector3 enemySize = reference.bounds.size;
            Vector3 iconSize = materialSprite.bounds.size;
            float enemyMax = Mathf.Max(enemySize.x, enemySize.y);
            float iconMax = Mathf.Max(iconSize.x, iconSize.y);
            float scale = iconMax > 0f ? enemyMax * 0.5f / iconMax : 0.5f;
            material.transform.localScale = new Vector3(scale * spriteScale.x, scale * spriteScale.y, spriteScale.z);
        }
        else
        {
            sprite.sortingOrder = 1;
            material.transform.localScale = spriteScale * 0.5f;
        }
        FlyingMaterial flying = material.AddComponent<FlyingMaterial>();
        flying.Setup(camera, flySpeed, materialZ);
    }
}

// The effect has its own GameObject, so it survives the enemy being destroyed.
public class FlyingMaterial : MonoBehaviour
{
    private Camera targetCamera;
    private float speed;
    private float zPosition;
    private Vector2 screenPosition;

    public void Setup(Camera camera, float flySpeed, float materialZ)
    {
        targetCamera = camera;
        speed = Mathf.Max(0.01f, flySpeed);
        zPosition = materialZ;
        Vector3 screen = camera.WorldToScreenPoint(transform.position);
        screenPosition = new Vector2(screen.x, screen.y);
    }

    private void Update()
    {
        if (targetCamera == null)
        {
            Destroy(gameObject);
            return;
        }
        Rect area = targetCamera.pixelRect;
        Vector2 destination = new Vector2(area.xMax + area.width * 0.1f, area.yMax + area.height * 0.1f);
        screenPosition = Vector2.MoveTowards(screenPosition, destination, speed * area.height * Time.deltaTime);

        float depth = targetCamera.WorldToScreenPoint(new Vector3(transform.position.x, transform.position.y, zPosition)).z;
        Vector3 world = targetCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth));
        world.z = zPosition;
        transform.position = world;

        if (screenPosition.x > area.xMax && screenPosition.y > area.yMax)
            Destroy(gameObject);
    }
}
