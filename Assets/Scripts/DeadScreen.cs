using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadScreen : MonoBehaviour
{
    public GameObject target;
    static GameObject deadu;
        void Start()
    {
        deadu = target;
        deadu.SetActive(false);
    }


    async static public void DeadBro()
    {
        deadu.SetActive(true);
        await Awaitable.WaitForSecondsAsync(1.5f);
        Stalker.can_move = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
