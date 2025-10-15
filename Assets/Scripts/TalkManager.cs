using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkManager : MonoBehaviour
{
    Dictionary<int, string[]> talkData;
    Dictionary<int, Sprite> portraitData;

    public Sprite[] portraitArr;

    private void Awake()
    {
        talkData = new Dictionary<int, string[]>();
        portraitData = new Dictionary<int, Sprite>();
        GenerateData();
    }
    
    void GenerateData()
    {
        // Talk Data
        // 레나 : 1000, 다니엘 : 2000
        // Desk : 100, Box : 200
        talkData.Add(1000, new string[] { "안녕?:0", "이곳에 처음 왔구나?:1", "하하 정말 웃기다.:2", "뭐라고?:3"});
        talkData.Add(2000, new string[] { "안녕?:0", "이곳에 처음 왔구나?:1", "하하 정말 웃기다.:2", "뭐라고?:3"});
        talkData.Add(100, new string[] { "오래된 책상인 것 같다." });
        talkData.Add(200, new string[] { "평범한 나무 상자다." });

        // Quest Talk
        talkData.Add(10 + 1000, new string[] {  "어서와.:0",
                                                "이 마을에는 놀라운 전설이 있대.:1",
                                                "오른쪽 호수로 가봐. 다니엘이 기다리고 있어.:1", });
        talkData.Add(11 + 2000, new string[] {  "여어.:0",
                                                "못 보던 얼굴인데?:1",
                                                "호수의 전설이 궁금해서 왔어?:1",
                                                "내 집 근처에 떨어진 동전을 찾아주면 알려줄 수도 있을 것 같아.:3", });
        talkData.Add(20 + 1000, new string[] {  "다니엘의 동전?:1",
                                                "돈을 흘리고 다니면 못 쓰지!:3",
                                                "나중에 루도에게 한마디 해야겠어.:3", });
        talkData.Add(20 + 2000, new string[] {  "찾으면 꼭 좀 가져다줘.:1", });
        talkData.Add(20 + 5000, new string[] {  "근처에서 동전을 찾았다!", });
        talkData.Add(21 + 2000, new string[] {  "엇, 찾아줘서 고마워.:2", });

        portraitData.Add(1000 + 0, portraitArr[0]);
        portraitData.Add(1000 + 1, portraitArr[1]);
        portraitData.Add(1000 + 2, portraitArr[2]);
        portraitData.Add(1000 + 3, portraitArr[3]);
        portraitData.Add(2000 + 0, portraitArr[4]);
        portraitData.Add(2000 + 1, portraitArr[5]);
        portraitData.Add(2000 + 2, portraitArr[6]);
        portraitData.Add(2000 + 3, portraitArr[7]);
    }

    public string GetTalk(int id, int talkIndex) // id = talkData 키 값, 해당 NPC의 대화 순서
    {
        if(!talkData.ContainsKey(id))
        {
            if(!talkData.ContainsKey(id - id % 10))
                return GetTalk(id - id % 100, talkIndex); // Get First Talk
            else
                return GetTalk(id - id % 10, talkIndex); // Get First Quest Talk
        }

        if (talkIndex == talkData[id].Length) // 출력할 대화가 더이상 없으면
            return null;
        else
            return talkData[id][talkIndex]; // 해당되는 talkData[id][talkIndex] 출력
    }

    public Sprite GetPortrait(int id, int portraitIndex)
    {
        return portraitData[id + portraitIndex];
    }
}
