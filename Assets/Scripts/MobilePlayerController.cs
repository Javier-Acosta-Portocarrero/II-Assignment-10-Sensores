using UnityEngine;
using UnityEngine.InputSystem;

public class MobilePlayerController : MonoBehaviour
{
    public Animator animator;

    public float movementSpeed = 5f;
    public float deadZone = 0.1f;

    public float rotationSpeed = 5f;
    public float headingOffset = 0f;

    public float minLatitude;
    public float maxLatitude;
    public float minLongitude;
    public float maxLongitude;

    public float deathTime = 5f;

    public float jumpThreshold = 0.5f;
    public float jumpCooldown = 1f;

    private float outsideTimer;
    private float previousY;
    private float nextJumpTime;

    private bool gpsReady;
    private bool isDead;
    private bool hasPreviousAcceleration;

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        Screen.orientation = ScreenOrientation.LandscapeLeft;

        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }

        Input.compass.enabled = true;
        Input.location.Start(1f, 1f);
    }

    void Update()
    {
        UpdateGPS();

        // Esperar a que el GPS proporcione una posición.
        if (!gpsReady)
        {
            SetMovementAnimation(0f, 0f);
            return;
        }

        if (!IsInsideRange())
        {
            HandleOutsideRange();
            return;
        }

        HandleInsideRange();

        if (isDead)
        {
            return;
        }

        UpdateCompass();
        UpdateMovement();
        UpdateActions();
    }

    void UpdateCompass()
    {
        if (!Input.compass.enabled)
        {
            return;
        }

        float heading = Input.compass.trueHeading;
        float targetAngle = headingOffset - heading;

        Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void UpdateMovement()
    {
        if (Accelerometer.current == null)
        {
            SetMovementAnimation(0f, 0f);
            return;
        }

        Vector3 acceleration = Accelerometer.current.acceleration.ReadValue();

        float moveX = acceleration.x;
        float moveZ = -acceleration.z;

        // Aplicar zona muerta.
        if (Mathf.Abs(moveX) < deadZone)
        {
            moveX = 0f;
        }

        if (Mathf.Abs(moveZ) < deadZone)
        {
            moveZ = 0f;
        }

        // Limitar el movimiento diagonal.
        Vector3 movement = new Vector3(moveX, 0f, moveZ);
        movement = Vector3.ClampMagnitude(movement, 1f);

        // Mover respecto a la orientación del personaje.
        Vector3 direction = transform.right * movement.x + transform.forward * movement.z;
        transform.position += direction * movementSpeed * Time.deltaTime;

        SetMovementAnimation(movement.x, movement.z);
    }

    void SetMovementAnimation(float moveX, float moveZ)
    {
        animator.SetFloat("InputX", moveX);
        animator.SetFloat("InputY", moveZ);
    }

    void UpdateGPS()
    {
        gpsReady =
            Input.location.status == LocationServiceStatus.Running &&
            Input.location.lastData.timestamp > 0;
    }

    bool IsInsideRange()
    {
        LocationInfo location = Input.location.lastData;

        float latitude = location.latitude;
        float longitude = location.longitude;

        return latitude >= minLatitude &&
               latitude <= maxLatitude &&
               longitude >= minLongitude &&
               longitude <= maxLongitude;
    }

    void HandleOutsideRange()
    {
        // Detener al personaje.
        SetMovementAnimation(0f, 0f);

        outsideTimer += Time.deltaTime;

        if (outsideTimer >= deathTime && !isDead)
        {
            isDead = true;

            animator.ResetTrigger("Attack");
            animator.ResetTrigger("Jump");
        }
    }

    void HandleInsideRange()
    {
        outsideTimer = 0f;

        // Recuperar al personaje si estaba muerto.
        if (isDead)
        {
            isDead = false;

            animator.ResetTrigger("Attack");
            animator.ResetTrigger("Jump");

            SetMovementAnimation(0f, 0f);

            animator.Play("RFA_Movement", 0, 0f);
        }
    }

    void UpdateActions()
    {
        UpdateAttack();
        UpdateJump();
    }

    void UpdateAttack()
    {
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            animator.SetTrigger("Attack");
        }
    }

    void UpdateJump()
    {
        if (Accelerometer.current == null)
        {
            return;
        }

        float accelerationY = Accelerometer.current.acceleration.ReadValue().y;

        if (hasPreviousAcceleration)
        {
            float accelerationChange = accelerationY - previousY;

            if (accelerationChange > jumpThreshold &&
                Time.time >= nextJumpTime)
            {
                animator.SetTrigger("Jump");

                nextJumpTime = Time.time + jumpCooldown;
            }
        }

        previousY = accelerationY;
        hasPreviousAcceleration = true;
    }

    void OnDestroy()
    {
        Input.compass.enabled = false;

        if (Input.location.status == LocationServiceStatus.Running)
        {
            Input.location.Stop();
        }
    }
}