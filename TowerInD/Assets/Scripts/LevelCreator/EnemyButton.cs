using TMPro;
using UnityEngine;

public class EnemyButton : MonoBehaviour
{
    public GameObject enemyPrefab;
    private void Start()
    {
        TMP_Text label = GetComponentInChildren<TMP_Text>(true);
        if (label != null && enemyPrefab != null) label.text = enemyPrefab.name;
    }
}
