using UnityEngine;

public class ShippingBox : MonoBehaviour, IInteractable
{
    [Header("Створки коробки")]
    public Transform leftFlap;
    public Transform rightFlap;

    [Header("Углы открытия")]
    public Vector3 leftOpenRotation = new Vector3(-120f, 0, 0);
    public Vector3 rightOpenRotation = new Vector3(-120f, 0, 0);
    public float openSpeed = 5f;

    [HideInInspector] public bool isOpen = false;
    private Quaternion leftClosedRot, rightClosedRot;
    private Quaternion leftTargetRot, rightTargetRot;

    private void Start()
    {
        if (leftFlap != null) leftClosedRot = leftFlap.localRotation;
        if (rightFlap != null) rightClosedRot = rightFlap.localRotation;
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
        return isOpen ? "" : "[E] Открыть коробку";
    }

    public void Interact()
    {
        if (!isOpen) OpenBox();
    }

    public void OpenBox()
    {
        isOpen = true;
        leftTargetRot = leftClosedRot * Quaternion.Euler(leftOpenRotation);
        rightTargetRot = rightClosedRot * Quaternion.Euler(rightOpenRotation);
    }
}
