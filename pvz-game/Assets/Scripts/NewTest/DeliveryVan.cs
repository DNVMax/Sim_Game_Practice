using System.Collections;
using UnityEngine;
using TMPro;

public class DeliveryVan : MonoBehaviour, IInteractable
{
    [Header("Настройки разгрузки")]
    public GameObject shippingBoxPrefab;    // Префаб большой коробки (ShippingBox)
    public Transform[] warehouseDropPoints; // 4-6 точек в ПВЗ, куда появятся коробки
    public int minBoxes = 4;
    public int maxBoxes = 6;

    [Header("UI Уведомление")]
    public TextMeshProUGUI notificationText;
    public float notificationDuration = 3f;

    private bool isUnloaded = false;

    private void Start()
    {
        if (notificationText != null) notificationText.gameObject.SetActive(false);
    }

    public string GetPrompt()
    {
        return isUnloaded ? "Машина пуста" : "[E] Разгрузить товары";
    }

    public void Interact()
    {
        if (isUnloaded) return;
        UnloadTruck();
    }

    private void UnloadTruck()
    {
        if (shippingBoxPrefab == null || warehouseDropPoints.Length == 0) return;

        isUnloaded = true;
        int boxCount = Random.Range(minBoxes, maxBoxes + 1);

        for (int i = 0; i < boxCount; i++)
        {
            Transform point = warehouseDropPoints[i % warehouseDropPoints.Length];
            int stackLevel = i / warehouseDropPoints.Length;
            Vector3 spawnPos = point.position + Vector3.up * (stackLevel * 0.7f);

            Instantiate(shippingBoxPrefab, spawnPos, point.rotation);
        }

        if (notificationText != null)
        {
            StartCoroutine(ShowNotification("Товары загружены!"));
        }
    }

    private IEnumerator ShowNotification(string message)
    {
        notificationText.text = message;
        notificationText.gameObject.SetActive(true);
        yield return new WaitForSeconds(notificationDuration);
        notificationText.gameObject.SetActive(false);
    }
}
