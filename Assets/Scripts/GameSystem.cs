using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEditor;

public class GameSystem : MonoBehaviour
{
    public Gallery gal;

    public DialogueData[] chapter;
    public TMP_InputField plrNameinput;

    public BGMManager bgmManager;
    public AudioSource bgmSource;
    public AudioSource sfxsource;
    public GameObject choicepanel;

    public TMP_Text nameText;
    public TMP_Text dialogText;

    public GameObject panel;
    public GameObject glow;
    public GameObject glow2;
    public GameObject EndingPanel;

    public GameObject YJScene;
    public GameObject ARScene;

    public Image backgroundImage;
    public Image chrImage;

    public Sprite cg1;
    public Sprite cg2;
    public Sprite cg3;
    public Sprite cg4;

    public Animator bganimator;
    public Animator chranimator;
    public Animator panelanimator;
    public Animator EndingAnimator;

    public GameObject NameSettingFrame;
    public GameObject SettingFrame;

    public float typespeed = 0.1f;

    private Coroutine typing;
    private bool istyping = false;

    public static string plrName;

    private bool cant = false;
    private bool choice = false;

    private int CurrentChapter = 0;

    int CurrentIndex = 0;
    int CurrentIndex2 = 0;

    public void MakeName()
    {

        if (string.IsNullOrWhiteSpace(plrNameinput.text))
        {
            plrName = "주인공";
        }
        else
        {
            plrName = plrNameinput.text;
        }

        glow.SetActive(false);
        Destroy(NameSettingFrame);
        StartCoroutine(ANIM());
        bgmManager.PlayBGM(bgmManager.introBGM);

        panel.SetActive(true);
    }

    private void Awake()
    {
        panel.SetActive(false);
    }

    DialogueData CurrentDialogue()
    {
        return chapter[CurrentChapter];
    }

    private void Update()
    {
        if (choice == false && Input.GetMouseButtonDown(0) && !string.IsNullOrWhiteSpace(plrNameinput.text) && cant == true)
        {
            NextDialog();
        }
        else if (choice == false && Input.GetKeyDown(KeyCode.Space) && !string.IsNullOrWhiteSpace(plrNameinput.text) && cant == true)
        {
            NextDialog();
        }
        else if (choice == false && Input.GetKeyDown(KeyCode.Tab))
        {
            NextDialog();
        }

        
    }

    IEnumerator Type(string text) 
    {
        istyping = true;
        cant = false;

        dialogText.text = "";

        foreach(char c in text)
        {
            dialogText.text += c;

            yield return new WaitForSeconds(typespeed);
        }

        istyping = false;
        cant = true;
    }



    IEnumerator ANIM()
    {
        
        yield return new WaitForSeconds(1f);
        ShowDialog();
    }



    void ShowDialog() //대화창 보여주는 함수
    {
        Debug.Log(gal);

        DialogueLine line = CurrentDialogue().lines[CurrentIndex];

        if (line.choice == true)
        {
            choicepanel.SetActive(true);
            choice = true;
        }
        
        if (line.Ending == true)
        {
            YJScene.SetActive(false);
            ARScene.SetActive(false);
            EndingPanel.SetActive(true);
        }
        if (CurrentChapter == 4 && line.cutscene)
        {
            sfxsource.Stop();
            YJScene.SetActive(true);
        }
        if (CurrentChapter == 5 && line.cutscene)
        {
            sfxsource.Stop();
            ARScene.SetActive(true);
        }

        nameText.text =
            line.speaker.Replace("[player]", plrName);

        if (!string.IsNullOrEmpty(line.bgTrigger))
            bganimator.SetTrigger(line.bgTrigger);

        if (!string.IsNullOrEmpty(line.chrTrigger))
            chranimator.SetTrigger(line.chrTrigger);

        if (!string.IsNullOrEmpty(line.panelTrigger))
            panelanimator.SetTrigger(line.panelTrigger);

        glow.SetActive(line.bloom);


        if (line.SFX != null)
        {
            bgmManager.PlaySFX(line.SFX);
        }
        
        if (line.BGM != null)
        {
            bgmManager.PlayBGM(line.BGM);
        }
        
        if (line.panel == true)
        {
            panel.SetActive(false);
        }
        else
        {
            panel.SetActive(true);
        }

        if (line.audio_OFF == true)
        {
            bgmManager.FadeOut();
        }
        else if (line.audio_ON == true)
        {
            bgmSource.Play();
        }

        if (line.background == cg1)
        {
            gal.cg1 = true;
        }
        else if (line.background == cg2)
        {
            gal.cg2 = true;
        }
        else if (line.background == cg3)
        {
            gal.cg3 = true;
        }
        else if (line.background == cg4)
        {
            gal.cg4 = true;
        }


        nameText.color = line.NameColor;
        dialogText.color = line.dialogColor;

        string text_d =
            line.dialogue.Replace("[player]", plrName);

        if (typing != null)
            StopCoroutine(typing);

        typing = StartCoroutine(Type(text_d));

        if (line.background != null)
            backgroundImage.sprite = line.background;

        if (line.character != null)
        {
            chrImage.enabled = true;
            chrImage.sprite = line.character;
        }
        else
        {
            chrImage.enabled = false;
        }
    }

    void NextDialog() //다음 대화로 넘어가는 함수
    {

            CurrentIndex++;

        if (CurrentIndex >= CurrentDialogue().lines.Length)
            {
                Debug.Log("다음 챕터");
                NewChapter();
                return;
            }
            ShowDialog();

    }

    void NewChapter() //대화가 끝났을 때 새로운 챕터로 넘어가는 함수
    {
        CurrentChapter++;
        CurrentIndex = 0;

        if (CurrentChapter >= chapter.Length)
        {

        }

        ShowDialog();
    }

    public void choiceYJ()
    {
        choice = false;
        choicepanel.SetActive(false);

        CurrentChapter = 4;
        CurrentIndex = 0;
        ShowDialog();
    }

    public void choiceAR()
    {
        choice = false;
        choicepanel.SetActive(false);

        CurrentChapter = 5;
        CurrentIndex = 0;
        ShowDialog();
    }

}

    
