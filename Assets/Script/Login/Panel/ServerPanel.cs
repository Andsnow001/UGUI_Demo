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
            if(LoginMgr.LoginData.isAutoLogin == true)
            {
                LoginMgr.LoginData.isAutoLogin = false;
            }
            //显示登陆面板
            LoginPanel loginPanel = UIManager.Instance.ShowPanel<LoginPanel>();
            //隐藏当前面板
            UIManager.Instance.HidePanel<ServerPanel>(false);
        });

        btnStart.onClick.AddListener(() =>
        {
            
            //隐藏当前面板
            UIManager.Instance.HidePanel<ServerPanel>(false);
            UIManager.Instance.HidePanel<LoginBKPanel>(false);
            //进入游戏逻辑
            SceneManager.LoadScene("GameScene");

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

        if (LoginMgr.LoginData.serverId == -1)
        {
            //没有选择过服务器，直接进入选服务器面板
            UIManager.Instance.HidePanel<ServerPanel>(false);
            ChooseServerPanel cSPanel = UIManager.Instance.ShowPanel<ChooseServerPanel>();
            return;
        }
        else
        {
           

            //更新选择的服务器
            txtName.text = LoginMgr.LoginData.serverId+1 + " 区 " + LoginMgr.Instance.ServerData[LoginMgr.LoginData.serverId ].name;
        }
    }
}
