using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TalkManager talkManager;
    public QuestManager questManager;
    public GameObject talkPanel;
    public Image portraitImg;
    public Text talkText;
    public GameObject scanObject;
    public bool isAction;
    public int talkIndex;

    void Start()
    {
        Debug.Log(questManager.CheckQuest());    
    }

    public void Action(GameObject scanObj)
    {
        scanObject = scanObj;
        ObjData objData = scanObj.GetComponent<ObjData>();
        Talk(objData.id, objData.isNpc);

        talkPanel.SetActive(isAction);
    }

    void Talk(int id, bool isNpc) // 오브젝트 고유 id, npc 여부
    {
        // Set Talk Data
        int questTalkIndex = questManager.GetQuestTalkIndex(id); // 
        string talkData = talkManager.GetTalk(id + questTalkIndex, talkIndex); // 퀘스트 번호 + NPC id = 퀘스트 대화 데이터 id <- talkData 키 값
        
        // End Talk
        if (talkData == null)
        {
            isAction = false;
            talkIndex = 0;
            Debug.Log(questManager.CheckQuest(id)); // 만약 npc id가 현재 진행중인 퀘스트의 대화순서에 해당하는 npc id와 같을 때 ex) 1번 퀘스트 1번째 대화 npc
            return;
        }
            
        // Continue Talk
        if(isNpc)
        {
            talkText.text = talkData.Split(':')[0];

            portraitImg.sprite = talkManager.GetPortrait(id, int.Parse(talkData.Split(':')[1]));
            portraitImg.color = new Color(1, 1, 1, 1);
        }
        else
        {
            talkText.text = talkData;

            portraitImg.color = new Color(1, 1, 1, 0);
        }

        isAction = true;
        talkIndex++;
    }
}
