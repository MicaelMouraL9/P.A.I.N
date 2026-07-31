using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI playerNameText;

    void Start()
    {
        string playerName = PlayerPrefs.GetString("username");
        int character;

        Debug.Log("Player: " + playerName);
        playerName = PlayerPrefs.GetString("username");
        character = PlayerPrefs.GetInt("Character");

        if (playerNameText != null)
        {
            playerNameText.text = "Player: " + playerName;
        }
    }
}

