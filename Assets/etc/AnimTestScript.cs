using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnimTestScript : MonoBehaviour
{
    public Animator animator;

    public string[] animNames;

    public GameObject buttonPrefab;
    public Transform buttonPanel;

    void Start()
    {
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

        if (state.IsName(animName))
        {
            Debug.Log($"'{animName}' 재생중임.");
            return;
        }

        // �ƴϸ� ��� + �߰� ��� ����
        animator.Play(animName);
        Debug.Log($" '{animName}' ��� ����!");

        RunExtraFeature(animName);
    }

    void RunExtraFeature(string animName)
    {
        // ���⿡ csv �ε�, ������ �ٲٱ� �� ��� �߰�
        Debug.Log($"{animName} �� �����Ǵ� �߰� ��� ����!");
    }
}
