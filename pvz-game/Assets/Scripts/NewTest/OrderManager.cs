using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance;

    [Header("UI Трекер заказа")]
    public GameObject questTrackerPanel;
    public TextMeshProUGUI questListText;

    // Хранит связку: ID посылки -> Информация о заказе
    private class OrderEntry
    {
        public string parcelID;
        public string shelfName;
        public bool isScanned;
    }

    private List<OrderEntry> currentOrder = new List<OrderEntry>();
    private int currentOrderNumber = 1000;
    public bool hasActiveOrder = false;

    private void Awake()
    {
        Instance = this;
        if (questTrackerPanel != null) questTrackerPanel.SetActive(false);
    }

    public void GenerateNewOrder(int itemCount)
    {
        currentOrder.Clear();

        // Находим все посылки на сцене
        ParcelItem[] allParcels = FindObjectsByType<ParcelItem>(FindObjectsSortMode.None);

        // Отбираем только те, что разложены по полкам и еще не отсканированы
        List<ParcelItem> availableOnShelves = new List<ParcelItem>();
        foreach (ParcelItem parcel in allParcels)
        {
            if (!parcel.isScannedForOrder && parcel.IsOnShelf())
            {
                availableOnShelves.Add(parcel);
            }
        }

        if (availableOnShelves.Count == 0)
        {
            Debug.Log("На стеллажах нет разложенных товаров! Сначала разложите посылки на полки.");
            return;
        }

        hasActiveOrder = true;
        currentOrderNumber = Random.Range(1000, 9999);

        int actualCount = Mathf.Min(itemCount, availableOnShelves.Count);

        for (int i = 0; i < actualCount; i++)
        {
            int randomIndex = Random.Range(0, availableOnShelves.Count);
            ParcelItem chosenParcel = availableOnShelves[randomIndex];

            currentOrder.Add(new OrderEntry
            {
                parcelID = chosenParcel.parcelID,
                shelfName = chosenParcel.shelfNumber,
                isScanned = false
            });

            availableOnShelves.RemoveAt(randomIndex);
        }

        if (questTrackerPanel != null) questTrackerPanel.SetActive(true);
        UpdateTrackerUI();
    }

    public bool ScanItem(string scannedID)
    {
        if (!hasActiveOrder) return false;

        foreach (var entry in currentOrder)
        {
            if (entry.parcelID == scannedID && !entry.isScanned)
            {
                entry.isScanned = true;
                UpdateTrackerUI();
                return true;
            }
        }
        return false;
    }

    private void UpdateTrackerUI()
    {
        string text = $"<b>Заказ №{currentOrderNumber}:</b>\n";
        foreach (var entry in currentOrder)
        {
            string line = $"Коробка #{entry.parcelID} — Полка {entry.shelfName}";
            text += entry.isScanned ? $"<color=green>[V] {line}</color>\n" : $"[ ] {line}\n";
        }

        if (questListText != null) questListText.text = text;
    }

    public bool IsOrderComplete()
    {
        if (!hasActiveOrder || currentOrder.Count == 0) return false;

        foreach (var entry in currentOrder)
        {
            if (!entry.isScanned) return false;
        }
        return true;
    }

    public void CompleteOrder()
    {
        hasActiveOrder = false;
        currentOrder.Clear();
        if (questTrackerPanel != null) questTrackerPanel.SetActive(false);
    }

    public int GetOrderCount()
    {
        return currentOrder.Count;
    }
}
