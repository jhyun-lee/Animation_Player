using UnityEngine;
using XCharts.Runtime;
using System.IO;

public class LabelChartController : MonoBehaviour
{
    public LineChart chart;
    public string fileName = "4_1door_1Char00_s.csv";

    void Start()
    {
        if (chart == null) chart = GetComponent<LineChart>();
        LoadCSVAndDraw();
    }

    void LoadCSVAndDraw()
    {
        chart.ClearData();
        chart.EnsureChartComponent<Title>().text = "Frame Labels";

        // 파일 읽기
        string filePath = Path.Combine(Application.dataPath, fileName);
        if (!File.Exists(filePath))
        {
            Debug.LogError("파일을 찾을 수 없습니다: " + filePath);
            return;
        }

        string content = File.ReadAllText(filePath);
        string[] values = content.Split(',');

        // 시리즈(선) 설정 - 계단형으로 변경
        var serie = chart.GetSerie(0);
        serie.lineType = LineType.StepStart; // 라벨 데이터는 계단형이 정확함

        for (int i = 0; i < values.Length; i++)
        {
            if (float.TryParse(values[i], out float val))
            {
                chart.AddData(0, i, val); // 0번 시리즈에 (프레임번호, 라벨값) 추가
            }
        }

        // Y축 범위 고정 (라벨이 0~3이므로)
        var yAxis = chart.EnsureChartComponent<YAxis>();
        yAxis.type = Axis.AxisType.Value;
        yAxis.minMaxType = Axis.AxisMinMaxType.Custom;
        yAxis.min = 0;
        yAxis.max = 4; // 3까지 잘 보이도록 4로 설정
    }
}