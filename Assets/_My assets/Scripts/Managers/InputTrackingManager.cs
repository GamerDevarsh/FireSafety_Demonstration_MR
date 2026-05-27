using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class InputTrackingManager : MonoBehaviour
{
    public static InputTrackingManager Instance { get; private set; }

    // Controller input fields
    [SerializeField] private InputActionReference gripActionReferenceLeft;
    [SerializeField] private InputActionReference gripActionReferenceRight;
    [SerializeField] private float throwVelocityThreshold = 1f;

    // Hand tracking input fields
    [SerializeField] private OVRHand leftHand;
    [SerializeField] private OVRHand rightHand;
    [SerializeField] private float palmOpenThreshold = 0.8f;
    [SerializeField] private float checkInterval = 0.1f;

    private HandInput leftHandInput;
    private HandInput rightHandInput;

    public enum InputType
    {
        None,
        Controller,
        HandTracking
    }

    private class HandInput : IHandInput
    {
        private OVRInput.Controller controller;
        private OVRHand hand;
        private Vector3 lastHandPosition;
        private float checkInterval;
        private float throwVelocityThreshold;
        private float palmOpenThreshold;
        private bool isThrowing = false;
        private bool wasPalmOpen = false;
        private bool isGrabbingController = false; // Controller grabbing state
        private bool isGrabbingHandTracking = false; // Hand tracking grabbing state
        private Coroutine monitorCoroutine;
        private InputType lastGrabbingInput = InputType.None; // Track which input last triggered a grab

        public event System.Action OnStartThrowing;
        public event System.Action OnStopThrowing;
        public event System.Action OnStartGrabbing;
        public event System.Action OnStopGrabbing;

        public HandInput(OVRInput.Controller controller, OVRHand hand, float throwVelocityThreshold, float palmOpenThreshold, float checkInterval)
        {
            this.controller = controller;
            this.hand = hand;
            this.throwVelocityThreshold = throwVelocityThreshold;
            this.palmOpenThreshold = palmOpenThreshold;
            this.checkInterval = checkInterval;
            this.lastHandPosition = hand != null ? hand.transform.position : Vector3.zero;
        }

        public void StartMonitoring(MonoBehaviour monoBehaviour)
        {
            if (hand != null && monitorCoroutine == null)
            {
                monitorCoroutine = monoBehaviour.StartCoroutine(MonitorHandState());
            }
        }

        public void StopMonitoring(MonoBehaviour monoBehaviour)
        {
            if (monitorCoroutine != null)
            {
                monoBehaviour.StopCoroutine(monitorCoroutine);
                monitorCoroutine = null;
            }
        }

        public void SetGrabbing(bool grabbing)
        {
            // Handle controller input
            if (grabbing && !isGrabbingController)
            {
                isGrabbingController = true;
                lastGrabbingInput = InputType.Controller;
                OnStartGrabbing?.Invoke();
                Debug.Log($"---> Grip Pressed for {controller}");
            }
            else if (!grabbing && isGrabbingController)
            {
                isGrabbingController = false;
                OnStopGrabbing?.Invoke();

                Vector3 controllerVelocity = GetVelocity(InputType.Controller);
                if (controllerVelocity.magnitude > throwVelocityThreshold)
                {
                    Debug.Log($"---> Grip Released for {controller}: " + controllerVelocity.magnitude);
                    isThrowing = true;
                    OnStartThrowing?.Invoke();
                    isThrowing = false;
                }
            }
        }

        private IEnumerator MonitorHandState()
        {
            while (true)
            {
                bool palmOpen = IsPalmOpen();
                float handVelocity = GetVelocity(InputType.HandTracking).magnitude;

                bool newIsGrabbing = !palmOpen;
                if (newIsGrabbing != isGrabbingHandTracking)
                {
                    isGrabbingHandTracking = newIsGrabbing;
                    if (isGrabbingHandTracking)
                    {
                        lastGrabbingInput = InputType.HandTracking;
                        OnStartGrabbing?.Invoke();
                        Debug.Log($"---> Hand Tracking Grab Started for {hand.name}");
                    }
                    else
                    {
                        OnStopGrabbing?.Invoke();
                        Debug.Log($"---> Hand Tracking Grab Ended for {hand.name}");

                        if (handVelocity > throwVelocityThreshold)
                        {
                            Debug.Log($"---> Hand Tracking Throw for {hand.name}: Velocity {handVelocity}");
                            isThrowing = true;
                            OnStartThrowing?.Invoke();
                            isThrowing = false;
                        }
                    }
                }

                wasPalmOpen = palmOpen;
                lastHandPosition = hand.transform.position;
                yield return new WaitForSeconds(checkInterval);
            }
        }

        private bool IsPalmOpen()
        {
            if (hand == null) return false;

            float thumbConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Thumb) ? 0f : 1f;
            float indexConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Index) ? 0f : 1f;
            float middleConfidence = hand.GetFingerIsPinching(OVRHand.HandFinger.Middle) ? 0f : 1f;
            float openConfidence = (thumbConfidence + indexConfidence + middleConfidence) / 3f;
            Debug.Log($"Hand {hand.name} - Thumb: {thumbConfidence}, Index: {indexConfidence}, Middle: {middleConfidence}, Open Confidence: {openConfidence}");
            return openConfidence >= palmOpenThreshold;
        }

        public bool IsGrabbing() => isGrabbingController || isGrabbingHandTracking;
        public bool IsThrowing() => isThrowing;

        public InputType GetLastGrabbingInput() => lastGrabbingInput;

        //public Vector3 GetVelocity()
        //{
        //    // Default to controller velocity if available, otherwise hand tracking velocity
        //    if (OVRInput.IsControllerConnected(controller))
        //    {
        //        return OVRInput.GetLocalControllerVelocity(controller);
        //    }
        //    if (hand != null && hand.IsTracked)
        //    {
        //        Vector3 velocity = (hand.transform.position - lastHandPosition) / checkInterval;
        //        return velocity;
        //    }
        //    return Vector3.zero;
        //}

        public Vector3 GetVelocity()
        {
            throw new System.NotImplementedException();
        }

        public Vector3 GetVelocity(InputType inputType)
        {
            if (inputType == InputType.Controller)
            {
                return OVRInput.GetLocalControllerVelocity(controller);
            }
            if (inputType == InputType.HandTracking && hand != null && hand.IsTracked)
            {
                Vector3 velocity = (hand.transform.position - lastHandPosition) / checkInterval;
                return velocity;
            }
            return Vector3.zero;
        }


    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        leftHandInput = new HandInput(OVRInput.Controller.LTouch, leftHand, throwVelocityThreshold, palmOpenThreshold, checkInterval);
        rightHandInput = new HandInput(OVRInput.Controller.RTouch, rightHand, throwVelocityThreshold, palmOpenThreshold, checkInterval);
    }

    void OnEnable()
    {
        if (gripActionReferenceLeft != null)
        {
            InputAction gripActionLeft = gripActionReferenceLeft.action;
            gripActionLeft.performed += ctx => leftHandInput.SetGrabbing(true);
            gripActionLeft.canceled += ctx => leftHandInput.SetGrabbing(false);
            gripActionLeft.Enable();
        }

        if (gripActionReferenceRight != null)
        {
            InputAction gripActionRight = gripActionReferenceRight.action;
            gripActionRight.performed += ctx => rightHandInput.SetGrabbing(true);
            gripActionRight.canceled += ctx => rightHandInput.SetGrabbing(false);
            gripActionRight.Enable();
        }

        leftHandInput.StartMonitoring(this);
        rightHandInput.StartMonitoring(this);
    }

    void OnDisable()
    {
        if (gripActionReferenceLeft != null)
        {
            InputAction gripActionLeft = gripActionReferenceLeft.action;
            gripActionLeft.performed -= ctx => leftHandInput.SetGrabbing(true);
            gripActionLeft.canceled -= ctx => leftHandInput.SetGrabbing(false);
            gripActionLeft.Disable();
        }

        if (gripActionReferenceRight != null)
        {
            InputAction gripActionRight = gripActionReferenceRight.action;
            gripActionRight.performed -= ctx => rightHandInput.SetGrabbing(true);
            gripActionRight.canceled -= ctx => rightHandInput.SetGrabbing(false);
            gripActionRight.Disable();
        }

        leftHandInput.StopMonitoring(this);
        rightHandInput.StopMonitoring(this);
    }

    public IHandInput GetHandInput(OVRInput.Controller controller)
    {
        if (controller == OVRInput.Controller.LTouch || controller == OVRInput.Controller.LHand)
        {
            return leftHandInput;
        }
        if (controller == OVRInput.Controller.RTouch || controller == OVRInput.Controller.RHand)
        {
            return rightHandInput;
        }
        Debug.LogError($"Unsupported controller type: {controller}");
        return null;
    }
}



