using UnityEngine;
using UnityEngine.SceneManagement; // Allows scene management for transitioning between levels.

public class DoorManger : MonoBehaviour
{
    public int lvlNumber;
    public string lobbyScene = "LOBBY";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("mainPlayer") || other.CompareTag("Player"))
        {
            //GameManager.Instance.CompleteLvl(lvlNumber);
            SceneManager.LoadScene(lobbyScene);
        }
    }
}