using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultController : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _playerNameText;
    [SerializeField] private GameObject[] _stars;

    private UnitySaveSystem _saveSystem;
    private UserProfile _player;

    void Start()
    {
        _saveSystem = new UnitySaveSystem();
        _player = _saveSystem.LoadUser();

        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        _scoreText.text = $"Puntaje Final: {finalScore} pts";

        if (_player != null)
        {
            _playerNameText.text = $"Jugador: {_player.Name}";
            _player.UpdateHighScore(finalScore);
            _saveSystem.SaveUser(_player);
        }
        // 1 estrella: 80+ pts
        // 2 estrellas: 150+ pts  
        // 3 estrellas: 210+ pts
        int starsEarned = finalScore >= 210 ? 3 : finalScore >= 150 ? 2 : finalScore >= 80 ? 1 : 0;
        for (int i = 0; i < _stars.Length; i++)
        {
           _stars[i].SetActive(i < starsEarned);
        }
    }

    public void OnMenuButtonClick()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
