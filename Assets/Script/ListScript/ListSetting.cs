using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ListSetting : MonoBehaviour
{
    // 애니메이션 이름들을 저장하는 리스트
    List<string> motionNames = new List<string>();
    AnimationClip[] loadedMotions;

    [Header("UI 요소 연결")]
    public GameObject Button;        // 생성할 버튼 
    public GameObject Target;        
    public RectTransform Content;   

    [Header("텍스트 정보")]
    public TextMeshProUGUI NameText;
    public TextMeshProUGUI FrameText;

    // 로드된 애니메이션 클립들을 순서대로 저장할 리스트
    public List<AnimationClip> motionClips = new List<AnimationClip>();

    void Start()
    {
        AnimationAdd();
    }


    public void AnimationAdd(string path=null)
    {
        // 1. Resources/Motions 폴더 내의 모든 AnimationClip 파일을 배열로 읽어옴
        motionNames.Clear();
        motionClips.Clear();
        if (path == null)
        {
            loadedMotions = Resources.LoadAll<AnimationClip>("Motions");
        }
        else
        {
            loadedMotions = Resources.LoadAll<AnimationClip>(path);
        }


            foreach (var clip in loadedMotions)
            {
                motionNames.Add(clip.name);
                motionClips.Add(clip);
                Debug.Log("로드된 모션 이름: " + clip.name);
            }

        Vector2 size = Content.sizeDelta;
        size.y = motionNames.Count * 60;
        Content.sizeDelta = size;

        foreach (var item in motionNames)
        {
            AddAnimButton(item);
        }
    }




    public void AddAnimButton(string AnimName)
    {
        GameObject TempButton = Instantiate(Button, Target.transform);

        ButtonSetting temp = TempButton.GetComponent<ButtonSetting>();

        temp.ButtonSet(AnimName);

        temp.button.onClick.AddListener(() => ButtonClickEvent(AnimName));
    }

    void ButtonClickEvent(string EventName)
    {
        // 리스트에서 클릭된 애니메이션의 인덱스(번호)를 찾음
        int index = motionNames.IndexOf(EventName);

        // ScriptManager 내에 구현된 drawHeatmapV2_s에서 애님 실행
        ScriptManager.drawHeatmapV2_s.PlayAnimationWithCSV(EventName, motionClips[index]);
    }
}