using System;
using System.Collections.Generic;

namespace Trivia.Scripts.Core
{
    public class TriviaController
    {
        private List<Question> _questions;
        private int _currentQuestionIndex;
        private int _score;
        private int _lives;

        // propiedades para la UI
        public int Score => _score;
        public int CurrentQuestionIndex => _currentQuestionIndex;
        public int TotalQuestions => _questions.Count;
        public int Lives => _lives;
    
        public TriviaController(List<Question> questions)
        {
            _questions = questions;
            _currentQuestionIndex = 0;
            _score = 0;
            _lives = 3;
        }

        // devolver la pregunta actual si el juego no termina
        public Question? GetCurrentQuestion()
        {
            if (_currentQuestionIndex < _questions.Count && _lives <= 0) 
            {
                return null;
            }
          return _questions[_currentQuestionIndex];
        } 

        // validamos la respuesta, suma puntos y avanzar
        public bool AnswerCurrentQuestion(int answerIndex)
        {
            
            bool isCorrect = _questions[_currentQuestionIndex].IsCorrect(answerIndex);
            if (isCorrect)
            {
                _score += 10;
                 _currentQuestionIndex++; // sumamos 10 por correcta
            }
            else
            {
                _lives--;
               
            }
            
            return isCorrect;
        }
      public bool IsGameOver => _currentQuestionIndex >= _questions.Count || _lives <= 0;
    }
}