using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteractor : MonoBehaviour
{
    public Transform cameraTransform;
    public float interactDistance = 3.5f;
    public TextMeshProUGUI promptText;

    private void Update()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable != null)
            {
                string prompt = interactable.GetPrompt();
                if (!string.IsNullOrEmpty(prompt))
                {
                    if (promptText != null)
                    {
                        promptText.gameObject.SetActive(true);
                        promptText.text = prompt;
                    }

                    if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                    {
                        interactable.Interact();
                    }
                    return;
                }
            }
        }

        if (promptText != null && promptText.gameObject.activeSelf)
        {
            promptText.gameObject.SetActive(false);
        }
    }
}
