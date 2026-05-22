using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace Trivia.Core
{
    public static class SaveSystem
    {
        private static JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };
        public static void SaveUser(string path, UserProfile profile)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(profile, _options);
                File.WriteAllText(path, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el perfil: {ex.Message}");
            }
        }
        public static UserProfile? LoadUser(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string jsonString = File.ReadAllText(path);
                return JsonSerializer.Deserialize<UserProfile>(jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar el perfil: {ex.Message}");
                return null;
            }
        }
    }
}