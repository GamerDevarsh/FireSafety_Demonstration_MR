using Oculus.Interaction.HandGrab;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtinguisherComponent : MonoBehaviour, IExtinguisher
{
    [SerializeField] private ExtinguisherTypeSO extinguisherTypeSO;
    [SerializeField] private ExtinguisherPin pin;
    [SerializeField] private GameObject ExtinguisherPinGameObject;
    [SerializeField] private ExtinguisherHose hose;
    [SerializeField] private ExtinguisherTrigger trigger;
    [SerializeField] private ParticleSystem sprayEffect;
    [SerializeField] private TutorialViewController tutorialViewController;

    [SerializeField] private Transform initialTransformReference;



    [SerializeField] private List<GameObject> objectsToDetachOnStart = new List<GameObject>();

    [Header("Hand Grab Interactables")]
    [SerializeField] private HandGrabInteractable triggerHandGrabInteractableRight; // Right hand
    [SerializeField] private HandGrabInteractable triggerHandGrabInteractableLeft;

    [SerializeField] private HandGrabInteractable pinHandGrabInteractableRight; // Right hand
    [SerializeField] private HandGrabInteractable pinHandGrabInteractableLeft;

    [SerializeField] private HandGrabInteractable hoseHandGrabInteractableRight; // Right hand
    [SerializeField] private HandGrabInteractable hoseHandGrabInteractableLeft;

    [Header("Sound Components")]
    [SerializeField] private AudioSource sprayAudioSource;




    private Rigidbody rb;
    private bool isPinRemoved = false;
    private bool isTriggerGrabbed = false;
    private bool isHoseGrabbed = false;
    private bool isTutorialUIVisible = false;
    private ScreenName currentScreen = ScreenName.WhenToUseCanvas;
    Coroutine BackToInitPositionCoroutine = null;

    public ExtinguisherType Type => extinguisherTypeSO.Type;



    public bool CanExtinguish(FireType fireType)
    {
        return System.Array.Exists(extinguisherTypeSO.EffectiveAgainst, type => type == fireType);
    }

    private void Start()
    {
        Debug.Log($"ExtinguisherComponent.Start on {gameObject.name}");

        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component not found on ExtinguisherHose!", this);
        }

        //TestCode
        Transform extinguisherManagerTransform = transform.parent;
        if (extinguisherManagerTransform == null)
        {
            Debug.LogError("ExtinguisherManager (parent) not found! Cannot detach reference objects.", this);
        }
        else
        {
            foreach (GameObject gobject in objectsToDetachOnStart)
            {
                Transform childTransform = gobject.transform;
                if (childTransform != null)
                {
                    childTransform.SetParent(extinguisherManagerTransform, true); // Reparent to ExtinguisherManager, keeping world position
                    Debug.Log($"Detached and reparented {gobject} from {gameObject.name} to {extinguisherManagerTransform.name}");
                }

            }
        }


        //
        DisableHoseGrab();
        DisableTriggerGrab();

        //trigger.enabled = false;
        trigger.DisableGrabUse();
        if (tutorialViewController == null)
        {
            Debug.LogError($"TutorialViewController is not assigned in ExtinguisherComponent on {gameObject.name}", gameObject);
        }
        SetTutorialUIVisibility(true);



    }

    public void SetTutorialUIVisibility(bool isVisible)
    {
        if (isTutorialUIVisible == isVisible)
        {
            Debug.Log($"SetTutorialUIVisibility({isVisible}) skipped on {gameObject.name} - visibility already set");
            return;
        }
        Debug.Log($"SetTutorialUIVisibility({isVisible}) on {gameObject.name}");
        isTutorialUIVisible = isVisible;
        if (tutorialViewController == null) return;

        if (isTutorialUIVisible)
        {
            tutorialViewController.EnableScreen();
            if (!isPinRemoved)
            {
                currentScreen = ScreenName.WhenToUseCanvas;
                tutorialViewController.ChangeScreen(currentScreen);
            }
            else
            {
                currentScreen = ScreenName.PullPinCanvas;
                tutorialViewController.ChangeScreen(currentScreen);
            }
        }
        else
        {
            tutorialViewController.DisableScreen();
        }
    }

    public void OnWhenToUseDismissed()
    {
        if (tutorialViewController != null)
        {
            currentScreen = ScreenName.PullPinCanvas;
            tutorialViewController.ChangeScreen(currentScreen);
        }
    }

    public void OnPinRemoved()
    {
        if (isPinRemoved == false)
        {
            EnableTriggerGrab();
        }

        isPinRemoved = true;
        trigger.EnableGrabUse();
        if (tutorialViewController != null)
        {
            currentScreen = ScreenName.GrabTriggerCanvas;
            tutorialViewController.ChangeScreen(currentScreen);

            Invoke(nameof(HideTutorialUI), 1f);
        }
    }

    public void OnTriggerGrabbed()
    {

        if (isTriggerGrabbed == false)
        {
            EnableHoseGrab();
        }

        isTriggerGrabbed = true;

        if (BackToInitPositionCoroutine != null)
        {
            StopCoroutine(BackToInitPositionCoroutine);
            BackToInitPositionCoroutine = null;
        }

        if (tutorialViewController != null)
        {
            currentScreen = ScreenName.GrabHoseCanvas;
            tutorialViewController.ChangeScreen(currentScreen);
            //tutorialViewController.HideScreen(currentScreen);
            Invoke(nameof(HideTutorialUI), 1f);
        }


    }

    public void OnTriggerReleased()
    {
        DisableHoseGrab();
        hose.OnHoseReleased();
        //OnSprayEnd();



        isTriggerGrabbed = false;


        if (BackToInitPositionCoroutine != null)
        {
            StopCoroutine(BackToInitPositionCoroutine);
            BackToInitPositionCoroutine = null;
        }
        //TEST CODE
        BackToInitPositionCoroutine = StartCoroutine(BackToInitPosition());

    }



    IEnumerator BackToInitPosition()
    {

        if (initialTransformReference != null)
        {
            // Temporarily disable HandGrabInteractable components to prevent VR interaction interference
            //bool wasRightEnabled = triggerHandGrabInteractableRight != null && triggerHandGrabInteractableRight.enabled;
            //bool wasLeftEnabled = triggerHandGrabInteractableLeft != null && triggerHandGrabInteractableLeft.enabled;

            //if (triggerHandGrabInteractableRight != null)
            //    triggerHandGrabInteractableRight.enabled = false;
            //if (triggerHandGrabInteractableLeft != null)
            //    triggerHandGrabInteractableLeft.enabled = false;

            rb.useGravity = false; // Disable gravity to prevent falling
            rb.isKinematic = false; // Ensure the Rigidbody is kinematic before moving

            //   rb.MovePosition(initialTransformReference.position);
            // rb.MoveRotation(initialTransformReference.rotation);

            this.transform.SetParent(initialTransformReference);

            LeanTween.moveLocal(this.gameObject, new Vector3(0, 0, 0), 0f);
            LeanTween.rotateLocal(this.gameObject, new Vector3(0, 0, 0), 0f);

            // this.transform.rot = Quaternion.Euler(0, 0, 0);


            // yield return null;

            //// Re-enable HandGrabInteractable components
            //if (triggerHandGrabInteractableRight != null)
            //    triggerHandGrabInteractableRight.enabled = wasRightEnabled;
            //if (triggerHandGrabInteractableLeft != null)
            //    triggerHandGrabInteractableLeft.enabled = wasLeftEnabled;

            yield return new WaitForSeconds(0.5f); // Wait for 0.5 seconds before resetting
            rb.useGravity = true; // Re-enable gravity

        }
        else
        {
            Debug.LogWarning("InitialTransformReference is null, cannot reset extinguisher position and rotation.", this);
        }

        BackToInitPositionCoroutine = null;
        yield return null;
    }

    public void SetPosition()
    {
        this.transform.localPosition = initialTransformReference.localPosition;
        this.transform.localRotation = initialTransformReference.localRotation;


    }


    public void OnHoseGrabbed()
    {
        isHoseGrabbed = true;
        if (tutorialViewController != null)
        {
            currentScreen = ScreenName.GrabHoseCanvas;
            //tutorialViewController.ChangeScreen(currentScreen);
            tutorialViewController.HideScreen(currentScreen);
            Invoke(nameof(HideTutorialUI), 1f);
        }

        OnSprayStart();
    }

    private void HideTutorialUI()
    {
        SetTutorialUIVisibility(false);
    }

    public void OnHoseReleased()
    {
        isHoseGrabbed = false;

        OnSprayEnd();
    }

    public void OnSprayStart()
    {
        if (isPinRemoved && isTriggerGrabbed && isHoseGrabbed)
        {
            sprayEffect.Play();
            if (sprayAudioSource)
            {
                sprayAudioSource.Play();
            }
        }
    }

    public void OnSprayEnd()
    {
        sprayEffect.Stop();
        if (sprayAudioSource)
        {
            sprayAudioSource.Stop();
        }
    }

    public void DisableTriggerGrab()
    {
        triggerHandGrabInteractableRight.enabled = false;
        triggerHandGrabInteractableLeft.enabled = false;
    }

    public void EnableTriggerGrab()
    {
        triggerHandGrabInteractableRight.enabled = true;
        triggerHandGrabInteractableLeft.enabled = true;
    }

    public void DisablePinGrab()
    {
        pinHandGrabInteractableRight.Disable();
        pinHandGrabInteractableLeft.Disable();
    }

    public void EnablePinGrab()
    {
        pinHandGrabInteractableRight.Enable();
        pinHandGrabInteractableLeft.Enable();
    }

    public void DisableHoseGrab()
    {
        hoseHandGrabInteractableRight.Disable();
        hoseHandGrabInteractableLeft.Disable();
    }

    public void EnableHoseGrab()
    {
        hoseHandGrabInteractableRight.Enable();
        hoseHandGrabInteractableLeft.Enable();
    }


    public void DisableAllGrabsOnFinish()
    {
        DisableTriggerGrab();

        trigger.DisableGrabUse();
        OnTriggerReleased();
    }

    private void OnDestroy()
    {
        foreach (GameObject gobject in objectsToDetachOnStart)
        {
            Destroy(gobject);

        }
        Destroy(ExtinguisherPinGameObject);
    }
}
//using UnityEngine;
//using Oculus.Interaction.HandGrab;

