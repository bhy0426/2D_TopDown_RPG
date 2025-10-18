using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TypeEffect : MonoBehaviour
{
    public int CharPerSeconds;
    public GameObject TalkCursor;
    public bool isAnim;

    Text msgText;
    AudioSource audioSource;
    string targetMsg;

    int index;
    float interval;

    private void Awake()
    {
        msgText = GetComponent<Text>();
        audioSource = GetComponent<AudioSource>();
    }

    public void SetMsg(string msg)
    {
        if(isAnim) // Interrupt
        {
            msgText.text = targetMsg;
            CancelInvoke(); // Invoke 함수 종료
            EffectEnd();
        }
        else
        {
            targetMsg = msg;
            EffectStart();
        }
    }

    void EffectStart()
    {
        msgText.text = "";
        index = 0;
        TalkCursor.SetActive(false);

        // Start Animation
        interval = 1.0f / CharPerSeconds;
        Debug.Log(interval);

        isAnim = true;

        Invoke("Effecting", interval); // 1글자가 나오는 딜레이
    }

    void Effecting()
    {
        // End Animation
        if (msgText.text == targetMsg)
        {
            EffectEnd();
            return;
        }

        msgText.text += targetMsg[index];

        // Sound
        if (targetMsg[index] != ' ' || targetMsg[index] != '.') // 공백과 마침표는 사운드 재생 제외
            audioSource.Play();

        index++;
        

        // Recursive
        Invoke("Effecting", interval);
    }

    void EffectEnd()
    {
        isAnim = false;
        TalkCursor.SetActive(true);
    }
}
