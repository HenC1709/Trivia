using System;
using System.IO;
using System.Text.Json;
using Trivia.Scripts.Core;
using Trivia.interfaces;

namespace Trivia.Scripts.Core
{
    public class LocalConsoleSaveSystem : ISaveSystem
    {
        private JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };

        public void SaveUser(string path, UserProfile profile)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(profile, _options);
                File.WriteAllText(path, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar localmente: {ex.Message}");
            }
        }
        public UserProfile? LoadUser(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string jsonString = File.ReadAllText(path);
                return JsonSerializer.Deserialize<UserProfile>(jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar localmente: {ex.Message}");
                return null;
            }
        }
    }
}