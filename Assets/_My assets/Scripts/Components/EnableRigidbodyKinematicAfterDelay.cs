using System.Collections;
using UnityEngine;

public class EnableRigidbodyKinematicAfterDelay : MonoBehaviour
{
    [SerializeField] private float delayInSeconds = 7f; // Time to wait before enabling isKinematic (adjustable in Inspector)
    private Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component not found on this GameObject!", this);
            return;
        }

        // Start the coroutine to enable isKinematic after a delay
        StartCoroutine(EnableKinematicAfterDelay());
    }

    private IEnumerator EnableKinematicAfterDelay()
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delayInSeconds);

        // Enable isKinematic on the Rigidbody
        if (rb != null)
        {
            rb.isKinematic = true;
            Debug.Log($"Rigidbody on {gameObject.name} set to isKinematic = true after {delayInSeconds} seconds.");
        }
    }
}
