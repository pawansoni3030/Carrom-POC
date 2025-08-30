using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class strikerController : MonoBehaviour
{
    [SerializeField]
    Slider StrikerSlider;

    [SerializeField]
    Transform Striker;  // The actual striker that will move

    [SerializeField]
    GameObject arrowObject;  // The arrow GameObject (sprite)

    [SerializeField]
    GameObject arrowLineObject;  // The arrowLine GameObject (sprite)

    [SerializeField]
    Rigidbody2D strikerRigidbody;  // Reference to the Rigidbody2D of the striker

    bool StrikerForce;
    Vector3 initialPosition;

    // Force multiplier for controlling the strength of the striker hit
    [SerializeField]
    float forceMultiplier = 10f;
    
    // Min and Max Force
    [SerializeField]
    float minForce = 5f;
    [SerializeField]
    float maxForce = 20f;

    // The speed at which the striker returns to its original position
    [SerializeField]
    float returnSpeed = 2f;

    void Start()
    {
        StrikerSlider.onValueChanged.AddListener(StrikerXPosition);
        initialPosition = Striker.position;  // Store the initial position of the striker
        arrowObject.SetActive(false);
        arrowLineObject.SetActive(false);
    }

    private void Update()
    {
        // Check for mouse or touch input
        if ((Mouse.current != null && Mouse.current.leftButton.isPressed) || 
            (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed))
        {
            Vector3 inputPosition = Vector3.zero;

            // Handle mouse input
            if (Mouse.current.leftButton.isPressed)
            {
                inputPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            }
            // Handle touch input
            else if (Touchscreen.current.primaryTouch.press.isPressed)
            {
                inputPosition = Camera.main.ScreenToWorldPoint(Touchscreen.current.primaryTouch.position.ReadValue());
            }

            // Perform raycast to detect what is under the mouse/touch point
            RaycastHit2D hit = Physics2D.Raycast(inputPosition, Vector3.forward);

            // If something is hit, log the name of the object
            if (hit.collider != null)
            {
                if(hit.transform.name == "striker")
                {
                    StrikerForce = true;
                }

                // Calculate the direction from the striker to the hit point
                if (StrikerForce)
                {
                    // Ensure arrow alignment with the line
                    Vector2 direction = (hit.point - (Vector2)Striker.position).normalized;

                    // Rotate the arrow to point towards the target
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    arrowObject.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

                    // Show the arrow
                    arrowObject.SetActive(true);

                    // Update the arrow line (scale it to match the distance)
                    float scaleValue = Vector2.Distance(Striker.position, hit.point);
                    arrowLineObject.transform.localScale = new Vector3(scaleValue, 1f, 1f);

                    // Position the arrow line at the striker's position and rotate it towards the target
                    arrowLineObject.transform.position = (Vector2)Striker.position + direction * (scaleValue / 2);
                    arrowLineObject.transform.up = direction.normalized;

                    // Show the arrow line
                    arrowLineObject.SetActive(true);
                }

                // Apply force to the striker Rigidbody in the calculated direction
                if (StrikerForce)
                {
                    // Calculate force magnitude based on the slider input and clamp it within min/max range
                    float scaleValue = Mathf.Clamp(Vector2.Distance(Striker.position, hit.point), minForce, maxForce);
                    Vector2 direction = Vector2.up;  // Ensure force is applied upwards only
                    Debug.Log("Applying force: " + direction * scaleValue * forceMultiplier);

                    // Apply the force in the upward direction
                    strikerRigidbody.AddForce(direction * scaleValue * forceMultiplier, ForceMode2D.Impulse);

                    // Reset force after applying
                    StrikerForce = false;
                    arrowObject.SetActive(false);  // Hide the arrow
                    arrowLineObject.SetActive(false);  // Hide the arrow line

                    // Coroutine to return striker to its initial position after some time
                    StartCoroutine(ReturnToInitialPosition());
                }
            }
            else
            {
                Debug.Log("Raycast hit nothing.");
            }
        }
        else
        {
            Debug.Log("Nothing is tapped.");
        }
    }

    // Coroutine to return striker to initial position
    private IEnumerator ReturnToInitialPosition()
    {
        // Smoothly move the striker back to its initial position
        while (Vector3.Distance(Striker.position, initialPosition) > 0.1f)
        {
            // Move the striker towards the initial position smoothly
            Striker.position = Vector3.MoveTowards(Striker.position, initialPosition, returnSpeed * Time.deltaTime);
            yield return null;
        }

        // Ensure the striker is exactly at the initial position
        Striker.position = initialPosition;
        strikerRigidbody.linearVelocity = Vector2.zero;  // Stop any residual movement
    }

    public void StrikerXPosition(float Value)
    {
        transform.position = new Vector3(Value, -1.7031f, 0);
    }
}
