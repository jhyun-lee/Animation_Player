using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class drawHeatmap : MonoBehaviour
{
    // Start is called before the first frame update
    public Material[] materials;
    public Image[] Images;

    public string csvName = "4_4posChairBack_6Char00";
    public string clipName;

    // public Gradient gradient;

    List<Dictionary<string, object>> csvdata;
    int frame = 0;
    int animCount = 0;
    public int frameLength = 360;
    public int animTime = 1;
    public Animator anim;

    public Color[] colors;

    private string[] headerList = {"BACK","LUARM","LLARM","LHAND","RUARM",
                                    "RLARM","RHAND","LULEG","LLLEG","LFOOT",
                                    "RULEG","RLLEG","RFOOT","HIP","LKNEE",
                                    "RKNEE","LELBOW","RELBOW"
                                    };

    void Start()
    {
        Application.targetFrameRate = 30;

        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].SetColor("_Color", Color.white);
            Images[i].color = Color.white;
        }



        anim = gameObject.GetComponent<Animator>();
        AnimatorClipInfo[] clipInfo = this.anim.GetCurrentAnimatorClipInfo(0);
        clipName = clipInfo[0].clip.name;
        csvName = clipName.Split('|')[0];

        csvdata = csvReader.Read(csvName, false, headerList);
        frameLength = csvdata.Count;
    }

    // Update is called once per frame
    void Update()
    {
        float time = GetCurrentAnimatorTime(anim, 0);
        frame = (int)(time * frameLength);

        if (frame < frameLength && animCount < animTime)
        {
            if (frame == frameLength - 1)
            {
                animCount++;
            }
            if (frame <= 10)
            {
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i].SetColor("_Color", colors[i]);
                    Images[i].color = colors[i];
                }


            }
            else
                ColorChange(frame);
        }
    }

    void ColorChange(int frameNum)
    {
        //Color color_0 = gradient.Evaluate(0);
        //Color color_1 = gradient.Evaluate(1);

        for (int i = 0; i < headerList.Length; i++)
        {
            int data = System.Convert.ToInt32(csvdata[frameNum][headerList[i]]);
            if (data == 0)
            {
                materials[i].SetColor("_Color", Color.white);
                Images[i].color = Color.white;
            }
            else if (data == 1)
            {
                materials[i].SetColor("_Color", colors[i]);
                Images[i].color = colors[i];
            }
        }
    }

    public float GetCurrentAnimatorTime(Animator targetAnim, int layer = 0)
    {
        AnimatorStateInfo animState = targetAnim.GetCurrentAnimatorStateInfo(layer);
        float currentTime = animState.normalizedTime % 1;
        return currentTime;
    }
}
