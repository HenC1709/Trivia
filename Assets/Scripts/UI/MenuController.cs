using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class MenuController : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nameInput;
    [SerializeField] private TMP_Text _recordText;
    private UnitySaveSystem _saveSystem;
    private UserProfile _player;
    void Start()
    {
        _saveSystem = new UnitySaveSystem();
        _player = _saveSystem.LoadUser();

        if (_player != null)
        {
            _nameInput.text = _player.Name;
            _recordText.text = $"RECORD: {_player.HighScore} pts";
        }
    }

    public void OnPlayButtonClick()
    {
        string playerName = _nameInput.text;
        if (string.IsNullOrEmpty(playerName))
        {
            Debug.LogWarning("El nombre del jugador no puede estar vacío.");
            return;
        }
        if (_player == null)
             _player = new UserProfile(_nameInput.text);
        else
             _player.Name = _nameInput.text;
        
        _saveSystem.SaveUser(_player);
        PlayerPrefs.SetString("PlayerName", playerName);
        SceneManager.LoadScene("GameScene");
    }
    public void OnExitButtonClick()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
