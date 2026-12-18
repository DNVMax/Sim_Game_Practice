using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CounterInteraction : MonoBehaviour, IInteractable
{
    [Header("UI Элементы")]
    public GameObject qrCodePanel;
    public Slider scanProgressBar;
    public GameObject questTracker;

    [Header("Квадратная зона выдачи на стойке")]
    public Transform deliveryZonePoint;
    public Vector3 deliveryBoxSize = new Vector3(1.5f, 0.5f, 0.8f);

    [Header("Настройки")]
    public float scanTime = 1.5f;
    public int itemsInOrder = 2;

    private bool isScanning = false;
    private float currentScanTime = 0f;

    private void Start()
    {
        if (qrCodePanel != null) qrCodePanel.SetActive(false);
        if (scanProgressBar != null)
        {
            scanProgressBar.gameObject.SetActive(false);
            scanProgressBar.value = 0f;
        }
        if (questTracker != null) questTracker.SetActive(false);
    }

    public string GetPrompt()
    {
        if (isScanning) return "";
        if (!OrderManager.Instance.hasActiveOrder) return "[E] Сканировать QR-код";

        if (OrderManager.Instance.IsOrderComplete())
        {
            if (AreAllItemsOnCounter())
                return "[E] Выдать заказ";
            else
                return "Положите отсканированные товары на стойку";
        }

        return "Соберите и отсканируйте заказ на складе";
    }

    public void Interact()
    {
        if (isScanning) return;

        if (!OrderManager.Instance.hasActiveOrder)
        {
            StartScanning();
        }
        else if (OrderManager.Instance.IsOrderComplete() && AreAllItemsOnCounter())
        {
            GiveOrderToCustomer();
        }
    }

    private bool AreAllItemsOnCounter()
    {
        Vector3 checkCenter = deliveryZonePoint != null ? deliveryZonePoint.position : transform.position;
        Quaternion checkRotation = deliveryZonePoint != null ? deliveryZonePoint.rotation : transform.rotation;

        Collider[] hits = Physics.OverlapBox(checkCenter, deliveryBoxSize * 0.5f, checkRotation);

        int scannedItemsOnTable = 0;
        foreach (var col in hits)
        {
            ParcelItem item = col.GetComponent<ParcelItem>();
            if (item != null && item.isScannedForOrder)
            {
                scannedItemsOnTable++;
            }
        }

        return scannedItemsOnTable >= OrderManager.Instance.GetOrderCount();
    }

    private void StartScanning()
    {
        isScanning = true;
        currentScanTime = 0f;
        if (qrCodePanel != null) qrCodePanel.SetActive(true);
        if (scanProgressBar != null)
        {
            scanProgressBar.gameObject.SetActive(true);
            scanProgressBar.value = 0f;
        }
    }

    private void Update()
    {
        if (isScanning)
        {
            currentScanTime += Time.deltaTime;
            if (scanProgressBar != null) scanProgressBar.value = currentScanTime / scanTime;
            if (currentScanTime >= scanTime) FinishScanning();
        }
    }

    private void FinishScanning()
    {
        isScanning = false;
        if (qrCodePanel != null) qrCodePanel.SetActive(false);
        if (scanProgressBar != null) scanProgressBar.gameObject.SetActive(false);
        OrderManager.Instance.GenerateNewOrder(itemsInOrder);
    }

    private void GiveOrderToCustomer()
    {
        Vector3 checkCenter = deliveryZonePoint != null ? deliveryZonePoint.position : transform.position;
        Quaternion checkRotation = deliveryZonePoint != null ? deliveryZonePoint.rotation : transform.rotation;
        Collider[] itemsOnCounter = Physics.OverlapBox(checkCenter, deliveryBoxSize * 0.5f, checkRotation);

        foreach (var col in itemsOnCounter)
        {
            ParcelItem item = col.GetComponent<ParcelItem>();
            if (item != null && item.isScannedForOrder)
            {
                Destroy(item.gameObject);
            }
        }
        OrderManager.Instance.CompleteOrder();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 checkCenter = deliveryZonePoint != null ? deliveryZonePoint.position : transform.position;
        Quaternion checkRotation = deliveryZonePoint != null ? deliveryZonePoint.rotation : transform.rotation;

        Gizmos.matrix = Matrix4x4.TRS(checkCenter, checkRotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, deliveryBoxSize);
    }
}
