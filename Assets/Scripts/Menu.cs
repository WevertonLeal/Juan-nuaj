using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Menu : MonoBehaviour
{
    public Button btnGo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        btnGo.Select();
    }

    public void BtnStart()
    {
        SceneManager.LoadScene("Test");
    }

    public void BtnEnd()
    {
        print("I Quit");
        Application.Quit();
    }
}
