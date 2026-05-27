using System;

namespace Trivia.Scripts.Core
{
    public class Question
    {
        // Campos privados (evitar edicion fuera de clase)
        public string QuestionText { get; set; } = null!;
        public string[] Options { get; set; } = null!;
        public int CorrectOptionIndex { get; set; }
        public Question() { }

        // Constructor: para rellenar preguntas
        public Question(string questionText, string[] options, int correctOptionIndex)
        {
            QuestionText = questionText;
            Options = options;
            CorrectOptionIndex = correctOptionIndex;
        }

        // Metodo de verificación de pregunta correcta

        public bool IsCorrect(int playerAnsweIndex)
        {
          return CorrectOptionIndex == playerAnsweIndex;
        }
    }
}