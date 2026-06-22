using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class QuestionLoader
{
    public static List<Question> ReadQuestions()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "questions.json");
        try
        {
            if (!File.Exists(path)) return null;

            string jsonString = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<Question>>(jsonString);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error crítico al leer el banco de preguntas: {ex.Message}");
            return null;
        }
    }
}
