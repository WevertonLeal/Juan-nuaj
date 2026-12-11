using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class End : MonoBehaviour
{
    float timer = 5f;
    public Button end;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        end.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
        
        end.gameObject.SetActive(true);
            end.Select();
        }
    }

        public void BtnStart()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
