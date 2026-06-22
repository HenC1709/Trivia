using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;
public class UnitySaveSystem : ISaveSystem
{
    private readonly string _savePath = Path.Combine(Application.persistentDataPath, "user_profile.json");
    public void SaveUser(UserProfile profile)
    {

        try
        {
            string jsonString = JsonConvert.SerializeObject(profile, Formatting.Indented);
            File.WriteAllText(_savePath, jsonString);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error al guardar localmente: {ex.Message}");
        }
    }
    public UserProfile? LoadUser()
    {
        try
        {
            if (!File.Exists(_savePath)) return null;
            string jsonString = File.ReadAllText(_savePath);
            return JsonConvert.DeserializeObject<UserProfile>(jsonString);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error al cargar localmente: {ex.Message}");
            return null;
        }
    }
}
