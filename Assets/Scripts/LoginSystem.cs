using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class LoginSystem : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;

    public void ResetData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("ALL ACCOUNTS DELETED!");
    }

    public void Register()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (!Regex.IsMatch(username, "^[a-zA-Z]+$"))
        {
            Debug.Log("Invalid username!");
            return;
        }

        if (password.Length < 4)
        {
            Debug.Log("Password too short!");
            return;
        }

        string userKey = "user_" + username;

        if (PlayerPrefs.HasKey(userKey))
        {
            Debug.Log("Account already exists!");
            return;
        }

        PlayerPrefs.SetString(userKey, password);
        PlayerPrefs.Save();

        Debug.Log("Registration successful!");
    }

    public void Login()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        string userKey = "user_" + username;

        if (!PlayerPrefs.HasKey(userKey))
        {
            Debug.Log("Account not found!");
            return;
        }

        string savedPass = PlayerPrefs.GetString(userKey);

        if (savedPass != password)
        {
            Debug.Log("Incorrect password!");
            return;
        }

        PlayerPrefs.SetString("CurrentUser", username);
        PlayerPrefs.Save();

        string characterKey = "Character_" + username;

        if (PlayerPrefs.HasKey(characterKey))
        {
            Debug.Log("Character found. Loading game...");
            SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.Log("Create your character.");
            SceneManager.LoadScene("CharacterSelect");
        }
    }
}