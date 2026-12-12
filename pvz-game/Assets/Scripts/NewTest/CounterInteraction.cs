using UnityEngine;
using UnityEngine.UI;

public class CounterInteraction : MonoBehaviour
{
    [Header("UI Элементы")]
    public GameObject qrCodePanel;
    public Slider scanProgressBar;
    public GameObject questTracker;

    [Header("Настройки")]
    public float scanTime = 1.5f;
    public int itemsInOrder = 2;

    private bool isPlayerInRange = false;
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null) player.SetCurrentCounter(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            CancelScanning();
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null) player.ClearCurrentCounter();
        }
    }

    public void Interact()
    {
        if (!isPlayerInRange || isScanning) return;

        if (!OrderManager.Instance.hasActiveOrder)
        {
            StartScanning();
        }
        else if (OrderManager.Instance.IsOrderComplete())
        {
            GiveOrderToCustomer();
        }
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
        Collider[] itemsOnCounter = Physics.OverlapSphere(transform.position, 2f);
        foreach (var col in itemsOnCounter)
        {
            ParcelItem item = col.GetComponent<ParcelItem>();
            if (item != null && item.isScannedForOrder) Destroy(item.gameObject);
        }
        OrderManager.Instance.CompleteOrder();
    }

    private void CancelScanning()
    {
        isScanning = false;
        currentScanTime = 0f;
        if (qrCodePanel != null) qrCodePanel.SetActive(false);
        if (scanProgressBar != null) scanProgressBar.gameObject.SetActive(false);
    }
}
