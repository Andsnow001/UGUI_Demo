using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ServerPanel : Basepanel
{
    public Button btnStart;
    public Button btnBack;
    public Button btnChange;
    public Text txtName;



    public override void Init()
    {
        btnBack.onClick.AddListener(() =>
        {
            if (LoginMgr.LoginData.isAutoLogin)
            {
                LoginMgr.LoginData.isAutoLogin = false;
                LoginMgr.Instance.SaveLoginData();
            }

            UIManager.Instance.HidePanel<ServerPanel>(false);
            UIManager.Instance.ShowPanel<LoginPanel>();
        });

        btnStart.onClick.AddListener(() =>
        {
            
            //隐藏当前面板
            UIManager.Instance.HidePanel<ServerPanel>(false);
            UIManager.Instance.HidePanel<LoginBKPanel>(false);
            //进入游戏逻辑
            SceneManager.LoadScene("GameScene");
            UIManager.Instance.ShowPanel<SettingPanel>();

        });

        btnChange.onClick.AddListener(() =>
        {
            //切换服务器逻辑

            UIManager.Instance.HidePanel<ServerPanel>(false);
            ChooseServerPanel cSPanel = UIManager.Instance.ShowPanel<ChooseServerPanel>();

        });


    }

    public override void Showme()
    {
        base.Showme();

        ServerInfo server = LoginMgr.Instance.SelectedServer;
        if (server == null)
        {
            // 没有有效的区服选择时重新选服。
            UIManager.Instance.HidePanel<ServerPanel>(false);
            UIManager.Instance.ShowPanel<ChooseServerPanel>();
            return;
        }

        txtName.text = $"{server.id} 区 {server.name}";
    }
}
