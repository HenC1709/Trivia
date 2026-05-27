using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Trivia.Scripts.Core;

namespace Trivia.Core
{
    public static class JsonFileReader
    {
        public static List<Question>? ReadQuestions(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;

                string jsonString = File.ReadAllText(path);
                // Usamos CaseInsensitive para que no importe si en el JSON pusiste "Text" o "text"
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                return JsonSerializer.Deserialize<List<Question>>(jsonString, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error crítico al leer el banco de preguntas: {ex.Message}");
                return null;
            }
        }
    }
}