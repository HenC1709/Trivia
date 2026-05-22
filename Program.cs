using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Trivia.Core;

namespace Trivia
{
    class Program
    {
      static void Main(string[] args)
        {
            string jsonPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "questions.json");
            List<Question> bankQuestion;
            try
            {
                string jsonString = File.ReadAllText(jsonPath);
                // Convertimos el texto JSON en una lista real de objetos Question de C#
                bankQuestion = JsonSerializer.Deserialize<List<Question>>(jsonString) ?? new List<Question>();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error al cargar el JSON: {ex.Message}");
                Console.ResetColor();
                return;
            }

         // inicializamos el motor del juego 
         TriviaController trivia = new TriviaController(bankQuestion);
         Console.ForegroundColor = ConsoleColor.DarkBlue;
         Console.WriteLine("=== ¡BIENVENIDO A LA TRIVIA POO DE PRUEBA! ===\n");
         Console.ResetColor();

         // bucle del juegp
         while (!trivia.IsGameOver)
            {
                Question? currentQuestion = trivia.GetCurrentQuestion();

                // mostramos la pregunta actual y progreso
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Pregunta {trivia.CurrentQuestionIndex + 1} de {trivia.TotalQuestions}");
                Console.ResetColor();
                Console.WriteLine(currentQuestion!.QuestionText);
                Console.WriteLine("--------------------------------------------------");
                // Pintamos las opciones enumeradas (1 a 4 para el usuario)
                for (int i= 0; i < currentQuestion.Options.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {currentQuestion.Options[i]} ");
                }
                // pedimos y validamos 
                int selection = 1;
                Console.Write("\nTu respuesta (1-4): ");

                while (!int.TryParse(Console.ReadLine(), out selection) || selection < 1 || selection > 4)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Opción inválida. Elige un número del 1 al 4: ");
                    Console.ResetColor();
                }
                // restamos 1 al numero del usuario para acloparlo en base 0 del array
                int targetIndex = selection - 1;

                // enviamos respuesta al controlador
                bool IsCorrect = trivia.AnswerCurrentQuestion(targetIndex);

                if (IsCorrect)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n¡RESPUESTA CORRECTA! (+10 pts)\n");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n❌ RESPUESTA INCORRECTA.\n");
                }
                Console.ResetColor();
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
            // Pantalla de fin de juego
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("==========================================");
            Console.WriteLine("               GAME OVER                  ");
            Console.WriteLine("==========================================");
            Console.ResetColor();
            Console.WriteLine($"Tu puntaje final fue: {trivia.Score} puntos.");
            Console.WriteLine("¡Gracias por probar el motor lógico!");
        }
    }
}