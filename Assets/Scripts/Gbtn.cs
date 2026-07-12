using UnityEngine;
using UnityEngine.UI;

public class Gbtn : MonoBehaviour
{

    public Button btn1;
    public Button btn2;
    public Button btn3;
    public Button btn4;

    private void Awake()
    {
        if (Gallery.Instance.cg1 == true)
        {
            btn1.image.color = Color.white;
        }
        else if (Gallery.Instance.cg2 == true)
        {
            btn2.image.color = Color.white;
        }
        else if (Gallery.Instance.cg3 == true)
        {
            btn3.image.color = Color.white;
        }
        else if (Gallery.Instance.cg4 == true)
        {
            btn4.image.color = Color.white;
        }
    }
}
