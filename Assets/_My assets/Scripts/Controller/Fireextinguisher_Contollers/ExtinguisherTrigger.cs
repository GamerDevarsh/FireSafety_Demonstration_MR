using Oculus.Interaction.HandGrab;
using UnityEngine;

public class ExtinguisherTrigger : MonoBehaviour, IHandGrabUseDelegate
{
    [SerializeField] private HandGrabUseInteractable grabUseInteractableRight; // Right hand
    [SerializeField] private HandGrabUseInteractable grabUseInteractableLeft;  // Left hand
    [SerializeField] private Transform triggerTransform;
    [SerializeField] private Transform nozzleTransform;
    [SerializeField] private AnimationCurve triggerRotationCurve;
    [SerializeField] private SnapAxis axis = SnapAxis.X;
    [SerializeField][Range(0f, 1f)] private float releaseThreshold = 0.3f;
    [SerializeField][Range(0f, 1f)] private float fireThreshold = 0.9f;
    [SerializeField] private float triggerSpeed = 3f;
    [SerializeField] private AnimationCurve strengthCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private GameObject particleTriggerCollider;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip grabTriggerClip;

    private ExtinguisherComponent extinguisher;
    private bool wasFired = false;
    private float dampedUseStrength = 0;
    private float lastUseTime;
    bool canpressTrigger = false;
    private void Start()
    {
        extinguisher = GetComponentInParent<ExtinguisherComponent>();

        // Event subscriptions are handled by InteractableUnityEventWrapper in the Inspector
    }

    public void BeginUse() // Already public for Unity Events
    {
        if (grabTriggerClip)
            AudioManager.Instance.PlayOneShot("InteractionSounds", grabTriggerClip);
        if (extinguisher != null)
        {
            extinguisher.OnTriggerGrabbed();
        }

        if (particleTriggerCollider != null)
        {
            particleTriggerCollider.SetActive(true);
        }

        dampedUseStrength = 0f;
        lastUseTime = Time.realtimeSinceStartup;
    }

    public void EndUse() // Already public for Unity Events
    {
        if (grabTriggerClip)
            AudioManager.Instance.PlayOneShot("InteractionSounds", grabTriggerClip);
        if (extinguisher != null)
        {
            extinguisher.OnTriggerReleased();
        }

        if (particleTriggerCollider != null)
        {
            particleTriggerCollider.SetActive(false);
        }

        extinguisher.OnSprayEnd();
    }

    public float ComputeUseStrength(float strength)
    {

        if (canpressTrigger == false) strength = 0;
        float delta = Time.realtimeSinceStartup - lastUseTime;
        lastUseTime = Time.realtimeSinceStartup;
        if (strength > dampedUseStrength)
        {
            dampedUseStrength = Mathf.Lerp(dampedUseStrength, strength, triggerSpeed * delta);
        }
        else
        {
            dampedUseStrength = strength;
        }

        float progress = strengthCurve.Evaluate(dampedUseStrength);
        Debug.LogError(progress);
        UpdateTriggerProgress(progress);
        return progress;
    }

    private void UpdateTriggerProgress(float progress)
    {
        UpdateTriggerRotation(progress);

        Debug.LogError($"Trigger progress: {fireThreshold} wasfired: {wasFired}");


        if (progress >= fireThreshold && !wasFired)
        {
            wasFired = true;
            extinguisher.OnSprayStart();
        }
        else if (progress <= releaseThreshold)
        {
            wasFired = false;
            extinguisher.OnSprayEnd();
        }
    }

    private void UpdateTriggerRotation(float progress)
    {
        float value = triggerRotationCurve.Evaluate(progress);
        Vector3 angles = triggerTransform.localEulerAngles;
        if ((axis & SnapAxis.X) != 0) angles.x = value;
        if ((axis & SnapAxis.Y) != 0) angles.y = value;
        if ((axis & SnapAxis.Z) != 0) angles.z = value;
        triggerTransform.localEulerAngles = angles;
    }

    public void DisableGrabUse()
    {
        canpressTrigger = false;
        grabUseInteractableLeft.Disable();
        grabUseInteractableRight.Disable();
    }

    public void EnableGrabUse()
    {
        canpressTrigger = true;
        grabUseInteractableLeft.Enable();
        grabUseInteractableRight.Enable();
    }
}