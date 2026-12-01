using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Enemy Catalog")]
public class EnemyCatalog : ScriptableObject
{
    public List<GameObject> enemies = new List<GameObject>();
}
