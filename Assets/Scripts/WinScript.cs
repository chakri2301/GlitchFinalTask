using UnityEngine;
using UnityEngine.UI;

public class WinScript : MonoBehaviour
{
    public Text score;
    void Start()
    {
        score.text = "Stars: " + GameManagerScript.Instance.starsCollcted + "\n" + "Coins: " + GameManagerScript.Instance.coinsCollected;
    }
}
