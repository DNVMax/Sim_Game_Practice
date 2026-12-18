using UnityEngine;
using TMPro;

public class ParcelItem : MonoBehaviour
{
    public string itemName = "Кроссовки";
    public bool isScannedForOrder = false;
    public TextMeshPro labelText;

    private void Start()
    {
        UpdateLabel();
    }

    public void SetItemName(string newName)
    {
        itemName = newName;
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        if (labelText != null)
        {
            labelText.text = itemName;
        }
    }
}
