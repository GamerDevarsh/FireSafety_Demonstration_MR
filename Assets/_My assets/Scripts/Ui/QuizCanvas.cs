using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizCanvas : UIScreen
{
    [SerializeField] private QuizDataSO quizData; // Reference to the QuizDataSO asset
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Image quizImage;
    [SerializeField] private List<Toggle> options;
    [SerializeField] private Button nextButton;
    [SerializeField] private Sprite redCheckMark;
    [SerializeField] private Sprite greenCheckMark;

    [SerializeField] ToggleGroup toggleGroup;

    [SerializeField] private GameObject timerObject;
    [SerializeField] private TextMeshProUGUI timerTxt;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip correctAnswerClip;
    [SerializeField] private AudioClip wrongAnswerClip;


    int counter = 3;
    bool isSelected = false;

    public override void Awake()
    {
        base.Awake();

        // ScoreboardCanvas.ReSetUI += this.ResetQuiz;
    }

    public override void Show()
    {
        //  ResetQuiz();
        UpdateQuizContent();
        base.Show();
    }

    public override void Hide()
    {
        //RESET QUIZ CODE HERE
        //ResetQuiz();

        base.Hide();
    }

    public override void Redraw()
    {
        base.Redraw();
        UpdateQuizContent();
    }

    private void Update()
    {
        if (timerText != null)
            timerText.text = $"Timer: {FireGameManager.Instance.QuizTimer:F1}s";
    }

    private void UpdateQuizContent()
    {
        if (quizData == null)
        {
            Debug.LogWarning("QuizDataSO is not assigned in QuizCanvas!", this);
            return;
        }

        questionText.text = quizData.Question;
        quizImage.sprite = quizData.QuizImage;
        //nextButton.GetComponentInChildren<TextMeshProUGUI>().text = quizData.IsLastQuiz ? "Finish" : "Next";
        ResetToggles();
    }

    private void ResetToggles()
    {
        toggleGroup.enabled = true; //
        foreach (Toggle toggle in options)
        {
            toggle.isOn = false;
        }

        nextButton.interactable = false;
    }

    private void OnToggleChanged(bool isOn)
    {
        if (isOn)
        {
            OnAnswerSelect();
        }
    }

    public void OnAnswerSelect()
    {
        if (isSelected)
            return;

        isSelected = true;

        int selectedIndex = options.FindIndex(X => X.isOn);
        var selectedType = (ExtinguisherType)selectedIndex;

        Debug.Log(selectedType + " selected type " + selectedIndex);
        bool isCorrect = (selectedType == quizData.CorrectAnswer);

        //TOGGLE GROUP DIABLE CODE HERE
        toggleGroup.enabled = true; //
        foreach (var toggle in options)
        {
            toggle.interactable = false; // Disable each individual toggle
        }

        if (isCorrect)
        {
            if (correctAnswerClip)
                AudioManager.Instance.PlayOneShot("InteractionSounds", correctAnswerClip);
            options[selectedIndex].transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = greenCheckMark;


        }
        else
        {
            if (wrongAnswerClip)
                AudioManager.Instance.PlayOneShot("InteractionSounds", wrongAnswerClip);
            //toggleGroup.enabled = false;

            Debug.Log(options.Count + " count ");



            options[selectedIndex].transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = redCheckMark;

            int correctIndex = (int)this.quizData.CorrectAnswer;

            //options[correctIndex].isOn = true;
            Debug.Log("correct index" + correctIndex);
            //options[correctIndex].transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = greenCheckMark;
        }

        FireGameManager.Instance.OnQuizAnswer(isCorrect);

        StartCoroutine(ChangeScreen());
    }

    IEnumerator ChangeScreen()
    {
        timerObject.SetActive(true);
        timerTxt.text = 3.ToString();
        yield return new WaitForSeconds(1);
        timerTxt.text = 2.ToString();

        yield return new WaitForSeconds(1);
        timerTxt.text = 1.ToString();
        yield return new WaitForSeconds(1);
        timerTxt.text = 0.ToString();
        /*while (counter > 0)
        {
            timerTxt.text = counter.ToString();
            counter--;

            yield return new WaitForSeconds(1);
        }*/
        yield return new WaitForSeconds(1);

        timerObject.SetActive(false);
        counter = 3;
        isSelected = false;

        FireGameManager.Instance.OnQuizCompleted();


    }

    public void ResetQuiz()
    {
        Debug.Log("reset");

        isSelected = false;

        // Re-enable the ToggleGroup and all toggles
        toggleGroup.enabled = true;
        foreach (var toggle in options)
        {
            toggle.interactable = true;
            toggle.isOn = false; // Reset the selected state

            // Reset the sprite to the default (assuming you have a default sprite)
            // toggle.transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = null; // Or set to a default sprite
        }
    }

    /*private ExtinguisherType GetSelectedAnswer()
    {

        if (co2Toggle.isOn)
        {
            selectedToggle = co2Toggle;
            return ExtinguisherType.CO2;
        }

        if (waterToggle.isOn)
        {
            selectedToggle = waterToggle;
            return ExtinguisherType.Water;
        }

        if (foamToggle.isOn)
        {
            selectedToggle = foamToggle;
            return ExtinguisherType.Foam;
        }

        if (dryPowderToggle.isOn)
        {
            selectedToggle = dryPowderToggle;
            return ExtinguisherType.DryPowder;
        }

        return ExtinguisherType.CO2; // Default
    }*/
}


