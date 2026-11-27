using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject infoPanel;

    public void ToggleInfo()
    {
        infoPanel.SetActive(!infoPanel.activeSelf);
    }

    public void QuitApp()
    {
        Application.Quit();
    }
}