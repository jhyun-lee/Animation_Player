using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptManager : MonoBehaviour
{
    static public ListSetting ListSetting_s;
    static public drawHeatmapV2 drawHeatmapV2_s;

    public ListSetting ListSetting;
    public drawHeatmapV2 drawHeatmapV2;


    private void Start()
    {
        ListSetting_s = ListSetting;
        drawHeatmapV2_s = drawHeatmapV2;

    }

}
