using UnityEngine;
using TMPro;

public class DataView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Data _data;

    private void OnEnable()
    {
        _data.TextChanged += ChangeText;
    }

    private void OnDisable()
    {
        _data.TextChanged -= ChangeText;
    }

    private void ChangeText(string name, int createdCount, int spawnedCount, int activeCount)
    {
        _text.text = $"Created {name}: " + createdCount.ToString() + "\n"
            + $"Spawned {name}: " + spawnedCount.ToString() + "\n"
            + $"Active {name}: " + activeCount.ToString();
    }
}