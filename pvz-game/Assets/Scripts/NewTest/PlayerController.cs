using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float currentSpeed;
    public float walkSpeed = 3f;
    public float sprintSpeed = 5f;
    private CounterInteraction currentCounter;
    private float _verticalVelocity;
    private float _gravity = -9.81f;
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private CinemachineCamera _cinCam;

    private Vector2 _move;
    private void Start()
    {
        currentSpeed = walkSpeed;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnMove(InputValue val)
    {
        _move = val.Get<Vector2>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed)
        {
            currentSpeed = sprintSpeed;
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        if (_characterController.isGrounded && _verticalVelocity < 0)
        {
            _verticalVelocity = -2f;
        }
        _verticalVelocity += _gravity * Time.deltaTime;

        Vector3 horizontalMove = (GetForward() * _move.y + GetRight() * _move.x) * currentSpeed;
        Vector3 finalMove = new Vector3(horizontalMove.x, _verticalVelocity, horizontalMove.z);
        _characterController.Move(finalMove * Time.deltaTime);

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }
    }
    private void TryInteract()
    {
        // Если мы стоим рядом со стойкой, выз ываем её метод Interact
        if (currentCounter != null)
        {
            currentCounter.Interact();
        }
    }
    public void SetCurrentCounter(CounterInteraction counter)
    {
        currentCounter = counter;
    }

    public void ClearCurrentCounter()
    {
        currentCounter = null;
    }

    private Vector3 GetForward()
    {
        Vector3 forward = _cinCam.transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    private Vector3 GetRight()
    {
        Vector3 right = _cinCam.transform.right;
        right.y = 0;
        return right.normalized;
    }
}