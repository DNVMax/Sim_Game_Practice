using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScannerAndGrabber : MonoBehaviour
{
    [Header("Настройки луча и перетаскивания")]
    public Transform cameraTransform;
    public float interactDistance = 4f;
    public float dragSpeed = 15f;

    [Tooltip("Перетащи сюда объект CinemachineCamera, если хочешь блокировать поворот камеры при перетаскивании")]
    public CinemachineInputAxisController cameraInputController;

    private Rigidbody grabbedBox;
    private float grabDistance;

    private void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryScan();
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            TryGrabBox();
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame && grabbedBox != null)
        {
            DropBox();
        }
    }

    private void FixedUpdate()
    {
        if (grabbedBox != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                grabDistance = Mathf.Clamp(grabDistance + scroll * 0.002f, 1.2f, interactDistance);
            }

            Vector3 targetPosition = cameraTransform.position + cameraTransform.forward * grabDistance;
            grabbedBox.linearVelocity = (targetPosition - grabbedBox.position) * dragSpeed;
        }
    }

    private void TryScan()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            ParcelItem item = hit.collider.GetComponentInParent<ParcelItem>();
            if (item != null && OrderManager.Instance.ScanItem(item.parcelID))
            {
                item.isScannedForOrder = true;
            }
        }
    }

    private void TryGrabBox()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            // Проверяем, смотрим ли мы на маленькую посылку
            ParcelItem parcel = hit.collider.GetComponentInParent<ParcelItem>();
            if (parcel != null)
            {
                StartGrabbing(parcel.GetComponent<Rigidbody>(), hit.distance);
                return;
            }

            // Или на закрытую большую транспортную коробку
            ShippingBox shippingBox = hit.collider.GetComponentInParent<ShippingBox>();
            if (shippingBox != null && !shippingBox.isOpen)
            {
                StartGrabbing(shippingBox.GetComponent<Rigidbody>(), hit.distance);
            }
        }
    }

    private void StartGrabbing(Rigidbody rb, float distance)
    {
        if (rb == null) return;

        grabbedBox = rb;
        grabDistance = distance;
        grabbedBox.useGravity = false;
        grabbedBox.angularVelocity = Vector3.zero;
        grabbedBox.freezeRotation = true;
        grabbedBox.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void DropBox()
    {
        if (grabbedBox == null) return;

        grabbedBox.useGravity = true;
        grabbedBox.freezeRotation = false;
        grabbedBox.interpolation = RigidbodyInterpolation.None;
        grabbedBox = null;
    }
}
