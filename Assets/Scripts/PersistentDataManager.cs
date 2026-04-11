using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public class PersistentDataManager : MonoBehaviour
{
    public static PersistentDataManager Instance;

    public string CurrentPlayerName;
    public string BestPlayerName;
    public int Score;

    public void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    [Serializable]
    class SavedData
    {
        public string playerName;
        public int score;
    }

    public void SaveData()
    {
        SavedData data = new SavedData();
        data.playerName = BestPlayerName;
        data.score = Score;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/high_score.json", json);
    }

    public void LoadData()
    {
        string path = Application.persistentDataPath + "/high_score.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SavedData data = JsonUtility.FromJson<SavedData>(json);

            BestPlayerName = data.playerName;
            Score = data.score;
        }
    }
}
