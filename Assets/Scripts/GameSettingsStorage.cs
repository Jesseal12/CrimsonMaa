using System;
using UnityEngine;
using System.IO;
public static class GameSettingsStorage 
{

    public static readonly string _path = Path.Combine(Application.persistentDataPath,"settings.json");
    public static GameSettings current  => load();

    public static GameSettings load()
    {
       
           if (!File.Exists(_path)) return new GameSettings();

        using FileStream stream = new(_path, FileMode.Open, FileAccess.Read);
        using StreamReader reader = new(stream);
        GameSettings settings;
        try
        {
            settings = JsonUtility.FromJson<GameSettings>(reader.ReadToEnd());
        }
        catch(Exception ex) { 
           settings = new GameSettings();
           Debug.LogException(ex);
        }
        
        
        
        return settings;



      
            //masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume", 0.5f)),
            //soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1

        
    }
    public static void Save()
    {
        string json = JsonUtility.ToJson(current, prettyPrint: true);
        using FileStream stream = new(_path,FileMode.Create, FileAccess.Write);
        using StreamWriter writer = new(stream);
        writer.Write(json);
    }
}


[Serializable]
public class GameSettings
{
    public float masterVolume = 0.5f;
    public bool soundEnabled;
}
