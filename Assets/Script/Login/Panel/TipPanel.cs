using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TipPanel : Basepanel
{
    //提示按钮
    public Button btnSure;
    //提示文字
    public Text txtInfo; 




    public override void Init()
    {
        //初始化按钮监听
        btnSure.onClick.AddListener(
            () =>
            {
                //用UI管理器去做
                UIManager.Instance.HidePanel<TipPanel>(true);
            }
            );
    }


    /// <summary>
    /// 改变面板的输入信息，提供给外部使用
    /// </summary>
    /// <param name="txt"></param>
    public void ChangeInfo(string txt)
    {
        txtInfo.text = txt;
    }
  
}
