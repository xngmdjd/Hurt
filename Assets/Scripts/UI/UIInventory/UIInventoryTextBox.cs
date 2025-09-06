using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIInventoryTextBox : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMeshProTop1 = null;
    [SerializeField] private TextMeshProUGUI textMeshProTop2 = null;
    [SerializeField] private TextMeshProUGUI textMeshProTop3 = null;
    [SerializeField] private TextMeshProUGUI textMeshProBottom1 = null;
    [SerializeField] private TextMeshProUGUI textMeshProBottom2 = null;
    [SerializeField] private TextMeshProUGUI textMeshProBottom3 = null;

    public void SetTextboxText(string textTop1, string textTop2, string textTop3, string textBottom1, string textBottom2, string textBottom3)
    {
        textMeshProTop1.text = textTop1;
        textMeshProTop2.text = textTop2;
        textMeshProTop3.text = textTop3;
        textMeshProBottom1.text = textBottom1;
        textMeshProBottom2.text = textBottom2;
        textMeshProBottom3.text = textBottom3 ;
    }
}
