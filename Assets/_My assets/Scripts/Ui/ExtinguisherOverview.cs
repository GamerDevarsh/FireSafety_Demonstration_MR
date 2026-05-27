using UnityEngine;
using UnityEngine.UI;

public class ExtinguisherOverview : UIScreen
{
    [SerializeField] private Button scenarioTrainingButton;
    [Header("Audio Clips")]
    [SerializeField] private AudioClip buttonClickSound;
    public override void Awake()
    {
        base.Awake();
        scenarioTrainingButton.onClick.AddListener(OnScenarioBasedTrainingButtonPressed);
    }

    public override void Show()
    {
        base.Show();
    }

    public override void Hide()
    {
        base.Hide();
    }

    public override void Redraw()
    {
        base.Redraw();
    }

    public void OnScenarioBasedTrainingButtonPressed()
    {
        if (buttonClickSound)
            AudioManager.Instance.PlayOneShot("InteractionSounds", buttonClickSound);
        FireGameManager.Instance.NextState();
    }
}