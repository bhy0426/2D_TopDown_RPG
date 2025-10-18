using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TalkManager talkManager;
    public QuestManager questManager;
    public Animator talkPanel;
    public Animator portraitAnim;
    public Image portraitImg;
    public Sprite prevPortrait;
    public TypeEffect talk;
    public Text questText;
    public Text npcName;
    public GameObject menuSet;
    public GameObject scanObject;
    public GameObject player;
    public bool isAction;
    public int talkIndex;

    void Start()
    {
        GameLoad();
        questText.text = questManager.CheckQuest();
    }
    void Update()
    {
        // Sub Menu
        if (Input.GetButtonDown("Cancel")) // ESC키로 서브메뉴 켜고 끄기 가능
        {
            SubMenuActive();
        }
    }

    public void SubMenuActive()
    {
        if (menuSet.activeSelf)
            menuSet.SetActive(false);
        else
            menuSet.SetActive(true);
    }


    public void Action(GameObject scanObj)
    {
        // Get Current Object
        scanObject = scanObj;
        ObjData objData = scanObj.GetComponent<ObjData>();

        // Change Npc Name
        if (objData.isNpc) // NPC가 맞으면 이름 변경
            npcName.text = scanObj.name;
        else
            npcName.text = ""; // 아니면 공백

        Talk(objData.id, objData.isNpc);

        // Visible Talk for Action
        talkPanel.SetBool("isShow", isAction);
    }

    void Talk(int id, bool isNpc) // 오브젝트 고유 id, npc 여부
    {
        // Set Talk Data
        int questTalkIndex = 0;
        string talkData = "";

        if (talk.isAnim) // 이미 애니메이션이 실행중이면 다음 텍스트로 넘어가지 않고 Talk 함수 종료, 다시 액션을 받으면 isAnim이 false기 때문에 다음 텍스트로 넘어감
        {
            talk.SetMsg("");
            return;
        }
        else
        {
            questTalkIndex = questManager.GetQuestTalkIndex(id); // 다음 텍스트로 넘어감
            talkData = talkManager.GetTalk(id + questTalkIndex, talkIndex); // 퀘스트 번호 + NPC id = 퀘스트 대화 데이터 id <- talkData 키 값
        }
        // End Talk
        if (talkData == null)
        {
            isAction = false;
            talkIndex = 0;
            questText.text = questManager.CheckQuest(id); // 만약 npc id가 현재 진행중인 퀘스트의 대화순서에 해당하는 npc id와 같을 때 ex) 1번 퀘스트 1번째 대화 npc
            return;
        }
            
        // Continue Talk
        if(isNpc)
        {
            talk.SetMsg(talkData.Split(':')[0]);

            // Show Portrait
            portraitImg.sprite = talkManager.GetPortrait(id, int.Parse(talkData.Split(':')[1]));
            portraitImg.color = new Color(1, 1, 1, 1);
            // Animation Portrait
            if(prevPortrait != portraitImg.sprite)
            {
                portraitAnim.SetTrigger("doEffect");
                prevPortrait = portraitImg.sprite;
            }  
        }
        else
        {
            talk.SetMsg(talkData);

            portraitImg.color = new Color(1, 1, 1, 0);
        }

        isAction = true;
        talkIndex++;
    }

    public void GameSave()
    {
        // 저장해야 할 변수들
        // player.x, player.y
        // questId, questActionIndex

        PlayerPrefs.SetFloat("PlayerX", player.transform.position.x);
        PlayerPrefs.SetFloat("PlayerY", player.transform.position.y);
        PlayerPrefs.SetInt("questId", questManager.questId);
        PlayerPrefs.SetInt("questActionIndex", questManager.questActionIndex);
        PlayerPrefs.Save();

        menuSet.SetActive(false);
    }

    public void GameLoad()
    {
        if (!PlayerPrefs.HasKey("PlayerX")) // 저장한 적이 없으면 불러오지 않기
            return;

        float x = PlayerPrefs.GetFloat("PlayerX");
        float y = PlayerPrefs.GetFloat("PlayerY");
        int questId = PlayerPrefs.GetInt("questId");
        int questActionIndex = PlayerPrefs.GetInt("questActionIndex");

        player.transform.position = new Vector3(x, y, 0);
        questManager.questId = questId;
        questManager.questActionIndex = questActionIndex;
        questManager.ControlObject(); // 퀘스트에 맞는 오브젝트 불러오기
    }

    public void GameExit()
    {
        Application.Quit(); // 에디터에서 실행되지 않음
    }

    
}
