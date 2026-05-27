using UnityEngine;
using UnityEngine.UI;

public class CompletionPopup : Popup
{
    //[SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Button nextButton;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip buttonClickSound;

    public override void Awake()
    {
        base.Awake();
        nextButton.onClick.AddListener(OnNextButtonPressed);
    }

    public override void Show()
    {
        base.Show();
        UpdateMessage();
    }

    public override void Hide()
    {
        base.Hide();
    }

    public new void Fill(string description)
    {
        if (messageText != null)
        {
            messageText.text = description;
        }
    }

    private void UpdateMessage()
    {
        Debug.Log("Current Scenario: " + FireGameManager.Instance.CurrentState.ToString());
        switch (FireGameManager.Instance.CurrentState)
        {

            case ScenarioState.Scenario1:
                this.messageText.text = "Fire has been extinguished! Start next scenario of Water-based fire extinguisher.";
                break;
            case ScenarioState.Scenario2:
                this.messageText.text = "Fire has been extinguished! Start next scenario of Foam-based fire extinguisher.";
                break;
            case ScenarioState.Scenario3:
                this.messageText.text = "Fire has been extinguished! Start next scenario of Dry Powder-based fire extinguisher.";
                break;
            case ScenarioState.Scenario4:
                this.messageText.text = "Fire has been extinguished! Proceed to the quiz section.";
                break;
                //For test
                //case ScenarioState.Overview:
                //    this.messageText.text = "Fire has been extinguished! Start next scenario of Water-based fire extinguisher.";
                //    break;
                //Case for testing
        }
    }

    private void OnNextButtonPressed()
    {
        if (buttonClickSound)
            AudioManager.Instance.PlayOneShot("InteractionSounds", buttonClickSound);
        FireGameManager.Instance.NextState();
        Hide();
    }
}