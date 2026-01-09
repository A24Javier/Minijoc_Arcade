using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class CrowdMovement : MonoBehaviour
{
    [Header("Velocidad y límites")]
    [SerializeField] private float forwardSpeed = 2.5f;
    [SerializeField] private float horizontalSpeed = 0.1f;
    [SerializeField] private float xLimit = 3.8f;
    [SerializeField] private float moveDuration = 0.1f; // duración de la interpolación
    [SerializeField] private bool moving = false;

    private const float EXTRA_SPD_ACCEL = 1.5f;
    private const float ACCEL_NEC_EXTRA_SPD = 0.75f;

    private const float EXTRA_SPD_HDN_NORTH = 0.5f;
    private const float DECRE_SPD_HDN_SOUTH = 0.25f;

    [Header("Input System")]
    [SerializeField] private InputActionReference touchPosition;
    [SerializeField] private InputActionReference touchPress;

    private Vector2 lastTouchPos;
    private bool touching = false;

    private void OnEnable()
    {
        touchPress.action.started += OnTouchStart;
        touchPress.action.canceled += OnTouchEnd;

        touchPress.action.Enable();
        touchPosition.action.Enable();
    }

    private void OnDisable()
    {
        touchPress.action.started -= OnTouchStart;
        touchPress.action.canceled -= OnTouchEnd;
    }

    void Update()
    {
        if (moving)
        {
            float extraSpeed = 0f;

            // Acelerometro
            Vector3 accel = SensorsManager.instance.GetAccel();

            if(accel.x >= ACCEL_NEC_EXTRA_SPD || accel.y >= ACCEL_NEC_EXTRA_SPD || accel.z >= ACCEL_NEC_EXTRA_SPD)
            {
                extraSpeed = EXTRA_SPD_ACCEL;
            }

            // Brújula
            if(SensorsManager.instance.GetHeading() > 350 || SensorsManager.instance.GetHeading() < 10) // Mirando al norte
            {
                extraSpeed += EXTRA_SPD_HDN_NORTH;
            }
            else if(SensorsManager.instance.GetHeading() > 170 && SensorsManager.instance.GetHeading() < 190) // Mirando al sur
            {
                extraSpeed -= DECRE_SPD_HDN_SOUTH;
            }

            transform.Translate(Vector3.forward * (forwardSpeed + extraSpeed) * Time.deltaTime);
        }

        if (touching)
        {
            Vector2 currentTouchPos = touchPosition.action.ReadValue<Vector2>();
            float deltaX = currentTouchPos.x - lastTouchPos.x;

            float targetX = Mathf.Clamp(transform.position.x + deltaX * horizontalSpeed, -xLimit, xLimit);

            transform.DOMoveX(targetX, moveDuration).SetEase(Ease.OutQuad);

            lastTouchPos = currentTouchPos;
        }
    }

    public void SetMovement(bool continueMoving)
    {
        moving = continueMoving;
    }

    public void SetTouching(bool detTouching)
    {
        touching = detTouching;
    }

    void OnTouchStart(InputAction.CallbackContext ctx)
    {
        touching = true;
        lastTouchPos = touchPosition.action.ReadValue<Vector2>();
    }

    void OnTouchEnd(InputAction.CallbackContext ctx)
    {
        touching = false;
    }
}
