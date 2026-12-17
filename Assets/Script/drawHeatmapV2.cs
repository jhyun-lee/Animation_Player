using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class drawHeatmapV2 : MonoBehaviour
{
    [Header("시각화 요소")]
    public Material[] materials;        // 신체 각 부위에 적용된 머티리얼들
    public Image[] Images;              // UI 상의 신체 부위 아이콘들
    public Animator anim;               // 캐릭터의 애니메이터
    public Color[] colors;              // 부위별 강조 색상 배열
    public GameObject Body;             

    [Header("데이터 및 제어")]
    private List<Dictionary<string, object>> csvdata; // CSV에서 읽어온 프레임별 데이터 리스트

    private List<Dictionary<string, object>> csvContactData;

    int frame = 0;                      
    int frameLength = 1000;              
    private bool isPlaying = false;     

    public AnimatorOverrideController overrideController; 

    // CSV 데이터에서 찾을 신체 부위 컬럼 이름 리스트
    private string[] headerList = {"BACK","LUARM","LLARM","LHAND","RUARM",
                                    "RLARM","RHAND","LULEG","LLLEG","LFOOT",
                                    "RULEG","RLLEG","RFOOT","HIP","LKNEE",
                                    "RKNEE","LELBOW","RELBOW"
                                    };

    void Start()
    {
        Application.targetFrameRate = 30;
        anim = GetComponent<Animator>();
        anim.enabled = false;  
        ColorInit(); 
    }

    void ColorInit()
    {
        materials = Resources.LoadAll<Material>("Matterial");
        List<Image> imageList = new List<Image>();

        foreach (var img in Body.GetComponentsInChildren<Image>(true))
        {
            if (img.gameObject != Body)
                imageList.Add(img);
        }

        Images = imageList.ToArray();

        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].SetColor("_Color", colors[i]);
            Images[i].color = colors[i];
        }
    }


    public void PlayAnimation(AnimationClip clip)
    {
        anim.runtimeAnimatorController = overrideController;
        overrideController["HumanoidDefault"] = clip;
        anim.Play("BaseAnim", 0, 0f);
    }

 
    public void PlayAnimationWithCSV(string clipName, AnimationClip clip)
    {
        if (anim.enabled) 
        {
            return;
        }

        print(clipName + " 애니메이션 재생 시작");
        anim.enabled = true;
        PlayAnimation(clip);
        anim.Update(0); 

        string csvName = clipName.Split('|')[0];

        ScriptManager.ListSetting_s.NameText.text = csvName;
        csvdata = csvReader.Read(csvName, false, headerList);
        csvContactData = csvReader.ReadLabelCSV(csvName, "label");


        frameLength = csvdata.Count;
        frame = 0;
        isPlaying = true;
    }

    void Update()
    {
        if (!isPlaying) return;

        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        // 애니메이션이 끝났는지 확인 (normalizedTime 1.0은 100% 재생 완료를 의미)
        if (stateInfo.normalizedTime >= 1.0f)
        {
            isPlaying = false;
            anim.enabled = false;
            Debug.Log("애니메이션 재생 완료 및 정지");
            return;
        }

        // 현재 프레임 정보를 UI에 표시
        ScriptManager.ListSetting_s.FrameText.text = frame + " / " + frameLength;

        // 애니메이션 진행률(0~1)을 기반으로 현재 CSV 프레임 번호 계산
        float time = stateInfo.normalizedTime % 1;
        frame = (int)(time * frameLength);

        if (frame < frameLength)
        {
            // 애니메이션 시작 초기(10프레임 이내)에는 기본 색상으로 초기화
            if (frame <= 10)
            {
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i].SetColor("_Color", colors[i]);
                    Images[i].color = colors[i];
                }
            }
            else
            {
                // 프레임에 맞춰 부위별 색상 변경 수행
                ColorChange(frame);
            }
        }
    }

    /// <summary>
    /// 해당 프레임의 CSV 데이터를 확인하여 부위별로 색상을 바꿉니다.
    /// 데이터가 1이면 강조색, 0이면 흰색으로 표시합니다.
    /// </summary>
    void ColorChange(int frameNum)
    {
        for (int i = 0; i < headerList.Length; i++)
        {
            // CSV에서 해당 부위(headerList[i])의 정수값을 가져옴 (0 또는 1)
            int data = System.Convert.ToInt32(csvdata[frameNum][headerList[i]]);

            // 데이터가 1이면 지정된 색상, 0이면 흰색 사용
            Color c = data == 1 ? colors[i] : Color.white;

            // 3D 모델 머티리얼 색상 변경
            materials[i].SetColor("_Color", c);

            // UI 이미지 아이콘 색상 변경 (알파값 255 고정)
            Images[i].color = new Color(c.r, c.g, c.b, 255f / 255f);
        }
    }

    /// <summary>
    /// 현재 애니메이터의 진행률(0~1)을 반환하는 헬퍼 함수
    /// </summary>
    public float GetCurrentAnimatorTime(Animator targetAnim, int layer = 0)
    {
        AnimatorStateInfo animState = targetAnim.GetCurrentAnimatorStateInfo(layer);
        return animState.normalizedTime % 1;
    }
}