//OLD ONLY HAND IMPLEMENTATION
//{
//    public static InputTrackingManager Instance { get; private set; }

//    [SerializeField] private InputActionReference gripActionReferenceLeft; // Grip action for left hand
//    [SerializeField] private InputActionReference gripActionReferenceRight; // Grip action for right hand
//    [SerializeField] private float throwVelocityThreshold = 1f;

//    private HandInput leftHandInput;
//    private HandInput rightHandInput;

//    private class HandInput : IHandInput
//    {
//        private OVRInput.Controller controller;
//        private bool isThrowing = false;
//        private bool isGrabbing = false;

//        public event System.Action OnStartThrowing;
//        public event System.Action OnStopThrowing;
//        public event System.Action OnStartGrabbing;
//        public event System.Action OnStopGrabbing;

//        public HandInput(OVRInput.Controller controller)
//        {
//            this.controller = controller;
//        }

//        public void SetGrabbing(bool grabbing)
//        {
//            if (grabbing && !isGrabbing)
//            {
//                isGrabbing = true;
//                OnStartGrabbing?.Invoke();
//                Debug.Log($"---> Grip Pressed for {controller}");
//            }
//            else if (!grabbing && isGrabbing)
//            {
//                isGrabbing = false;
//                OnStopGrabbing?.Invoke();

