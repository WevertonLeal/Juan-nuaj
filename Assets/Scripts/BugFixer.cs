using UnityEngine;
using UnityEngine.SceneManagement;

public class BugFixer : MonoBehaviour
{
    public string nextWorld = "World1";

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Stalker.can_move = false;
            SceneManager.LoadScene(nextWorld);
        }
    }
}
