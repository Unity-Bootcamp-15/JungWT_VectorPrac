using UnityEngine;
using UnityEngine.InputSystem;

public class Chopper : MonoBehaviour
{
    public GameObject propeller;
    public GameObject tailPropeller;

    public float maxPower = 20f;
    public float powerIncreaseRate = 10f;
    public float powerDecreaseRate = 5f;

    float currentPower;
    bool isEngineOn;
    bool isMoveable;
    Vector2 moveInput;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        //debug drawLine foward direction
        Debug.DrawLine(transform.position, transform.position + transform.forward * 5f, Color.green);

        UpdatePower();
        RotatePropellers();
    }

    private void FixedUpdate()
    {
        if (!isMoveable)
        {
            rb.AddForce(Vector3.down, ForceMode.Acceleration);
            return;
        }

        //moveInput up down = move up and down, left right = rotate left right
        Vector3 moveDirection = transform.up * moveInput.y * currentPower * 0.1f;
        rb.AddForce(moveDirection, ForceMode.Acceleration);

        Vector3 rotationDirection = Vector3.up * moveInput.x * currentPower * 0.1f;
        rb.AddTorque(rotationDirection, ForceMode.Acceleration);
    }

    private void UpdatePower()
    {
        if (isEngineOn)
            IncreasePower();
        else
            DecreasePower();
    }

    private void IncreasePower()
    {
        currentPower += Time.deltaTime * powerIncreaseRate;

        if (currentPower >= maxPower)
        {
            currentPower = maxPower;
            isMoveable = true;
        }
    }

    private void DecreasePower()
    {
        if (currentPower > 0f)
        {
            currentPower -= Time.deltaTime * powerDecreaseRate;
            currentPower = Mathf.Max(currentPower, 0f);
            isMoveable = false;
        }
    }

    private void RotatePropellers()
    {
        propeller.transform.Rotate(Vector3.up, currentPower);
        tailPropeller.transform.Rotate(Vector3.left, currentPower);
    }

    public void OnEngine()
    {
        isEngineOn = !isEngineOn;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}