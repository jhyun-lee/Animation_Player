using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.VisualScripting.FullSerializer;

public class csvReader
{
    static string SPLIT_RE = @",(?=(?:[^""]*""[^""]*"")*(?![^""]*""))";
    static string LINE_SPLIT_RE = @"\r\n|\n\r|\n|\r";
    static char[] TRIM_CHARS = { '\"' };

    public static List<Dictionary<string, object>> Read(string file, bool head, string[] headerList)
    {
        var list = new List<Dictionary<string, object>>();

        Debug.Log("�̰� �� Bvh/" + file);
        TextAsset data = Resources.Load<TextAsset>("Bvh/" + file);


        var lines = Regex.Split(data.text, LINE_SPLIT_RE);

        if (lines.Length <= 1) return list;

        if (head)
        {
            var header = Regex.Split(lines[0], SPLIT_RE);
            for (var i = 1; i < lines.Length; i++)
            {

                var values = Regex.Split(lines[i], SPLIT_RE);
                if (values.Length == 0 || values[0] == "") continue;

                var entry = new Dictionary<string, object>();
                for (var j = 0; j < header.Length && j < values.Length; j++)
                {
                    string value = values[j];
                    value = value.TrimStart(TRIM_CHARS).TrimEnd(TRIM_CHARS).Replace("\\", "");
                    object finalvalue = value;
                    int n;
                    float f;
                    if (int.TryParse(value, out n))
                    {
                        finalvalue = n;
                    }
                    else if (float.TryParse(value, out f))
                    {
                        finalvalue = f;
                    }
                    entry[header[j]] = finalvalue;
                }
                list.Add(entry);
            }
        }
        else
        {
            for (var i = 0; i < lines.Length; i++)
            {
                var values = Regex.Split(lines[i], SPLIT_RE);
                if (values.Length == 0 || values[0] == "") continue;
                var entry = new Dictionary<string, object>();
                for (var j = 0; j < headerList.Length && j < headerList.Length; j++)
                {
                    string value = values[j];
                    value = value.TrimStart(TRIM_CHARS).TrimEnd(TRIM_CHARS).Replace("\\", "");
                    object finalvalue = value;
                    int n;
                    float f;
                    if (int.TryParse(value, out n))
                    {
                        finalvalue = n;
                    }
                    else if (float.TryParse(value, out f))
                    {
                        finalvalue = f;
                    }
                    entry[headerList[j]] = finalvalue;
                }
                list.Add(entry);
            }
        }
        return list;
    }




    public static List<Dictionary<string, object>> ReadLabelCSV(string file, string headerName = "label")
    {
        var list = new List<Dictionary<string, object>>();

        // 유니티 Resources 폴더에서 텍스트 파일 로드
        TextAsset data = Resources.Load<TextAsset>("Bvh/" + file);
        if (data == null)
        {
            Debug.LogError("CSV 파일을 찾을 수 없습니다: Bvh/" + file);
            return list;
        }

        // 콤마(SPLIT_RE) 또는 줄바꿈(LINE_SPLIT_RE)을 기준으로 모든 데이터를 쪼갬
        // 라벨 데이터는 한 줄에 다 들어있거나, 한 줄에 하나씩 있을 수 있으므로 둘 다 대응
        string[] values = Regex.Split(data.text, SPLIT_RE + "|" + LINE_SPLIT_RE);

        for (var i = 0; i < values.Length; i++)
        {
            // 앞뒤 공백 및 불필요한 따옴표 제거
            string value = values[i].TrimStart(TRIM_CHARS).TrimEnd(TRIM_CHARS).Replace("\\", "");

            // 빈 데이터는 건너뜀
            if (string.IsNullOrEmpty(value)) continue;

            var entry = new Dictionary<string, object>();
            object finalvalue = value;

            // 숫자 타입(int, float)으로 자동 변환 시도
            int n;
            float f;
            if (int.TryParse(value, out n))
            {
                finalvalue = n;
            }
            else if (float.TryParse(value, out f))
            {
                finalvalue = f;
            }

            // 지정한 헤더 이름(기본 "label")을 키로 하여 데이터 저장
            entry[headerName] = finalvalue;
            list.Add(entry);
        }

        Debug.Log($"라벨 데이터 로드 완료: {file} (총 {list.Count} 프레임)");
        return list;
    }


}