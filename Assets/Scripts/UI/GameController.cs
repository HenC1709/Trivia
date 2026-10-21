using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private TMP_Text _questionText;
    [SerializeField] private Button[] _optionButtons;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private Image[] _hearts;

    // [SerializeField] private TMP_Text _livesText;
    private TriviaController _trivia;

    void Start()
    {
        List<Question> questions = QuestionLoader.ReadQuestions();
        if (questions == null || questions.Count == 0)
        {
            Debug.LogError("JSON no cargó");
            return;
        }

        questions = questions.OrderBy(q => Guid.NewGuid()).ToList();

        _trivia = new TriviaController(questions);

        ShowCurrentQuestion();
        UpdateHearts();
    }

    private void ShowCurrentQuestion()
    {
        Question current = _trivia.GetCurrentQuestion();
        if (current == null)
        {
            Debug.LogError("GetCurrentQuestion retornó null");
            return;
        }
        _questionText.text = current.QuestionText;
        _scoreText.text = $"Puntaje: {_trivia.Score}";

        // Llenar los 4 botones con las opciones
        for (int i = 0; i < _optionButtons.Length; i++)
        {
            int index = i; // importante para el closure
            _optionButtons[i].GetComponentInChildren<TMP_Text>().text = current.Options[i];
            _optionButtons[i].onClick.RemoveAllListeners();
            _optionButtons[i].onClick.AddListener(() => OnOptionClick(index));
        }
    }
    private void UpdateHearts()
    {
        for (int i = 0; i < _hearts.Length; i++)
        {
            _hearts[i].enabled = i < _trivia.Lives;
        }
    }

    public void OnOptionClick(int index)
    {
        Question current = _trivia.GetCurrentQuestion();
        int correctIndex = current.CorrectOptionIndex;
        
        bool IsCorrect = _trivia.AnswerCurrentQuestion(index);

        if (_trivia.IsGameOver)
        {
            UpdateHearts();
            PlayerPrefs.SetInt("FinalScore", _trivia.Score);
            SceneManager.LoadScene("ResultScene");
        }
        else
        {
            Debug.Log(IsCorrect ? "✅ Correcta" : "❌ Incorrecta");
            ShowCurrentQuestion();
            UpdateHearts();
        }
    }
}