#region "OLD CODE"
//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;

//public class QuizCanvas : UIScreen
//{
//    [SerializeField] private TextMeshProUGUI questionText;
//    [SerializeField] private TextMeshProUGUI timerText;
//    [SerializeField] private Toggle co2Toggle;
//    [SerializeField] private Toggle waterToggle;
//    [SerializeField] private Toggle foamToggle;
//    [SerializeField] private Toggle dryPowderToggle;
//    [SerializeField] private Button nextButton;

//    private ExtinguisherType correctAnswer;

//    public override void Awake()
//    {
//        base.Awake();
//        co2Toggle.onValueChanged.AddListener(OnToggleChanged);
//        waterToggle.onValueChanged.AddListener(OnToggleChanged);
//        foamToggle.onValueChanged.AddListener(OnToggleChanged);
//        dryPowderToggle.onValueChanged.AddListener(OnToggleChanged);
//        nextButton.onClick.AddListener(OnNextButtonPressed);
//    }

//    public override void Show()
//    {
//        base.Show();
//        UpdateQuizContent();
//    }

//    public override void Hide()
//    {
//        base.Hide();
//    }

//    public override void Redraw()
//    {
//        base.Redraw();
//        UpdateQuizContent();
//    }

//    private void Update()
//    {
//        timerText.text = $"Timer: {FireGameManager.Instance.QuizTimer:F1}s";
//    }

//    private void UpdateQuizContent()
//    {
//        switch (FireGameManager.Instance.CurrentQuizQuestion)
//        {
//            case 0: // Quiz 1
//                questionText.text = "Which option did you choose?";
//                correctAnswer = ExtinguisherType.Foam;
//                break;
//            case 1: // Quiz 2
//                questionText.text = "Which option did you choose?";
//                correctAnswer = ExtinguisherType.CO2;
//                break;
//            case 2: // Quiz 3
//                questionText.text = "Which option did you choose?";
//                correctAnswer = ExtinguisherType.Water;
//                break;
//            case 3: // Quiz 4
//                questionText.text = "Which option did you choose?";
//                correctAnswer = ExtinguisherType.DryPowder;
//                break;
//        }
//        nextButton.GetComponentInChildren<TextMeshProUGUI>().text = (FireGameManager.Instance.CurrentQuizQuestion == 3) ? "Finish" : "Next";
//        ResetToggles();
//    }

//    private void ResetToggles()
//    {
//        co2Toggle.isOn = false;
//        waterToggle.isOn = false;
//        foamToggle.isOn = false;
//        dryPowderToggle.isOn = false;
//        nextButton.interactable = false;
//    }

//    private void OnToggleChanged(bool isOn)
//    {
//        if (isOn)
//        {
//            nextButton.interactable = true;
//        }
//    }

//    public void OnNextButtonPressed()
//    {
//        ExtinguisherType selectedAnswer = GetSelectedAnswer();
//        bool isCorrect = (selectedAnswer == correctAnswer);
//        FireGameManager.Instance.OnQuizAnswer(isCorrect);
//        FireGameManager.Instance.OnQuizCompleted();
//    }

//    private ExtinguisherType GetSelectedAnswer()
//    {
//        if (co2Toggle.isOn) return ExtinguisherType.CO2;
//        if (waterToggle.isOn) return ExtinguisherType.Water;
//        if (foamToggle.isOn) return ExtinguisherType.Foam;
//        if (dryPowderToggle.isOn) return ExtinguisherType.DryPowder;
//        return ExtinguisherType.CO2; // Default
//    }
//}
#endregion