using UnityEngine;

[CreateAssetMenu(fileName = "QuizDataSO", menuName = "ScriptableObjects/QuizData", order = 1)]
public class QuizDataSO : ScriptableObject
{
    [SerializeField] private string question;
    [SerializeField] private ExtinguisherType correctAnswer;
    [SerializeField] private Sprite quizImage;
    [SerializeField] private bool isLastQuiz;

    public string Question => question;
    public ExtinguisherType CorrectAnswer => correctAnswer;
    public Sprite QuizImage => quizImage;
    public bool IsLastQuiz => isLastQuiz;
}
