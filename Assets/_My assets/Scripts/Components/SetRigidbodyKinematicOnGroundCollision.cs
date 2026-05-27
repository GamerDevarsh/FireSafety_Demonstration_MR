using Oculus.Interaction;
using System.Collections;
using UnityEngine;

public class SetRigidbodyKinematicOnGroundCollision : MonoBehaviour
{
    [SerializeField] private string groundTag = "Ground"; // Tag to identify the ground (adjustable in Inspector)
    [SerializeField] private float timeToWait = 0f; // Time to wait before setting isKinematic (adjustable in Inspector)
    private Rigidbody rb;
    private bool hasCollidedWithGround = false; // Prevent multiple triggers

    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component not found on this GameObject!", this);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the Rigidbody exists and if we haven't already collided with the ground
        if (rb == null || hasCollidedWithGround)
            return;

        // Check if the collided object has the ground tag
        if (collision.gameObject.CompareTag(groundTag))
        {
            StartCoroutine(SetTokinameticAfterTime(collision)); // Start the coroutine to set isKinematic
        }
    }

    IEnumerator SetTokinameticAfterTime(Collision collisionObject)
    {
        yield return new WaitForSeconds(timeToWait); // Optional delay before setting isKinematic
        // Set Rigidbody to kinematic
        rb.isKinematic = true;
        hasCollidedWithGround = true; // Prevent further changes
        Debug.Log($"Rigidbody on {gameObject.name} set to isKinematic = true after colliding with {collisionObject.gameObject.name}.");

        yield return null; // Wait for the next frame
    }
}
