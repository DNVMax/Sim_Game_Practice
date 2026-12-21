using UnityEngine;
using TMPro;

public class ParcelItem : MonoBehaviour
{
    [Header("Данные посылки")]
    public string parcelID;
    public string shelfNumber = "Не разложена";
    public bool isScannedForOrder = false;

    [Header("Визуал")]
    public TextMeshPro labelText;

    private void Awake()
    {
        // Генерируем случайный 3-значный номер от 100 до 999
        parcelID = Random.Range(100, 1000).ToString();
        UpdateLabel();
    }

    public void SetShelf(string shelf)
    {
        shelfNumber = shelf;
    }

    public void ClearShelf()
    {
        shelfNumber = "Не разложена";
    }

    public bool IsOnShelf()
    {
        return !string.IsNullOrEmpty(shelfNumber) && shelfNumber != "Не разложена";
    }

    private void UpdateLabel()
    {
        if (labelText != null)
        {
            labelText.text = "#" + parcelID;
        }
    }
}
