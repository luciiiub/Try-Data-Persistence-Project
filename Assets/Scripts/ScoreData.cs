using UnityEngine;
using System.IO;

public class ScoreData : MonoBehaviour
{
    public static ScoreData Instance;

    public string PlayerName;
    public string HighScoreName;
    public int HighScore;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadHighScore();
    }

    [System.Serializable]    // Clase para guardar datos en formato JSON
    class SaveData
    {
        public string HighScoreName;
        public int HighScore;
    }

    public void SaveHighScore()   // Guardar el puntaje mas alto en un archivo JSON
    {
        SaveData data = new SaveData();
        data.HighScoreName = HighScoreName;
        data.HighScore = HighScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/highscore.json", json);
    }

    public void LoadHighScore()     // Cargar el puntaje mas alto desde el archivo JSON
    {
        string path = Application.persistentDataPath + "/highscore.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            HighScoreName = data.HighScoreName;
            HighScore = data.HighScore;
        }
    }
}
