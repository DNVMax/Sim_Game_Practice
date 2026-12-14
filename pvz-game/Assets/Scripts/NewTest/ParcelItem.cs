using UnityEngine;
using TMPro;

public class ParcelItem : MonoBehaviour
{
    public string itemName = "Кроссовки";
    public bool isScannedForOrder = false;
    public TextMeshPro labelText; // Ссылка на 3D-текст на коробке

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
