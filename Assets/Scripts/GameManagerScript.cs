using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript Instance;
    public static float mouseSensitivity = 10f;
    public int starsCollcted = 0;
    public int coinsCollected = 0;
    public Slider mouseSlider;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
        }
    }
    public void StartLevel(int id)
    {
        if (mouseSlider != null)
        {
            mouseSensitivity = mouseSlider.value;
        }
        SceneManager.LoadScene(id);
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
