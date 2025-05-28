using UnityEngine;

public class PlayerSwitcher : MonoBehaviour
{
    public GameObject[] players; // Assign your 3 players
    private int currentIndex = 0;

    void Start()
    {
        SetActivePlayer(currentIndex, teleport: false); // First one stays where placed
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            int nextIndex = (currentIndex + 1) % players.Length;
            SetActivePlayer(nextIndex, teleport: true);
        }
    }

    void SetActivePlayer(int index, bool teleport)
    {
        if (teleport)
        {
            // Move the new player to the current player's position
            players[index].transform.position = players[currentIndex].transform.position;
        }

        // Deactivate all players except the one we're switching to
        for (int i = 0; i < players.Length; i++)
        {
            players[i].SetActive(i == index);
        }

        currentIndex = index;
    }
}
