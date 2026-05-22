using System;

namespace Trivia.Core
{
    public class Question
    {
        // Campos privados (evitar edicion fuera de clase)
        private string _questionText;
        private string[] _options;
        private int _correctOptionIndex;

        // Propiedades Publicas
        public string QuestionText => _questionText;
        public string[] Options => _options;

        // Constructor: para rellenar preguntas
        public Question(string questionText, string[] options, int correctOptionIndex)
        {
            _questionText = questionText;
            _options = options;
            _correctOptionIndex = correctOptionIndex;
        }

        // Metodo de verificación de pregunta correcta

        public bool IsCorrect(int playerAnsweIndex)
        {
          return _correctOptionIndex == playerAnsweIndex;
        }
    }
}