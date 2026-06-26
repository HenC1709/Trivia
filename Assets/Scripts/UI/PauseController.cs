using UnityEngine;
using UnityEngine.SceneManagement;


public class PauseController : MonoBehaviour
{
    
[SerializeField] private GameObject _pausePanel;
[SerializeField] private GameObject _optionsPanel;
[SerializeField] private GameObject _PuaseButton;

    public void OnPauseButtonClick()
    {
        _pausePanel.SetActive(true); // muestra el panel
        _optionsPanel.SetActive(false);
        _PuaseButton.SetActive(false);
    }

    public void OnResumeButtonClick()
    {
        _pausePanel.SetActive(false); // esconde el panel
        _optionsPanel.SetActive(true);
        _PuaseButton.SetActive(true);
    }

    public void OnExitButtonClick()
    {
        SceneManager.LoadScene("MenuScene");
    }
}