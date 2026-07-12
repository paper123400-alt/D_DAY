using UnityEngine;
using UnityEngine.UI;

public class Gallery : MonoBehaviour
{
    public static Gallery Instance;
    public GameObject Sc;
    public Image Cgview;

    public Image img1;
    public Image img2;
    public Image img3;
    public Image img4;


    public bool cg1 = false;
    public bool cg2 = false;
    public bool cg3 = false;
    public bool cg4 = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void btn1()
    {
        if (cg1 == true)
        {
            Sc.SetActive(true);
            Cgview.sprite = img1.sprite;
        }
    }

    public void btn2()
    {
        if (cg2 == true)
        {
            Sc.SetActive(true);
            Cgview.sprite = img2.sprite;
        }
    }

    public void btn3()
    {
        if (cg3 == true)
        {
            Sc.SetActive(true);
            Cgview.sprite = img2.sprite;
        }
    }

    public void btn4()
    {
        if (cg4 == true)
        {
            Sc.SetActive(true);
            Cgview.sprite = img4.sprite;
        }
    }

    public void Leave()
    {
        Sc.SetActive(false);
    }

}
