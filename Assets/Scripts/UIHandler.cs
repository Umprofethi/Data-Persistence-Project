using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class UIHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TMP_InputField playerName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PersistentDataManager dataManager = PersistentDataManager.Instance;

        if (dataManager != null)
        {
            dataManager.LoadData();
            scoreText.text = "Best Score: " + dataManager.BestPlayerName + ": " + dataManager.Score;
        }
    }

    public void EnterName()
    {
        PersistentDataManager dataManager = PersistentDataManager.Instance;
        if (dataManager != null)
        {
            dataManager.CurrentPlayerName = playerName.text;
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
