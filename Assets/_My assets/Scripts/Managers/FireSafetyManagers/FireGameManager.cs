using UnityEngine;

public class FireGameManager : MonoBehaviour
{
    public static FireGameManager Instance { get; private set; }

    [SerializeField] internal FireManager fireManager;
    [SerializeField] internal ExtinguisherManager extinguisherManager;
    [SerializeField] internal ViewController mainViewController;

    private ScenarioState currentState = ScenarioState.Welcome;
    private int scenariosCompleted = 0;
    private float quizTimer = 0f;
    private bool isTimerRunning = false;
    private int totalQuizQuestions = 4;
    private int questionsAnswered = 0;
    private int correctAnswers = 0;

    public ScenarioState CurrentState => currentState;
    public int ScenariosCompleted => scenariosCompleted;
    public float QuizTimer => quizTimer;
    public int TotalQuizQuestions => totalQuizQuestions;
    public int QuestionsAnswered => questionsAnswered;
    public int CorrectAnswers => correctAnswers;

    //private void Awake()
    //{
    //    Debug.Log("Game manager Awake call");
    //    Instance = this;
    //    //else Destroy(gameObject);
    //}

    private void Awake()
    {
        Instance = this;
        EventManager.OnFireExtinguished += OnFireExtinguished; // FireGameManager subscribes to the event
    }
    private void OnDestroy()
    {
        // Only unsubscribe if this is the main Instance being destroyed
        EventManager.OnFireExtinguished -= OnFireExtinguished;
    }


    private void Update()
    {
        if (isTimerRunning)
            quizTimer += Time.deltaTime;
    }

    public void NextState()
    {
        currentState = (ScenarioState)Mathf.Min((int)currentState + 1, (int)ScenarioState.Scoreboard);
        UpdateState();
    }

    public void PreviousState()
    {
        currentState = (ScenarioState)Mathf.Max((int)currentState - 1, (int)ScenarioState.Welcome);
        UpdateState();
    }

    private void UpdateState()
    {
        Debug.LogError($"Current State: {currentState}");
        fireManager.ClearFires();
        extinguisherManager.ClearExtinguishers();

        switch (currentState)
        {
            case ScenarioState.Welcome:
                //mainViewController.ChangeScreen(ScreenName.QuizCanvas1);
                mainViewController.ChangeScreen(ScreenName.WelComeScreen);
                break;
            case ScenarioState.Overview:
                mainViewController.ChangeScreen(ScreenName.ExtinguisherOverview);
                break;
            case ScenarioState.Scenario1:
                {
                    Debug.LogError("Scenario 1");
                    mainViewController.HideScreen(ScreenName.ExtinguisherOverview);

                    SetupScenario(1, FireType.OfficeFire, ExtinguisherType.CO2); //original
                    //SetupScenario(2, FireType.WarehouseFire, ExtinguisherType.Water);
                    break;
                }
            case ScenarioState.Scenario2:
                SetupScenario(2, FireType.WarehouseFire, ExtinguisherType.Water);
                break;
            case ScenarioState.Scenario3:
                SetupScenario(3, FireType.MixedLabFire, ExtinguisherType.Foam);
                break;
            case ScenarioState.Scenario4:
                SetupScenario(4, FireType.FuelStationFire, ExtinguisherType.DryPowder);
                break;
            case ScenarioState.QuizWelcomeCanvas:
                mainViewController.ChangeScreen(ScreenName.QuizWelcomeCanvas);
                break;
            case ScenarioState.Quiz1:
                isTimerRunning = true;
                mainViewController.ChangeScreen(ScreenName.QuizCanvas1);
                break;
            case ScenarioState.Quiz2:
                isTimerRunning = true;
                mainViewController.ChangeScreen(ScreenName.QuizCanvas2);
                break;
            case ScenarioState.Quiz3:
                isTimerRunning = true;
                mainViewController.ChangeScreen(ScreenName.QuizCanvas3);
                break;
            case ScenarioState.Quiz4:
                isTimerRunning = true;
                mainViewController.ChangeScreen(ScreenName.QuizCanvas4);
                break;
            case ScenarioState.Scoreboard:
                isTimerRunning = false;
                mainViewController.ChangeScreen(ScreenName.ScoreboardCanvas);
                break;
        }
    }

    private void SetupScenario(int scenarioIndex, FireType fireType, ExtinguisherType extinguisherType)
    {
        fireManager.SpawnFire(fireType);
        extinguisherManager.SpawnExtinguisher(extinguisherType);
    }

    private void OnFireExtinguished(IFire fire)
    {
        scenariosCompleted++;
        //ViewController.Instance.ShowToast($"Scenario {scenariosCompleted} Completed!", 2f);
        NextState(); // Move to the next scenario or quiz
    }

    public void OnQuizAnswer(bool isCorrect)
    {
        questionsAnswered++;
        if (isCorrect)
            correctAnswers++;
    }

    public void OnQuizCompleted()
    {
        NextState();
    }

