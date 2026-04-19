using UnityEngine;
using UnityEngine.InputSystem;

public class GuideUI : MonoBehaviour
{
    public GameObject guidePanel;

    void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            ToggleGuide();
        }
    }

    public void ToggleGuide()
    {
        guidePanel.SetActive(!guidePanel.activeSelf);
    }
}