//                Vector3 controllerVelocity = OVRInput.GetLocalControllerVelocity(controller);
//                if (controllerVelocity.magnitude > InputTrackingManager.Instance.throwVelocityThreshold)
//                {
//                    Debug.Log($"---> Grip Released for {controller}: " + controllerVelocity.magnitude);
//                    isThrowing = true;
//                    OnStartThrowing?.Invoke();
//                    isThrowing = false;
//                }
//            }
//        }

//        public bool IsGrabbing() => isGrabbing;
//        public bool IsThrowing() => isThrowing;
//        public Vector3 GetVelocity() => OVRInput.GetLocalControllerVelocity(controller);
//    }

//    void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        //else
//        //{
//        //    Destroy(gameObject);
//        //}

//        leftHandInput = new HandInput(OVRInput.Controller.LTouch);
//        rightHandInput = new HandInput(OVRInput.Controller.RTouch);
//    }

//    void OnEnable()
//    {
//        if (gripActionReferenceLeft != null)
//        {
//            InputAction gripActionLeft = gripActionReferenceLeft.action;
//            gripActionLeft.performed += ctx => leftHandInput.SetGrabbing(true);
//            gripActionLeft.canceled += ctx => leftHandInput.SetGrabbing(false);
//            gripActionLeft.Enable();
//        }

//        if (gripActionReferenceRight != null)
//        {
//            InputAction gripActionRight = gripActionReferenceRight.action;
//            gripActionRight.performed += ctx => rightHandInput.SetGrabbing(true);
//            gripActionRight.canceled += ctx => rightHandInput.SetGrabbing(false);
//            gripActionRight.Enable();
//        }
//    }

//    void OnDisable()
//    {
//        if (gripActionReferenceLeft != null)
//        {
//            InputAction gripActionLeft = gripActionReferenceLeft.action;
//            gripActionLeft.performed -= ctx => leftHandInput.SetGrabbing(true);
//            gripActionLeft.canceled -= ctx => leftHandInput.SetGrabbing(false);
//            gripActionLeft.Disable();
//        }

