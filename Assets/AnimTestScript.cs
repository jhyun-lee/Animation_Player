using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnimTestScript : MonoBehaviour
{
    public Animator animator;

    // 애니메이션 이름들
    public string[] animNames;

    // 버튼 프리팹과 부모 오브젝트
    public GameObject buttonPrefab;
    public Transform buttonPanel;

    void Start()
    {
        // 애니메이션 개수만큼 버튼 만들기
        foreach (string animName in animNames)
        {
            
            GameObject btnObj = Instantiate(buttonPrefab, buttonPanel);
            Button btn = btnObj.GetComponent<Button>();
            Text btnText = btnObj.GetComponentInChildren<Text>();
            btnText.text = animName;

            btn.onClick.AddListener(() => PlayIfNotPlaying(animName));
        }
    }

    void PlayIfNotPlaying(string animName)
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        // 이미 같은 애니메이션이면 무시
        if (state.IsName(animName))
        {
            Debug.Log($"▶ '{animName}' 애니메이션은 이미 재생 중입니다.");
            return;
        }

        // 아니면 재생 + 추가 기능 실행
        animator.Play(animName);
        Debug.Log($" '{animName}' 재생 시작!");

        RunExtraFeature(animName);
    }

    void RunExtraFeature(string animName)
    {
        // 여기에 csv 로딩, 데이터 바꾸기 등 기능 추가
        Debug.Log($"{animName} 에 대응되는 추가 기능 실행!");
    }
}
