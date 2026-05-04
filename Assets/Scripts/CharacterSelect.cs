using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Text.RegularExpressions;

public class CharacterSelect : MonoBehaviour
{
    [Header("Botões Personagem")]
    public Button character1Button;
    public Button character2Button;

    [Header("Botões Gênero")]
    public Button maleButton;
    public Button femaleButton;

    [Header("Sprites Character 1")]
    public GameObject character1Male;
    public GameObject character1Female;

    [Header("Sprites Character 2")]
    public GameObject character2Male;
    public GameObject character2Female;

    private int selectedCharacter = -1;
    private string selectedGender = "";

    private Color normalColor = Color.white;
    private Color selectedColor = Color.green;

    void Start()
    {
        // Estado inicial (opcional)
        ResetVisuals();
    }

    // Reset visual inicial
    void ResetVisuals()
    {
        character1Male.SetActive(true);
        character1Female.SetActive(false);

        character2Male.SetActive(true);
        character2Female.SetActive(false);

        character1Button.image.color = normalColor;
        character2Button.image.color = normalColor;

        maleButton.image.color = normalColor;
        femaleButton.image.color = normalColor;
    }

    // Selecionar personagem
    public void SelectCharacter(int characterIndex)
    {
        selectedCharacter = characterIndex;

        // Reset cor
        character1Button.image.color = normalColor;
        character2Button.image.color = normalColor;

        // Destacar selecionado
        if (characterIndex == 0)
            character1Button.image.color = selectedColor;
        else
            character2Button.image.color = selectedColor;

        Debug.Log("Personagem: " + selectedCharacter);
    }

    // Selecionar gênero
    public void SelectGender(string gender)
    {
        selectedGender = gender;

        // Reset cor
        maleButton.image.color = normalColor;
        femaleButton.image.color = normalColor;

        // Destacar botão
        if (gender == "Male")
            maleButton.image.color = selectedColor;
        else
            femaleButton.image.color = selectedColor;

        // Atualizar sprites
        UpdateCharacters();

        Debug.Log("Gênero: " + selectedGender);
    }

    // Atualizar sprites conforme gênero
    void UpdateCharacters()
    {
        if (selectedGender == "Male")
        {
            character1Male.SetActive(true);
            character1Female.SetActive(false);

            character2Male.SetActive(true);
            character2Female.SetActive(false);
        }
        else if (selectedGender == "Female")
        {
            character1Male.SetActive(false);
            character1Female.SetActive(true);

            character2Male.SetActive(false);
            character2Female.SetActive(true);
        }
    }

    // Continuar para o jogo
    public void ContinueGame()
    {
        // Verificar personagem
        if (selectedCharacter == -1)
        {
            Debug.Log("Pick a Class!");
            return;
        }

        // Verificar gênero
        if (selectedGender == "")
        {
            Debug.Log("Select a Gender!");
            return;
        }

        // Salvar dados
        PlayerPrefs.SetInt("Character", selectedCharacter);
        PlayerPrefs.SetString("Gender", selectedGender);

        PlayerPrefs.Save();

        Debug.Log("Saved!");

        // Ir para o jogo
        SceneManager.LoadScene("GameScene");
    }
}