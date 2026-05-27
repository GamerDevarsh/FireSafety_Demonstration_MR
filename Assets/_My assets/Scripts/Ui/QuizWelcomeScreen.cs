using UnityEngine;
using UnityEngine.UI;

public class QuizWelcomeScreen : UIScreen
{
    [SerializeField] private Button startButton;
    [Header("Audio Clips")]
    [SerializeField] private AudioClip buttonClickSound;

    public override void Awake()
    {
        base.Awake();
        startButton.onClick.AddListener(OnStartButtonPressed);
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

    public void OnStartButtonPressed()
    {
        if (buttonClickSound)
            AudioManager.Instance.PlayOneShot("InteractionSounds", buttonClickSound);

        //ViewController.Instance.ChangeScreen(ScreenName.ExtinguisherOverview);
        FireGameManager.Instance.NextState();
    }
}
