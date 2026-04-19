using UnityEngine;
using System.Collections;

public class LevelStart : MonoBehaviour
{
    public GameObject levelPanel;
    public float displayTime = 5f;

    void Start()
    {
        StartCoroutine(ShowPanel());
    }

    IEnumerator ShowPanel()
    {
        Time.timeScale = 0f;

        levelPanel.SetActive(true);

        yield return new WaitForSecondsRealtime(displayTime);

        levelPanel.SetActive(false);

        Time.timeScale = 1f;
    }
}
