using System.Collections.Generic;
using UnityEngine;

public class ShippingBox : MonoBehaviour, IInteractable
{
    [Header("Створки коробки")]
    public Transform leftFlap;
    public Transform rightFlap;

    [Header("Углы открытия")]
    public Vector3 leftOpenRotation = new Vector3(120f, 0, 0);
    public Vector3 rightOpenRotation = new Vector3(-120f, 0, 0);
    public float openSpeed = 5f;

    [Header("Товары внутри коробки")]
    public GameObject[] itemPrefabs;
    public Transform[] innerItemPoints;

    [HideInInspector] public bool isOpen = false;
    private Quaternion leftClosedRot, rightClosedRot;
    private Quaternion leftTargetRot, rightTargetRot;
    private List<GameObject> spawnedItems = new List<GameObject>();

    private void Start()
    {
        if (leftFlap != null) leftClosedRot = leftFlap.localRotation;
        if (rightFlap != null) rightClosedRot = rightFlap.localRotation;

        FillBoxWithItems();
    }

    private void FillBoxWithItems()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0 || innerItemPoints.Length == 0 || OrderManager.Instance == null) return;

        List<string> possibleNames = OrderManager.Instance.allPossibleItems;
        if (possibleNames.Count == 0) return;

        foreach (Transform point in innerItemPoints)
        {
            GameObject randomPrefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
            GameObject newItem = Instantiate(randomPrefab, point.position, point.rotation, transform);

            ParcelItem parcel = newItem.GetComponent<ParcelItem>();
            if (parcel != null)
            {
                string randomName = possibleNames[Random.Range(0, possibleNames.Count)];
                parcel.SetItemName(randomName);
            }

            newItem.SetActive(false);
            spawnedItems.Add(newItem);
        }
    }

    private void Update()
    {
        if (isOpen)
        {
            if (leftFlap != null)
                leftFlap.localRotation = Quaternion.Lerp(leftFlap.localRotation, leftTargetRot, Time.deltaTime * openSpeed);
            if (rightFlap != null)
                rightFlap.localRotation = Quaternion.Lerp(rightFlap.localRotation, rightTargetRot, Time.deltaTime * openSpeed);
        }
    }

    public string GetPrompt()
    {
        if (!isOpen) return "[E] Открыть коробку";

        // Если коробка открыта и все товары из неё уже забрали — разрешаем выбросить
        if (IsBoxEmpty()) return "[E] Выбросить пустую коробку";

        return "";
    }

    public void Interact()
    {
        if (!isOpen)
        {
            OpenBox();
        }
        else if (IsBoxEmpty())
        {
            Destroy(gameObject); // Удаляем пустую коробку с карты
        }
    }

    public void OpenBox()
    {
        isOpen = true;
        leftTargetRot = leftClosedRot * Quaternion.Euler(leftOpenRotation);
        rightTargetRot = rightClosedRot * Quaternion.Euler(rightOpenRotation);

        foreach (GameObject item in spawnedItems)
        {
            if (item != null)
            {
                item.SetActive(true);
                item.transform.SetParent(null);

                Rigidbody rb = item.GetComponent<Rigidbody>();
                if (rb != null) rb.WakeUp();
            }
        }
    }

    // Проверяем, не осталось ли товаров внутри коробки
    private bool IsBoxEmpty()
    {
        // Оцениваем центр и размер самой коробки по её коллайдерам
        Collider[] boxColliders = GetComponentsInChildren<Collider>();
        if (boxColliders.Length == 0) return true;

        Bounds totalBounds = boxColliders[0].bounds;
        for (int i = 1; i < boxColliders.Length; i++)
        {
            totalBounds.Encapsulate(boxColliders[i].bounds);
        }

        // Проверяем, есть ли внутри границ коробки хоть одна посылка
        Collider[] objectsInside = Physics.OverlapBox(totalBounds.center, totalBounds.extents * 0.9f);
        foreach (var col in objectsInside)
        {
            if (col.GetComponent<ParcelItem>() != null)
            {
                return false; // Внутри ещё лежит товар
            }
        }

        return true; // Коробка пуста
    }
}
