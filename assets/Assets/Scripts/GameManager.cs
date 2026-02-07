using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Fix 1: Added this so SceneManager works

public class GameManager : MonoBehaviour
{
	public static GameManager instance;

	[SerializeField] private GameObject _gameOverCanvas;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}

		Time.timeScale = 1f;
	}

	public void Gameover()
	{
		_gameOverCanvas.SetActive(true);

		Time.timeScale = 0f;
	}

	public void RestartGame()
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}
}