//        if (gripActionReferenceRight != null)
//        {
//            InputAction gripActionRight = gripActionReferenceRight.action;
//            gripActionRight.performed -= ctx => rightHandInput.SetGrabbing(true);
//            gripActionRight.canceled -= ctx => rightHandInput.SetGrabbing(false);
//            gripActionRight.Disable();
//        }
//    }

//    public IHandInput GetHandInput(OVRInput.Controller controller)
//    {
//        return controller == OVRInput.Controller.LTouch ? leftHandInput : rightHandInput;
//    }
//}



















//{
//    public enum HandType { Left, Right }
//    [SerializeField] private HandType handType;
//    [SerializeField] private float throwVelocityThreshold = 1f;
//    [SerializeField] private InputActionReference gripActionReference;

//    private OVRInput.Controller controller;
//    private InputAction gripAction;
//    private bool isThrowing = false;
//    private bool isGrabbing = false;

//    public event System.Action OnStartThrowing;
//    public event System.Action OnStopThrowing;
//    public event System.Action OnStartGrabbing;
//    public event System.Action OnStopGrabbing;

//    void Start()
//    {
//        controller = handType == HandType.Left ? OVRInput.Controller.LTouch : OVRInput.Controller.RTouch;
//    }

//    void OnEnable()
//    {
//        gripAction = gripActionReference.action;
//        gripAction.performed += ctx => OnGripPressed();
//        gripAction.canceled += ctx => OnGripReleased();
//        gripAction.Enable();
//    }

//    void OnDisable()
//    {
//        gripAction.performed -= ctx => OnGripPressed();
//        gripAction.canceled -= ctx => OnGripReleased();
//        gripAction.Disable();
//    }

//    private void OnGripPressed()
//    {
//        Debug.Log("---> Grip Pressed");
//        if (!isGrabbing)
//        {
//            isGrabbing = true;
//            OnStartGrabbing?.Invoke();
//        }
//    }

//    private void OnGripReleased()
//    {
//        if (isGrabbing)
//        {
//            isGrabbing = false;
//            OnStopGrabbing?.Invoke();
//        }

//        Vector3 controllerVelocity = OVRInput.GetLocalControllerVelocity(controller);

//        if (controllerVelocity.magnitude > throwVelocityThreshold)
//        {
//            Debug.Log("---> Grip Released: " + controllerVelocity.magnitude);

//            isThrowing = true;
//            OnStartThrowing?.Invoke();
//            isThrowing = false; // Reset immediately after triggering the throw
//        }
//    }

//    public bool IsGrabbing()
//    {
//        return isGrabbing;
//    }

//    public bool IsThrowing()
//    {
//        return isThrowing;
//    }

//    public Vector3 GetVelocity()
//    {
//        return OVRInput.GetLocalControllerVelocity(controller);
//    }
//}










//public class ControllerInput : MonoBehaviour, IHandInput
//{
//    public enum HandType { Left, Right }
//    [SerializeField]
//    private HandType handType;

//    [SerializeField]
//    private float throwVelocityThreshold = 1f;

//    private OVRInput.Controller controller;
//    private bool wasGripPressed = false;

//    void Start()
//    {
//        controller = handType == HandType.Left ? OVRInput.Controller.LTouch : OVRInput.Controller.RTouch;
//    }

//    void Update()
//    {
//        wasGripPressed = OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, controller);
//    }

//    public bool IsGrabbing()
//    {
//        return OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, controller);
//    }

//    public bool IsThrowing()
//    {
//        bool isGripPressed = OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, controller);
//        bool gripReleased = wasGripPressed && !isGripPressed;
//        Vector3 controllerVelocity = OVRInput.GetLocalControllerVelocity(controller);
//        return gripReleased || controllerVelocity.magnitude > throwVelocityThreshold;
//    }

//    public Vector3 GetVelocity()
//    {
//        return OVRInput.GetLocalControllerVelocity(controller);
//    }
//}


