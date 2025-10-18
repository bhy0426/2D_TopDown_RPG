using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class QuestManager : MonoBehaviour
{
    public int questId;
    public int questActionIndex; // 퀘스트 대화순서 변수
    public GameObject[] questObject;

    Dictionary<int, QuestData> questList;

    private void Start()
    {
        questList = new Dictionary<int, QuestData>();
        GenerateData();
    }

    private void GenerateData() // QuestList에 퀘스트 아이디와 이름, 관련 NPC 저장
    {
        questList.Add(10, new QuestData("마을 사람들과 대화하기.",
                                            new int[] { 1000, 2000 })); // QuestData() 생성자를 이용하여 구조체 필드 값 대입
        questList.Add(20, new QuestData("루도의 동전 찾아주기.",
                                            new int[] { 5000, 2000 }));
        questList.Add(30, new QuestData("퀘스트 올 클리어!",
                                            new int[] { 0 }));
    }

    public int GetQuestTalkIndex(int id) // NPC 고유 id를 받고 퀘스트 번호를 반환
    {
        return questId + questActionIndex;
    }

    public string CheckQuest(int id) // 현재 NPC와 마지막 대화가 끝이 났을 때 호출, 단 현재 퀘스트의 대화 순서에 해당하는 npc의 id와 같을 때만
    {
        // Next Talk Target
        if (id == questList[questId].npcId[questActionIndex])
            questActionIndex++;

        // Control Quest Object
        ControlObject();

        // Talk Complete & Next Quest
        if (questActionIndex == questList[questId].npcId.Length) // 만약 questActionIndex가 questList[questId].npc 배열의 길이에 해당될 때 NextQuest() 호출
        {                                                  // 퀘스트 대화 순서가 끝에 도달했을 때 퀘스트 번호 증가
            NextQuest();
        }
        
        // Return Quest Name
        return questList[questId].questName; // 다음 퀘스트 이름 반환
    }
    public string CheckQuest()
    {
        // Return Quest Name
        return questList[questId].questName; // 다음 퀘스트 이름 반환
    }

    void NextQuest()
    {
        questId += 10; // 다음 퀘스트 번호로 증가
        questActionIndex = 0; // 대화 순서 초기화
    }

    public void ControlObject()
    {
        switch(questId)
        {
            case 10:
                if(questActionIndex == 2)
                    questObject[0].SetActive(true); // 동전 active
                break;
            case 20:
                if(questActionIndex == 0)
                    questObject[0].SetActive(true);
                if (questActionIndex == 1)
                    questObject[0].SetActive(false); // 동전 deactive
                break;
        }
    }
}
