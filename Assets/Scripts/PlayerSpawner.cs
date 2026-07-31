using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject character1Male;
    public GameObject character1Female;
    public GameObject character2Male;
    public GameObject character2Female;

    [Header("Spawn")]
    public Transform spawnPoint;

    private void Start()
    {
        SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        string currentUser =
            PlayerPrefs.GetString("CurrentUser");

        if (string.IsNullOrEmpty(currentUser))
        {
            Debug.LogError("No logged user.");
            return;
        }

        string characterKey =
            "Character_" + currentUser;

        string genderKey =
            "Gender_" + currentUser;

        if (!PlayerPrefs.HasKey(characterKey))
        {
            Debug.LogError("Character not found.");
            return;
        }

        int character =
            PlayerPrefs.GetInt(characterKey);

        string gender =
            PlayerPrefs.GetString(genderKey);

        GameObject playerPrefab = null;

        if (character == 0)
        {
            playerPrefab =
                gender == "Male"
                ? character1Male
                : character1Female;
        }
        else if (character == 1)
        {
            playerPrefab =
                gender == "Male"
                ? character2Male
                : character2Female;
        }

        if (playerPrefab == null)
        {
            Debug.LogError("Prefab not configured.");
            return;
        }

        Instantiate(
            playerPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        Debug.Log(
            $"Player loaded: {currentUser} | Character {character} | {gender}"
        );
    }
}