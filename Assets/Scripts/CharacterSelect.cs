using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterSelect : MonoBehaviour
{
    [Header("Botões Personagem")]
    public Button character1Button;
    public Button character2Button;

    [Header("Botões Gênero")]
    public Button maleButton;
    public Button femaleButton;

    [Header("Visual Character 1")]
    public GameObject character1Male;
    public GameObject character1Female;

    [Header("Visual Character 2")]
    public GameObject character2Male;
    public GameObject character2Female;

    private int selectedCharacter = -1;
    private string selectedGender = "Male";

    private Color normalColor = Color.white;
    private Color selectedColor = Color.green;

    private void Start()
    {
        ResetVisuals();

        // Define Masculino como padrão
        SelectGender("Male");
    }

    private void ResetVisuals()
    {
        // Mostrar versões masculinas inicialmente
        character1Male.SetActive(true);
        character1Female.SetActive(false);

        character2Male.SetActive(true);
        character2Female.SetActive(false);

        // Resetar cores
        character1Button.image.color = normalColor;
        character2Button.image.color = normalColor;

        maleButton.image.color = normalColor;
        femaleButton.image.color = normalColor;
    }

    public void SelectCharacter(int characterIndex)
    {
        selectedCharacter = characterIndex;

        character1Button.image.color = normalColor;
        character2Button.image.color = normalColor;

        if (characterIndex == 0)
        {
            character1Button.image.color = selectedColor;
        }
        else if (characterIndex == 1)
        {
            character2Button.image.color = selectedColor;
        }

        Debug.Log("Personagem selecionado: " + characterIndex);
    }

    public void SelectGender(string gender)
    {
        selectedGender = gender;

        maleButton.image.color = normalColor;
        femaleButton.image.color = normalColor;

        if (gender == "Male")
        {
            maleButton.image.color = selectedColor;
        }
        else
        {
            femaleButton.image.color = selectedColor;
        }

        UpdateCharacterVisuals();

        Debug.Log("Gênero selecionado: " + gender);
    }

    private void UpdateCharacterVisuals()
    {
        if (selectedGender == "Male")
        {
            character1Male.SetActive(true);
            character1Female.SetActive(false);

            character2Male.SetActive(true);
            character2Female.SetActive(false);
        }
        else
        {
            character1Male.SetActive(false);
            character1Female.SetActive(true);

            character2Male.SetActive(false);
            character2Female.SetActive(true);
        }
    }

    public void ContinueGame()
    {
        if (selectedCharacter == -1)
        {
            Debug.Log("Pick a Class!");
            return;
        }

        string currentUser =
            PlayerPrefs.GetString("CurrentUser");

        if (string.IsNullOrEmpty(currentUser))
        {
            Debug.LogError("No logged user.");
            return;
        }

        // Salva personagem da conta
        PlayerPrefs.SetInt(
            "Character_" + currentUser,
            selectedCharacter
        );

        // Salva gênero da conta
        PlayerPrefs.SetString(
            "Gender_" + currentUser,
            selectedGender
        );

        PlayerPrefs.Save();

        Debug.Log("Character Saved!");

        SceneManager.LoadScene("GameScene");
    }
}