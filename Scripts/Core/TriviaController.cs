using System;
using System.Collections.Generic;

namespace Trivia.Scripts.Core
{
    public class TriviaController
    {
        private List<Question> _questions;
        private int _currentQuestionIndex;
        private int _score;

        // propiedades para la UI
        public int Score => _score;
        public int CurrentQuestionIndex => _currentQuestionIndex;
        public int TotalQuestions => _questions.Count;
        public bool IsGameOver => _currentQuestionIndex >= _questions.Count;

        public TriviaController(List<Question> questions)
        {
            _questions = questions;
            _currentQuestionIndex = 0;
            _score = 0;
        }

        // devolver la pregunta actual si el juego no termina
        public Question? GetCurrentQuestion()
        {
            if (IsGameOver) return null;
            return _questions[_currentQuestionIndex];
        } 

        // validamos la respuesta, suma puntos y avanzar
        public bool AnswerCurrentQuestion(int selectedIndex)
        {
            if (IsGameOver) return false;
            Question? currentQuestion = GetCurrentQuestion();
            bool correct = currentQuestion!.IsCorrect(selectedIndex);
            if (correct)
            {
                _score += 10; // sumamos 10 por correcta
            }
            _currentQuestionIndex++;
            return correct;
        }
    }
}