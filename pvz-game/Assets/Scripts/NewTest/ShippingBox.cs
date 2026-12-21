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
        if (itemPrefabs == null || itemPrefabs.Length == 0 || innerItemPoints.Length == 0) return;

        foreach (Transform point in innerItemPoints)
        {
            GameObject randomPrefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
            GameObject newItem = Instantiate(randomPrefab, point.position, point.rotation, transform);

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
        if (!isOpen)
        {
            if (HasBoxOnTop()) return "Сначала снимите коробку сверху";
            return "[E] Открыть коробку";
        }

        if (IsBoxEmpty()) return "[E] Выбросить пустую коробку";

        return "";
    }

    public void Interact()
    {
        if (!isOpen)
        {
            if (HasBoxOnTop()) return;
            OpenBox();
        }
        else if (IsBoxEmpty())
        {
            Destroy(gameObject);
        }
    }

    private bool HasBoxOnTop()
    {
        Collider[] boxColliders = GetComponentsInChildren<Collider>();
        if (boxColliders.Length == 0) return false;

        Bounds totalBounds = boxColliders[0].bounds;
        for (int i = 1; i < boxColliders.Length; i++)
        {
            totalBounds.Encapsulate(boxColliders[i].bounds);
        }

        // Проверяем небольшую зону прямо над крышкой коробки
        Vector3 topCheckCenter = new Vector3(totalBounds.center.x, totalBounds.max.y + 0.15f, totalBounds.center.z);
        Vector3 topCheckHalfExtents = new Vector3(totalBounds.extents.x * 0.8f, 0.1f, totalBounds.extents.z * 0.8f);

        Collider[] hits = Physics.OverlapBox(topCheckCenter, topCheckHalfExtents);
        foreach (var col in hits)
        {
            ShippingBox otherBox = col.GetComponentInParent<ShippingBox>();
            if (otherBox != null && otherBox != this)
            {
                return true;
            }
        }
        return false;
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

    private bool IsBoxEmpty()
    {
        Collider[] boxColliders = GetComponentsInChildren<Collider>();
        if (boxColliders.Length == 0) return true;

        Bounds totalBounds = boxColliders[0].bounds;
        for (int i = 1; i < boxColliders.Length; i++)
        {
            totalBounds.Encapsulate(boxColliders[i].bounds);
        }

        Collider[] objectsInside = Physics.OverlapBox(totalBounds.center, totalBounds.extents * 0.9f);
        foreach (var col in objectsInside)
        {
            if (col.GetComponentInParent<ParcelItem>() != null)
            {
                return false;
            }
        }

        return true;
    }
}
