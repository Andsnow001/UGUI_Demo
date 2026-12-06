using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class btnServerLeftItem : MonoBehaviour
{
    public Button btnSelf;

    public Text txtInfo;

    private int beginIndex; 
    private int endIndex;

    public Action<int, int> clickaction;

    private void Start()
    {
        
    }

    public void InitInfo(int begin, int end, System.Action<int, int> updatePanel    )
    {
        beginIndex = begin;
        endIndex = end;
        txtInfo.text = beginIndex.ToString() + " - " + endIndex.ToString();
        clickaction = updatePanel;
        btnSelf.onClick.AddListener(() =>
        {
            //控制服务器列表的显示
            clickaction?.Invoke(beginIndex, endIndex);

        });
    }


}
