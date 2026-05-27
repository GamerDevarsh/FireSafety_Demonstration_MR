using System;
using UnityEngine;


public class BucketSandProvider : MonoBehaviour
{
    public enum HandTag
    {
        LTouch,
        RTouch,
        LHand,
        RHand
    }

    void OnTriggerStay(Collider other)
    {
        OVRInput.Controller controller = DetermineHandController(other, out InputTrackingManager.InputType inputType);
        if (controller == OVRInput.Controller.None)
        {
            Debug.Log($"No controller found for collider: {other.gameObject.name}");
            return;
        }

        IHandInput handInput = InputTrackingManager.Instance.GetHandInput(controller);
        if (handInput != null && handInput.IsGrabbing())
        {
            Debug.Log($"Hand detected in sand zone: {controller}. IsGrabbing: {handInput.IsGrabbing()} InputType: {inputType}");
            SandThrowManager.Instance.TryGrabSandForHand(handInput, inputType);
        }
    }

    private OVRInput.Controller DetermineHandController(Collider other, out InputTrackingManager.InputType inputType)
    {
        inputType = InputTrackingManager.InputType.None;
        Transform current = other.transform;

        Debug.LogError("Checking hand controller for: " + current.tag);
        while (current != null)
        {
            if (Enum.TryParse<HandTag>(current.tag, out HandTag handTag))
            {
                switch (handTag)
                {
                    case HandTag.LTouch:
                        inputType = InputTrackingManager.InputType.Controller;
                        return OVRInput.Controller.LTouch;
                    case HandTag.RTouch:
                        inputType = InputTrackingManager.InputType.Controller;
                        return OVRInput.Controller.RTouch;
                    case HandTag.LHand:
                        inputType = InputTrackingManager.InputType.HandTracking;
                        return OVRInput.Controller.LHand;
                    case HandTag.RHand:
                        inputType = InputTrackingManager.InputType.HandTracking;
                        return OVRInput.Controller.RHand;
                }
            }
            current = current.parent;
        }
        return OVRInput.Controller.None;
    }
}





///OLD CODE WITH CONTROLLER ONLY
//{
//    void OnTriggerStay(Collider other)
//    {
//        // Determine which hand this collider belongs to
//        OVRInput.Controller controller = DetermineHandController(other);
//        if (controller == OVRInput.Controller.None)
//        {
//            Debug.Log($"No controller found for collider: {other.gameObject.name}");
//            return;
//        }

//        IHandInput handInput = InputTrackingManager.Instance.GetHandInput(controller);
//        if (handInput != null && handInput.IsGrabbing())
//        {
//            Debug.Log($"Hand detected in sand zone: {controller}. IsGrabbing: {handInput.IsGrabbing()}");
//            SandThrowManager.Instance.TryGrabSandForHand(handInput);
//        }
//    }

//    private OVRInput.Controller DetermineHandController(Collider other)
//    {
//        Transform current = other.transform;

//        Debug.LogError("Checking hand controller for: " + current.tag);
//        while (current != null)
//        {
//            if (Enum.TryParse<HandTag>(current.tag, out HandTag handTag))
//            {
//                switch (handTag)
//                {
//                    case HandTag.LTouch:
//                        return OVRInput.Controller.LTouch;
//                    case HandTag.RTouch:
//                        return OVRInput.Controller.RTouch;
//                    case HandTag.LHand:
//                        return OVRInput.Controller.LHand;
//                    case HandTag.RHand:
//                        return OVRInput.Controller.RHand;
//                }
//            }
//        }
//        return OVRInput.Controller.None;
//    }

//    public enum HandTag
//    {
//        LTouch,
//        RTouch,
//        LHand,
//        RHand
//    }
//}








//{
//    void OnTriggerStay(Collider other)
//    {
//        IHandInput handInput = other.GetComponentInParent<IHandInput>();
//        if (handInput != null && handInput.IsGrabbing())
//        {
//            SandThrowManager.Instance.TryGrabSandForHand(handInput);
//        }
//    }
//}





//public class BucketSandProvider : MonoBehaviour
//{
//    void OnTriggerStay(Collider other)
//    {
//        Debug.LogError(other.gameObject.name + "          " + other.gameObject.transform.parent.name);
//        IHandInput handInput = other.GetComponentInParent<IHandInput>();
//        if (handInput != null)
//        {
//            SandThrowManager.Instance.TryGrabSandForHand(handInput);
//        }
//    }
//}
