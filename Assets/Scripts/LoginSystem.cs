using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class LoginSystem : MonoBehaviour
{
    public void ResetData()
    {
        Debug.Log("BOTÃO CLICADO"); // 👈 teste
        PlayerPrefs.DeleteAll();            
        PlayerPrefs.Save();
    }

    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;

    public void Register()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        // Validar nome (apenas letras)
        if (!Regex.IsMatch(username, "^[a-zA-Z]+$"))
        {
            Debug.Log("Invalid name!");
            return;
        }

        // Validar senha
        if (password.Length < 4)
        {
            Debug.Log("Too shorty!");
            return;
        }

        // Verificar se já existe usuário
        if (PlayerPrefs.HasKey("username"))
        {
            Debug.Log("Existent account!");
            return;
        }

        // Salvar dados
        PlayerPrefs.SetString("username", username);
        PlayerPrefs.SetString("password", password);

        PlayerPrefs.Save();

        Debug.Log("Registration completed successfully!");
    }

    public void Login()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        // Verificar se existe conta
        if (!PlayerPrefs.HasKey("username"))
        {
            Debug.Log("No account found!");
            return;
        }

        string savedUser = PlayerPrefs.GetString("username");
        string savedPass = PlayerPrefs.GetString("password");

        if (username == savedUser && password == savedPass)
        {
            Debug.Log("Login sucefully!");

            // 🔍 Verificar se já tem personagem salvo
            if (PlayerPrefs.HasKey("Character"))
            {
                Debug.Log("Loading game...");
                SceneManager.LoadScene("GameScene");
            }
        else
        {
            Debug.Log("Create a character.");
            SceneManager.LoadScene("CharacterSelect");
        }
        }
        else
        {
            Debug.Log("Username or Password incorrect!");
        }
    }
}