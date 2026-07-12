using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class IntroScript : MonoBehaviour
{
    public Volume gv;
    private Bloom bloom;

    private void Start()
    {
        gv.profile.TryGet(out bloom);
        StartCoroutine(Glow());
    }

    

    IEnumerator Glow()
    {
        yield return new WaitForSeconds(3.6f);
        
        for (int i = 0;i<20;i++)
        {
            bloom.intensity.value += 0.5f;
            yield return new WaitForSeconds(0.03f);
        }
        for (int i=0;i<20;i++)
        {
            bloom.intensity.value -= 0.5f;
            yield return new WaitForSeconds(0.03f);
        }

        bloom.intensity.value = 0.5f;
        
    }

}
