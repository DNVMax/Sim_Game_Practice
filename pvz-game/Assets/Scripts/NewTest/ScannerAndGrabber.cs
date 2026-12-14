using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScannerAndGrabber : MonoBehaviour
{
    [Header("Настройки луча и перетаскивания")]
    public Transform cameraTransform;
    public float interactDistance = 4f;
    public float dragSpeed = 15f;

    [Tooltip("Перетащи сюда объект CinemachineCamera, если хочешь, чтобы при зажатии ПКМ камера не крутилась и ты мог водить коробкой по всему экрану")]
    public CinemachineInputAxisController cameraInputController;

    private Rigidbody grabbedBox;
    private float grabDistance; // Расстояние, на котором схватили коробку

    private void Update()
    {
        if (Mouse.current == null) return;

        // ЛКМ — Сканировать (пикнуть)
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryScan();
        }

        // Нажали и ДЕРЖИМ ПКМ — хватаем коробку
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            TryGrabBox();
        }

        // Отпустили ПКМ — бросаем коробку
        if (Mouse.current.rightButton.wasReleasedThisFrame && grabbedBox != null)
        {
            DropBox();
        }
    }

    private void FixedUpdate()
    {
        if (grabbedBox != null)
        {
            // Колесиком мыши можно приближать/отдалять коробку к себе и от себя
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                grabDistance = Mathf.Clamp(grabDistance + scroll * 0.002f, 1.2f, interactDistance);
            }

            // Точка назначения строго на расстоянии grabDistance от камеры
            Vector3 targetPosition = cameraTransform.position + cameraTransform.forward * grabDistance;
            grabbedBox.linearVelocity = (targetPosition - grabbedBox.position) * dragSpeed;
        }
    }

    private void TryScan()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            ParcelItem item = hit.collider.GetComponent<ParcelItem>();
            if (item != null && OrderManager.Instance.ScanItem(item.itemName))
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
            if (hit.collider.GetComponent<ParcelItem>() != null)
            {
                grabbedBox = hit.collider.GetComponent<Rigidbody>();
                if (grabbedBox != null)
                {
                    grabDistance = hit.distance;
                    grabbedBox.useGravity = false;
                    grabbedBox.angularVelocity = Vector3.zero;
                    grabbedBox.freezeRotation = true;
                    grabbedBox.interpolation = RigidbodyInterpolation.Interpolate; // <-- Делает движение идеально плавным
                }
            }
        }
    }

    private void DropBox()
    {
        grabbedBox.useGravity = true;
        grabbedBox.freezeRotation = false;
        grabbedBox.interpolation = RigidbodyInterpolation.None; // <-- Возвращаем обратно после броска
        grabbedBox = null;
    }
}

