using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreboardCanvas : UIScreen
{


    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI questionsAnsweredText;
    [SerializeField] private TextMeshProUGUI correctAnswersText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button exitButton;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip quizResultClip;
    [SerializeField] private AudioClip buttonClickSound;

    public override void Awake()
    {

        retryButton.onClick.AddListener(OnRetryButtonPressed);
        exitButton.onClick.AddListener(OnExitButtonPressed);

        base.Awake();
    }

    private void OnDestroy()
    {
        retryButton.onClick.RemoveListener(OnRetryButtonPressed);
        exitButton.onClick.RemoveListener(OnExitButtonPressed);
    }

    public override void Show()
    {
        if (quizResultClip)
            AudioManager.Instance.PlayOneShot("InteractionSounds", quizResultClip);

        if (scoreText != null)
            scoreText.text = FireGameManager.Instance.ScenariosCompleted.ToString();//$"Your Score: {FireGameManager.Instance.ScenariosCompleted}/4";
        if (timerText != null)
            timerText.text = $"{FireGameManager.Instance.QuizTimer:F1}";
        if (questionsAnsweredText != null)
            questionsAnsweredText.text = $"{FireGameManager.Instance.QuestionsAnswered}";
        if (correctAnswersText != null)
            correctAnswersText.text = $"{FireGameManager.Instance.CorrectAnswers}";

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

    public void OnRetryButtonPressed()
    {
        if (buttonClickSound)
            AudioManager.Instance.PlayOneShot("InteractionSounds", buttonClickSound);
        //FireGameManager.Instance.Restart();

        SceneManager.LoadScene(0);
    }

    public void OnExitButtonPressed()
    {
        if (buttonClickSound)
            AudioManager.Instance.PlayOneShot("InteractionSounds", buttonClickSound);
        FireGameManager.Instance.ExitApplication();
    }
}