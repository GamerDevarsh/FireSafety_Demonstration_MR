using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using System.Collections;
using UnityEngine;

public class ExtinguisherHose : MonoBehaviour
{
    [SerializeField] private HandGrabInteractable handGrabInteractableRight; // Right hand
    [SerializeField] private HandGrabInteractable handGrabInteractableLeft;  // Left hand
    private ExtinguisherComponent extinguisher;
    Coroutine resetCoroutine = null;

    private bool isHoseGrabbed = false;
    public bool IsHoseGrabbed => isHoseGrabbed;

    [SerializeField] private GameObject initialPosition;

    private Rigidbody rb;

    private void Awake()
    {


    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component not found on ExtinguisherHose!", this);
        }
        // Ensure initialPosition is assigned
        if (initialPosition == null)
        {
            Debug.LogError("InitialPosition reference not assigned in ExtinguisherHose!", this);
        }

        extinguisher = GetComponentInParent<ExtinguisherComponent>();

    }


    private void OnGrabStateChanged(InteractableStateChangeArgs args)
    {
        if (args.NewState == InteractableState.Select)
        {
            Debug.Log("Object grabbed");
            OnHoseGrabbed();
        }
        else if (args.PreviousState == InteractableState.Select && args.NewState != InteractableState.Select)
        {
            Debug.Log("Object released");
            OnHoseReleased();
        }
    }

    public void OnHoseGrabbed()
    {
        isHoseGrabbed = true;
        extinguisher.OnHoseGrabbed();
    }

    public void OnHoseReleased()
    {
        isHoseGrabbed = false;

        resetCoroutine = StartCoroutine(ResetHosePositionAndRotation());



        extinguisher.OnHoseReleased();
    }

    private IEnumerator ResetHosePositionAndRotation()
    {
        if (initialPosition != null && rb != null)
        {
            // Since the Rigidbody is kinematic, use MovePosition and MoveRotation to reset the hose
            rb.isKinematic = false; // Ensure the Rigidbody is kinematic before moving
            rb.MovePosition(initialPosition.transform.position);
            rb.MoveRotation(initialPosition.transform.rotation);
            yield return new WaitForSeconds(3.5f); // Wait for 0.5 seconds before resetting
            rb.isKinematic = true;
            yield return null;
        }
        else
        {
            Debug.LogWarning("InitialPosition or Rigidbody is null, cannot reset hose position and rotation.", this);
        }

    }
}
#region "OLD Code"
//public class ExtinguisherHose : MonoBehaviour
//{
//    [SerializeField] private HandGrabInteractable handGrabInteractableRight; // Right hand
//    [SerializeField] private HandGrabInteractable handGrabInteractableLeft;  // Left hand
//    private ExtinguisherComponent extinguisher;

//    private void Start()
//    {
//        //if (handGrabInteractable == null) handGrabInteractable = GetComponent<HandGrabInteractable>();
//        extinguisher = GetComponentInParent<ExtinguisherComponent>();
//        //handGrabInteractable.WhenSelecting += OnHoseGrabbed;
//        //handGrabInteractable.WhenUnselecting += OnHoseReleased;

//        //if (handGrabInteractableRight != null)
//        //{
//        //    handGrabInteractableRight.WhenStateChanged += OnGrabStateChanged;
//        //}
//    }


//    private void OnGrabStateChanged(InteractableStateChangeArgs args)
//    {
//        if (args.NewState == InteractableState.Select)
//        {
//            Debug.Log("Object grabbed");
//            OnHoseGrabbed();
//        }
//        else if (args.PreviousState == InteractableState.Select && args.NewState != InteractableState.Select)
//        {
//            Debug.Log("Object released");
//            OnHoseReleased();
//        }
//    }

//    public void OnHoseGrabbed()
//    {
//        extinguisher.OnHoseGrabbed();
//    }

//    public void OnHoseReleased()
//    {
//        extinguisher.OnHoseReleased();
//    }
//}
#endregion