using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Trivia.Scripts.Core;
using Trivia.interfaces;
using Trivia.Core;


namespace Trivia
{
    class Program
    {
      static void Main(string[] args)
        {
           string rootPath = AppContext.BaseDirectory;
            string jsonQuestionsPath = Path.Combine(rootPath, "Data", "questions.json");
            string jsonUserPath = Path.Combine(rootPath, "Saves", "user_profile.json");

                 List<Question>? questions = JsonFileReader.ReadQuestions(jsonQuestionsPath);
                 string? error = null;
                 if (questions == null || !DataValidator.ValidateQuestions(questions, out error))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                  Console.WriteLine($"[ERROR]: {error ?? "No se pudo cargar el archivo de preguntas."}");
                 Console.ResetColor();
                 return;
                }

             string SavesPath = Path.Combine(rootPath, "Saves");
            if (!Directory.Exists(SavesPath)) Directory.CreateDirectory(SavesPath);
            ISaveSystem SaveManager = new LocalConsoleSaveSystem();   
              
            UserProfile? player = SaveManager.LoadUser(jsonUserPath);

            Console.ForegroundColor = ConsoleColor.Cyan;
            if (player == null)
            {
                Console.WriteLine("=== BIENVENIDO POR PRIMERA VEZ A TRIVIA POO ===");
                Console.Write("Por favor, introduce tu nombre de jugador: ");
                Console.ResetColor();
                string name = Console.ReadLine() ?? "Jugador Anonimo";
                player = new UserProfile(name);
                SaveManager.SaveUser(jsonUserPath, player);
            }
            else
            {
                Console.WriteLine($"=== ¡BIENVENIDO DE VUELTA, {player.Name.ToUpper()}! ===");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"🏆 Tu Récord Actual: {player.HighScore} pts | 🎮 Partidas jugadas: {player.TotalGamesPlayed}\n");
            }
            Console.ResetColor();
           
         // inicializamos el motor del juego 
         TriviaController trivia = new TriviaController(questions);
        
         // bucle del juegp
         while (!trivia.IsGameOver)
            {
                Question? currentQuestion = trivia.GetCurrentQuestion();
                if (currentQuestion == null) break;
                Console.Clear();
                string corazones = string.Concat(Enumerable.Repeat("❤️ ", trivia.Lives));
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"\nJugador: {player.Name} | Puntaje: {trivia.Score} | Vidas: {corazones}");
                Console.WriteLine("--------------------------------------------------");
                Console.ResetColor();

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

            // actualizamos los datos del player
            bool brokeRecord = player.UpdateHighScore(trivia.Score);
            if (brokeRecord)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"🎉 ¡BRUTAL! Estableciste un nuevo récord personal: {player.HighScore} puntos!");
                Console.ResetColor();
            }

            SaveManager.SaveUser(jsonUserPath, player);
            Console.WriteLine("\nDatos de juego guardados con éxito. ¡Gracias por jugar!");
        }
    }
}