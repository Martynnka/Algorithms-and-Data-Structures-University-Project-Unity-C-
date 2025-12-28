using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public Button StopButton;
    public Button CloseButton;
    public Button CombosButton;
    public Button CloseCombosButton;
    public Image StopPanel;
    public Image Combos;




    public void OpenSettings()
    {
        StopPanel.gameObject.SetActive(true);

    }
    public void CloseSettings()
    { 
        StopPanel.gameObject.SetActive(false);
    }

    public void Home()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void OpenCombos()
    {
        StopPanel.gameObject.SetActive(false);
        Combos.gameObject.SetActive(true);
    }

    public void CloseCombos()
    {
        Combos.gameObject.SetActive(false);
    }

}