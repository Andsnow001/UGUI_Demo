using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingPanel : Basepanel
{
    public Button btnReturn;


    public override void Init()
    {
        btnReturn.onClick.AddListener(() =>
        {
            //隐藏当前面板
            UIManager.Instance.HidePanel<SettingPanel>(false);
            //进入游戏逻辑

            UIManager.Instance.ShowPanel<LoginPanel>();
            SceneManager.LoadScene("LoadingScene");


        });
    }

}
