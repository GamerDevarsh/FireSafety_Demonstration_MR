using Oculus.Interaction;
using UnityEngine;

public class ExtinguisherPin : MonoBehaviour
{
    [SerializeField] private SnapInteractable snapInteractable;
    private ExtinguisherComponent extinguisher;

    [Header("Audio Clips")]
    [SerializeField] AudioClip pinRemoveClip;

    private void Start()
    {
        extinguisher = GetComponentInParent<ExtinguisherComponent>();
        // Event subscriptions are handled by InteractableUnityEventWrapper in the Inspector
    }

    public void OnPinSelected(MonoBehaviour interactorMono)
    {
        // Access the SnapInteractor component
        SnapInteractor snapInteractor = interactorMono.GetComponent<SnapInteractor>();
        if (snapInteractor != null)
        {
            Debug.Log($"Pin selected by interactor: {snapInteractor.gameObject.name}");
            // Call extinguisher method with interactor details
            //extinguisher.OnPinSelected(snapInteractor);
        }
        else
        {
            Debug.LogWarning("SnapInteractor component not found on interactorMono");
        }
    }

    public void OnPinUnselected(MonoBehaviour interactorMono)
    {
        if (pinRemoveClip)
            AudioManager.Instance.PlayOneShot("InteractionSounds", pinRemoveClip);
        // Access the SnapInteractor component
        SnapInteractor snapInteractor = interactorMono.GetComponent<SnapInteractor>();
        if (snapInteractor != null)
        {
            Debug.Log($"Pin unselected by interactor: {snapInteractor.gameObject.name}");
            // Detach from parent
            snapInteractor.transform.parent.SetParent(null);
        }
        else
        {
            Debug.LogWarning("SnapInteractor component not found on interactorMono");
        }

        extinguisher.OnPinRemoved();
        // Optional: Deactivate the pin GameObject
        // gameObject.SetActive(false);
    }
}