    public void ExitApplication()
    {
        Application.Quit();
    }

    public void Restart()
    {
        currentState = ScenarioState.Welcome;
        scenariosCompleted = 0;
        quizTimer = 0f;
        questionsAnswered = 0;
        correctAnswers = 0;
        UpdateState();
    }
}
//using UnityEngine;

//public class FireGameManager : MonoBehaviour
//{
//    public static FireGameManager Instance { get; private set; }

//    [SerializeField] internal FireManager fireManager;
//    [SerializeField] internal ExtinguisherManager extinguisherManager;
//    [SerializeField] internal ViewController mainViewController;

//    private ScenarioState currentState = ScenarioState.Welcome;
//    private int scenariosCompleted = 0;
//    private float quizTimer = 0f;
//    private bool isTimerRunning = false;
//    private int totalQuizQuestions = 4;
//    private int currentQuizQuestion = 0;
//    private int questionsAnswered = 0;
//    private int correctAnswers = 0;

//    public ScenarioState CurrentState => currentState;
//    public int ScenariosCompleted => scenariosCompleted;
//    public float QuizTimer => quizTimer;
//    public int TotalQuizQuestions => totalQuizQuestions;
//    public int CurrentQuizQuestion => currentQuizQuestion;
//    public int QuestionsAnswered => questionsAnswered;
//    public int CorrectAnswers => correctAnswers;

//    private void Awake()
//    {
//        if (Instance == null) Instance = this;
//        else Destroy(gameObject);
//    }

//    private void Start()
//    {
//        mainViewController.ChangeScreen(ScreenName.WelComeScreen);
//    }

//    private void Update()
//    {
//        if (isTimerRunning)
//            quizTimer += Time.deltaTime;
//    }

//    public void NextState()
//    {
//        currentState = (ScenarioState)Mathf.Min((int)currentState + 1, (int)ScenarioState.Scoreboard);
//        UpdateState();
//    }

//    public void PreviousState()
//    {
//        currentState = (ScenarioState)Mathf.Max((int)currentState - 1, (int)ScenarioState.Welcome);
//        UpdateState();
//    }

//    private void UpdateState()
//    {
//        fireManager.ClearFires();
//        extinguisherManager.ClearExtinguishers();

//        switch (currentState)
//        {
//            case ScenarioState.Welcome:
//                mainViewController.ChangeScreen(ScreenName.WelComeScreen);
//                break;
//            case ScenarioState.Overview:
//                mainViewController.ChangeScreen(ScreenName.ExtinguisherOverview);
//                break;
//            case ScenarioState.Scenario1:
//                SetupScenario(1, FireType.OfficeFire, ExtinguisherType.CO2);
//                break;
//            case ScenarioState.Scenario2:
//                SetupScenario(2, FireType.WarehouseFire, ExtinguisherType.Water);
//                mainViewController.ChangeScreen(ScreenName.ScenarioCanvas);
//                break;
//            case ScenarioState.Scenario3:
//                SetupScenario(3, FireType.MixedLabFire, ExtinguisherType.Foam);
//                mainViewController.ChangeScreen(ScreenName.ScenarioCanvas);
//                break;
//            case ScenarioState.Scenario4:
//                SetupScenario(4, FireType.FuelStationFire, ExtinguisherType.DryPowder);
//                mainViewController.ChangeScreen(ScreenName.ScenarioCanvas);
//                break;
//            case ScenarioState.Quiz1:
//            case ScenarioState.Quiz2:
//            case ScenarioState.Quiz3:
//            case ScenarioState.Quiz4:
//                isTimerRunning = true;
//                currentQuizQuestion = (int)currentState - (int)ScenarioState.Quiz1;
//                mainViewController.ChangeScreen(ScreenName.QuizCanvas);
//                break;
//            case ScenarioState.Scoreboard:
//                isTimerRunning = false;
//                mainViewController.ChangeScreen(ScreenName.ScoreboardCanvas);
//                break;
//        }
//    }

//    private void SetupScenario(int scenarioIndex, FireType fireType, ExtinguisherType extinguisherType)
//    {
//        fireManager.SpawnFire(fireType);
//        extinguisherManager.SpawnExtinguisher(extinguisherType);
//    }

//    public void OnScenarioCompleted()
//    {
//        scenariosCompleted++;
//        ViewController.Instance.ShowToast($"Scenario {scenariosCompleted} Completed!", 2f);
//    }

//    public void OnQuizAnswer(bool isCorrect)
//    {
//        questionsAnswered++;
//        if (isCorrect)
//            correctAnswers++;
//    }

//    public void OnQuizCompleted()
//    {
//        NextState();
//    }

//    public void ExitApplication()
//    {
//        Application.Quit();
//    }

//    public void Restart()
//    {
//        currentState = ScenarioState.Welcome;
//        scenariosCompleted = 0;
//        quizTimer = 0f;
//        questionsAnswered = 0;
//        correctAnswers = 0;
//        currentQuizQuestion = 0;
//        UpdateState();
//    }
//}