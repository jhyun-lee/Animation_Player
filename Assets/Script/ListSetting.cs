using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ListSetting : MonoBehaviour
{
    
    List<string> motionNames = new List<string>();
    AnimationClip[] loadedMotions;

    public GameObject Button;
    public GameObject Target;
    public RectTransform Content;

    public TextMeshProUGUI NameText;
    public TextMeshProUGUI FrameText;

    public List<AnimationClip> motionClips = new List<AnimationClip>();

    void Start()
    {
        loadedMotions = Resources.LoadAll<AnimationClip>("Motions");  // Resources/Motions ���� ��� �ִϸ��̼�
        foreach (var clip in loadedMotions)
        {
            motionNames.Add(clip.name);
            motionClips.Add(clip);
            Debug.Log("�ε�� ��� �̸�: " + clip.name);
        }

        Vector2 size = Content.sizeDelta;
        size.y = motionNames.Count*60;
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
        int index = motionNames.IndexOf(EventName);
        ScriptManager.drawHeatmapV2_s.PlayAnimationWithCSV(EventName, motionClips[index]);
    }



}