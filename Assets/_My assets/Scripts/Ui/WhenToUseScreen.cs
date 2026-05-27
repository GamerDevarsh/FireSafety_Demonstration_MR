using UnityEngine;
using UnityEngine.UI;

public class WhenToUseScreen : UIScreen
{
    [SerializeField] private Button nextButton;
    private ExtinguisherComponent extinguisher;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip buttonClickSound;

    public override void Awake()
    {
        base.Awake();
        nextButton.onClick.AddListener(OnNextButtonPressed);
    }

    private void Start()
    {
        extinguisher = GetComponentInParent<ExtinguisherComponent>();
        if (extinguisher == null)
        {
            Debug.LogError($"ExtinguisherComponent not found in parent hierarchy of {gameObject.name}", gameObject);
        }
    }

    public override void Show()
    {
        Debug.Log($"Showing WhenToUseScreen on {gameObject.name}, isActive={isActive}");
        base.Show();
    }

    public override void Hide()
    {
        Debug.Log($"Hiding WhenToUseScreen on {gameObject.name}");
        base.Hide();
    }

    public override void Redraw()
    {
        base.Redraw();
    }

    private void OnNextButtonPressed()
    {
        if (buttonClickSound)
            AudioManager.Instance.PlayOneShot("InteractionSounds", buttonClickSound);
        if (extinguisher != null)
        {
            extinguisher.OnWhenToUseDismissed();
        }
    }
}