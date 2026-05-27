using System.Collections.Generic;

namespace Trivia.Scripts.Core
{
    public static class DataValidator
    {
     public static bool ValidateQuestions(List<Question> questions, out string errorMessage)
        {
            if (questions == null || questions.Count == 0)
            {
                errorMessage = "El banco de preguntas esta vacio";
                return false;
            }
            foreach (var q in questions)
            {
                if (string.IsNullOrEmpty(q.QuestionText))
                {
                    errorMessage = "Hay una pregunta sin texto";
                    return false;
                }
                if (q.Options == null || q.Options.Length < 2)
                {
                    errorMessage = $"La pregunta '{q.QuestionText}' debe tener al menos 2 opciones.";
                    return false;
                }
                if (q.CorrectOptionIndex < 0 || q.CorrectOptionIndex >= q.Options.Length)
                {
                    errorMessage = $"Índice de respuesta inválido en la pregunta: {q.QuestionText}";
                    return false;
                }
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}