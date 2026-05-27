using System.Collections;
using UnityEngine;



public class HandTrackingInput : MonoBehaviour, IHandInput
{
    [SerializeField] private OVRHand hand;
    [SerializeField] private float palmOpenThreshold = 0.8f;
    [SerializeField] private float throwVelocityThreshold = 1f;
    [SerializeField] private float checkInterval = 0.1f;

    private Vector3 lastHandPosition;
    private bool isThrowing = false;
    private bool wasPalmOpen = false;
    private bool isGrabbing = false;

    public event System.Action OnStartThrowing;
    public event System.Action OnStopThrowing;
    public event System.Action OnStartGrabbing;
    public event System.Action OnStopGrabbing;

    void Start()
    {
        lastHandPosition = hand.transform.position;
        StartCoroutine(MonitorHandState());
    }

    private IEnumerator MonitorHandState()
    {
        while (true)
        {
            bool palmOpen = IsPalmOpen();
            float handVelocity = GetVelocity().magnitude;

            #region "HANDLE GRABBING STATE"
            bool newIsGrabbing = !palmOpen;
            if (newIsGrabbing != isGrabbing)
            {
                isGrabbing = newIsGrabbing;
                if (isGrabbing)
                {
                    OnStartGrabbing?.Invoke();
                }
                else
                {
                    OnStopGrabbing?.Invoke();
                }
            }
            #endregion

            #region "HANDLE THROWING STATE"
            bool shouldThrow = palmOpen && handVelocity > throwVelocityThreshold;
            if (shouldThrow && !isThrowing)
            {
                isThrowing = true;
                OnStartThrowing?.Invoke();
                isThrowing = false; // Reset immediately after triggering the throw
            }
            #endregion

            wasPalmOpen = palmOpen;
            lastHandPosition = hand.transform.position;
            yield return new WaitForSeconds(checkInterval);
        }
    }

    public bool IsGrabbing()
    {
        return isGrabbing;
    }

    public bool IsThrowing()
    {
        return isThrowing;
    }

    public Vector3 GetVelocity()
    {
        Vector3 velocity = (hand.transform.position - lastHandPosition) / checkInterval;
        return velocity;
    }

    private bool IsPalmOpen()
    {
        float thumbConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Thumb) ? 0f : 1f;
        float indexConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Index) ? 0f : 1f;
        float middleConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Middle) ? 0f : 1f;
        float openConfidence = (thumbConfidence + indexConfidence + middleConfidence) / 3f;
        Debug.LogError($"Thumb: {thumbConfidence}, Index: {indexConfidence}, Middle: {middleConfidence}, Open Confidence: {openConfidence}");
        return openConfidence >= palmOpenThreshold;
    }
}







//public class HandTrackingInput : MonoBehaviour, IHandInput
//{
//    [SerializeField]
//    private OVRHand hand;

//    [SerializeField]
//    private float palmOpenThreshold = 0.8f;

//    [SerializeField]
//    private float throwVelocityThreshold = 1f;

//    private Vector3 lastHandPosition;

//    void Start()
//    {
//        lastHandPosition = hand.transform.position;
//    }

//    void Update()
//    {
//        lastHandPosition = hand.transform.position;
//    }

//    public bool IsGrabbing()
//    {
//        return !IsPalmOpen();
//    }

//    public bool IsThrowing()
//    {
//        bool isPalmOpen = IsPalmOpen();
//        float handVelocity = GetVelocity().magnitude;
//        return isPalmOpen || handVelocity > throwVelocityThreshold;
//    }

//    public Vector3 GetVelocity()
//    {
//        Vector3 velocity = (hand.transform.position - lastHandPosition) / Time.deltaTime;
//        return velocity;
//    }

//    private bool IsPalmOpen()
//    {
//        float thumbConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Thumb) ? 0f : 1f;
//        float indexConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Index) ? 0f : 1f;
//        float middleConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Middle) ? 0f : 1f;
//        float openConfidence = (thumbConfidence + indexConfidence + middleConfidence) / 3f;
//        return openConfidence >= palmOpenThreshold;
//    }
//}
