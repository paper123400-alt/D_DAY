using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public GameObject panel;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            panel.SetActive(true);
        }
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void Gallery()
    {
        SceneManager.LoadScene("Gallery");
    }

    public void NewGame()
    {
        SceneManager.LoadScene("MainBG");
    }


    public void Close()
    {
        panel.SetActive(false);
    }
}
