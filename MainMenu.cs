using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingPanel;

    void Start()
    {
        mainMenuPanel.SetActive(true);
        settingPanel.SetActive(false);
    }

    public void OpenSetting()
    {
        mainMenuPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    public void CloseSetting()
    {
        mainMenuPanel.SetActive(true);
        settingPanel.SetActive(false);
    }
}