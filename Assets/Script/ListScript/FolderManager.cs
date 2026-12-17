using UnityEngine;
using System.Collections.Generic;

public class FolderManager : MonoBehaviour
{
    public ListSetting animationListScript; // 애니메이션 리스트 스크립트 참조
    public GameObject folderButtonPrefab;   // 폴더 버튼 프리팹
    public Transform folderPanelTarget;     // 폴더 버튼이 생성될 부모 오브젝트

    // Resources/Motions 내부에 있는 실제 폴더 이름들을 인스펙터에서 적어줍니다.
    public string[] folderNames = { "Walking", "Action", "Idle", "Door" };

    void Start()
    {
        CreateFolderButtons();
    }

    void CreateFolderButtons()
    {
        foreach (string folder in folderNames)
        {
            GameObject btnObj = Instantiate(folderButtonPrefab, folderPanelTarget);
            ButtonSetting btnSetting = btnObj.GetComponent<ButtonSetting>();

            btnSetting.ButtonSet(folder);
            btnSetting.button.onClick.AddListener(() => OnFolderClicked(folder));
        }
    }

    void OnFolderClicked(string folderName)
    {
        // 애니메이션 리스트 스크립트에게 "Motions/폴더명" 경로를 로드하라고 명령
        animationListScript.AnimationAdd("Motions/" + folderName);
    }
}