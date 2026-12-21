using System.Collections.Generic;
using UnityEngine;

public class StorageShelf : MonoBehaviour
{
    [Header("Настройки полки")]
    public string shelfName = "А-1";
    public int maxCapacity = 4;

    // Список посылок, которые сейчас стоят на этой полке
    private List<ParcelItem> itemsOnShelf = new List<ParcelItem>();

    private void OnTriggerEnter(Collider other)
    {
        ParcelItem item = other.GetComponentInParent<ParcelItem>();
        if (item != null && !itemsOnShelf.Contains(item))
        {
            if (itemsOnShelf.Count < maxCapacity)
            {
                itemsOnShelf.Add(item);
                item.SetShelf(shelfName);
            }
            else
            {
                Debug.Log($"Полка {shelfName} заполнена! Максимум: {maxCapacity}");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ParcelItem item = other.GetComponentInParent<ParcelItem>();
        if (item != null && itemsOnShelf.Contains(item))
        {
            itemsOnShelf.Remove(item);
            if (item.shelfNumber == shelfName)
            {
                item.ClearShelf();
            }
        }
    }

    private void Update()
    {
        // Очищаем список от удаленных (выданных клиенту) посылок
        itemsOnShelf.RemoveAll(item => item == null);
    }
}
