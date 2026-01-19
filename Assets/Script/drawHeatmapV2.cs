using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class drawHeatmapV2 : MonoBehaviour
{
    public Material[] materials;
    public Image[] Images;
    public Animator anim;

    public Color[] colors;
    public GameObject Body;

    private List<Dictionary<string, object>> csvdata;

    int frame = 0;
    int frameLength = 500;
    private bool isPlaying = false;


    public AnimatorOverrideController overrideController;



    private string[] headerList = {"BACK","LUARM","LLARM","LHAND","RUARM",
                                    "RLARM","RHAND","LULEG","LLLEG","LFOOT",
                                    "RULEG","RLLEG","RFOOT","HIP","LKNEE",
                                    "RKNEE","LELBOW","RELBOW"
                                    };

    void Start()
    {
        Application.targetFrameRate = 30;
        anim = GetComponent<Animator>();
        anim.enabled = false;  // ó������ ��Ȱ��ȭ

        ColorInit();


        //for (int i = 0; i < materials.Length; i++)
        //{
        //    materials[i].SetColor("_Color", Color.white);
        //    Images[i].color = Color.white;
        //}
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
            //materials[i].SetColor("_Color", Color.white);
            //Images[i].color = Color.white;


            materials[i].SetColor("_Color", colors[i]);
            Images[i].color = colors[i];
        }
    }





    public void PlayAnimation(AnimationClip clip)
    {
        anim.runtimeAnimatorController = overrideController;
        overrideController["HumanoidDefault"] = clip;

        anim.Play("BaseAnim", 0, 0f); // ���� �̸� "BaseAnim"�� ��Ȯ�� ��ġ�ؾ� ��
    }



    public void PlayAnimationWithCSV(string clipName, AnimationClip clip)
    {
        if (anim.enabled)
        {
            return;
        }

        print(clipName + " �ִ� ���� ");
        // �ִϸ��̼� Ŭ�� ����
        anim.enabled = true;
        PlayAnimation(clip);
        anim.Update(0); // ��� ����

        // CSV ������ �ε�
        string csvName = clipName.Split('|')[0];

        ScriptManager.ListSetting_s.NameText.text = csvName;
        csvdata = csvReader.Read(csvName, false, headerList);
        frameLength = csvdata.Count;
        frame = 0;
        isPlaying = true;
    }


    void Update()
    {
        if (!isPlaying) return;

        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        // ���� ���� ���� (1.0 �̻� = ����)
        if (stateInfo.normalizedTime >= 1.0f)
        {
            isPlaying = false;
            anim.enabled = false;
            Debug.Log("�ִϸ��̼� ����� (normalizedTime)");
            return;
        }

        ScriptManager.ListSetting_s.FrameText.text = frame +" / "+ frameLength;

        // ������ ��� �� ���� ����
        float time = stateInfo.normalizedTime % 1;
        frame = (int)(time * frameLength);

        if (frame < frameLength)
        {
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
                ColorChange(frame);
            }
        }
    }

    void ColorChange(int frameNum)
    {
        for (int i = 0; i < headerList.Length; i++)
        {
            int data = System.Convert.ToInt32(csvdata[frameNum][headerList[i]]);
            Color c = data == 1 ? colors[i] : Color.white;
            materials[i].SetColor("_Color", c);


            Images[i].color = new Color(c.r, c.g, c.b,255);
        }
    }


    public float GetCurrentAnimatorTime(Animator targetAnim, int layer = 0)
    {
        AnimatorStateInfo animState = targetAnim.GetCurrentAnimatorStateInfo(layer);
        return animState.normalizedTime % 1;
    }







}