//public class ExtinguisherComponent : MonoBehaviour, IExtinguisher
//{
//    [SerializeField] private ExtinguisherTypeSO extinguisherTypeSO;
//    [SerializeField] private ExtinguisherPin pin;
//    [SerializeField] private ExtinguisherHose hose;
//    [SerializeField] private ExtinguisherTrigger trigger;
//    [SerializeField] private ParticleSystem sprayEffect;
//    [SerializeField] private TutorialViewController tutorialViewController;

//    private bool isPinRemoved = false;
//    private bool isHoseGrabbed = false;
//    private bool isTutorialUIVisible = true;

//    public ExtinguisherType Type => extinguisherTypeSO.Type;

//    public bool CanExtinguish(FireType fireType)
//    {
//        return System.Array.Exists(extinguisherTypeSO.EffectiveAgainst, type => type == fireType);
//    }

//    private void Start()
//    {
//        trigger.DisableGrabUse();
//        //trigger.enabled = false;
//        SetTutorialUIVisibility(true); // Changed from UpdateTutorialUIVisibility to SetTutorialUIVisibility
//    }

//    public void SetTutorialUIVisibility(bool isVisible)
//    {
//        isTutorialUIVisible = isVisible;
//        if (isTutorialUIVisible)
//        {
//            tutorialViewController.EnableScreen();
//            if (!isPinRemoved)
//                tutorialViewController.ChangeScreen(ScreenName.WhenToUseCanvas);
//            else
//                tutorialViewController.ChangeScreen(ScreenName.PullPinCanvas);
//        }
//        else
//        {
//            tutorialViewController.DisableScreen();
//        }
//    }

//    public void OnWhenToUseDismissed()
//    {
//        tutorialViewController.ChangeScreen(ScreenName.PullPinCanvas);
//    }

//    public void OnPinRemoved()
//    {
//        isPinRemoved = true;
//        //trigger.enabled = true;
//        trigger.EnableGrabUse();
//        tutorialViewController.ChangeScreen(ScreenName.GrabTriggerCanvas);
//    }

//    public void OnHoseGrabbed()
//    {
//        isHoseGrabbed = true;
//        tutorialViewController.ChangeScreen(ScreenName.GrabHoseCanvas);
//        Invoke(nameof(HideTutorialUI), 1f);
//    }

//    private void HideTutorialUI()
//    {
//        SetTutorialUIVisibility(false);
//    }

//    public void OnHoseReleased()
//    {
//        isHoseGrabbed = false;
//    }

//    public void OnSprayStart()
//    {
//        if (isPinRemoved && isHoseGrabbed)
//            sprayEffect.Play();
//    }

//    public void OnSprayEnd()
//    {
//        sprayEffect.Stop();
//    }
//}