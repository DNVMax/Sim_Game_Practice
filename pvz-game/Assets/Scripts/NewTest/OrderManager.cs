using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance;

    public List<string> allPossibleItems = new List<string> { "Кроссовки", "Чайник", "Клавиатура", "Книга", "Телефон", "Ноутбук", "Носки", "Худи", "Микрофон", "Мышка", "Наушники"};
    public GameObject questTrackerPanel;
    public TextMeshProUGUI questListText;

    private Dictionary<string, bool> currentOrder = new Dictionary<string, bool>();
    public bool hasActiveOrder = false;

    private void Awake()
    {
        Instance = this;
        if (questTrackerPanel != null) questTrackerPanel.SetActive(false);
    }

    public void GenerateNewOrder(int itemCount)
    {
        currentOrder.Clear();

        // Нахождение коробок на сцене
        ParcelItem[] boxesOnScene = FindObjectsByType<ParcelItem>();

        // Сбор уникальных товаров из имеющихся на складе
        List<string> availableItems = new List<string>();
        foreach (ParcelItem box in boxesOnScene)
        {
            if (!box.isScannedForOrder && !availableItems.Contains(box.itemName))
            {
                availableItems.Add(box.itemName);
            }
        }

        // Если на складе вообще нет коробок - заказ не создается
        if (availableItems.Count == 0)
        {
            Debug.Log("На складе пусто! Сначала примите посылки.");
            return;
        }

        hasActiveOrder = true;

        // Ограничиваем заказ, чтобы не давать в квест товаров, больше чем есть на складе
        int actualCount = Mathf.Min(itemCount, availableItems.Count);

        for (int i = 0; i < actualCount; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, availableItems.Count);
            string chosenItem = availableItems[randomIndex];

            currentOrder.Add(chosenItem, false);
            availableItems.RemoveAt(randomIndex); // Убираем, чтобы не выпал дважды
        }

        if (questTrackerPanel != null) questTrackerPanel.SetActive(true);
        UpdateTrackerUI();

        // Temp debug
        Debug.Log("Заказ принят");
    }


    public bool ScanItem(string itemName)
    {
        if (!hasActiveOrder) return false;

        if (currentOrder.ContainsKey(itemName) && !currentOrder[itemName])
        {
            currentOrder[itemName] = true;
            UpdateTrackerUI();
            
            // Temp debug
            Debug.Log("Товар пикнут: " + itemName);
            return true;
        }
        return false;
    }

    private void UpdateTrackerUI()
    {
        string text = "<b>Заказ:</b>\n";
        foreach (var item in currentOrder)
        {
            text += item.Value ? $"<color=green>[V] {item.Key}</color>\n" : $"[ ] {item.Key}\n";
        }
        if (questListText != null) questListText.text = text;
    }

    public bool IsOrderComplete()
    {
        if (!hasActiveOrder) return false;
        foreach (var item in currentOrder)
        {
            if (!item.Value) return false;
        }
        return true;
    }

    public void CompleteOrder()
    {
        hasActiveOrder = false;
        currentOrder.Clear();
        if (questTrackerPanel != null) questTrackerPanel.SetActive(false);
        // Temp debug
        Debug.Log("Товар отдан клиенту");
    }

    public int GetOrderCount()
    {
        return currentOrder.Count;
    }

}
