using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSetting : MonoBehaviour
{
    // Start is called before the first frame update

    public TextMeshProUGUI text;
    public Button button;



    public void ButtonSet(string FileName)
    {
        string Name = FileName.Split('|')[0];
        text.text = Name;
    }

}
