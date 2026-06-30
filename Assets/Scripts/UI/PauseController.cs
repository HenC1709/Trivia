using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseController : MonoBehaviour
{
    
[SerializeField] private GameObject _pausePanel;
[SerializeField] private GameObject _optionsPanel;
[SerializeField] private GameObject _PuaseButton;
[SerializeField] private AudioSource _musicSource;
[SerializeField] private GameObject _heartsContainer;

    public void OnPauseButtonClick()
    {
        _pausePanel.SetActive(true); // muestra el panel
        _optionsPanel.SetActive(false);
        _PuaseButton.SetActive(false);
        _musicSource.Pause();
        _heartsContainer.SetActive(false);
    }

    public void OnResumeButtonClick()
    {
        _pausePanel.SetActive(false); // esconde el panel
        _optionsPanel.SetActive(true);
        _PuaseButton.SetActive(true);
        _musicSource.UnPause();
        _heartsContainer.SetActive(true);
    }

    public void OnExitButtonClick()
    {
        SceneManager.LoadScene("MenuScene");
    }
}