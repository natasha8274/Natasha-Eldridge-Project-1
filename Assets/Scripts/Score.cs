using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Score : MonoBehaviour
{
    public static int score = 0;
    public TextMeshProUGUI scoreText;

    public int targetScore = 10;
    public string nextLevelName;

    void Start()
    {
        score = 0;
    }

    void Update()
    {
        scoreText.text = "Score: " + score;

        if (score >= targetScore)
        {
            SceneManager.LoadScene(nextLevelName);
        }
    }

    
}
