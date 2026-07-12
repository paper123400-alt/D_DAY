using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public void leave()
    {
        SceneManager.LoadScene("Intro");
    }
}
