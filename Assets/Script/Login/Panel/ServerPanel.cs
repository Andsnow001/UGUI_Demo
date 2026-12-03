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
            //显示登陆面板
            LoginPanel loginPanel = UIManager.Instance.ShowPanel<LoginPanel>();
            //隐藏当前面板
            UIManager.Instance.HidePanel<ServerPanel>(false);
        });

        btnStart.onClick.AddListener(() =>
        {
            
            //隐藏当前面板
            UIManager.Instance.HidePanel<ServerPanel>(false);
            //进入游戏逻辑
            SceneManager.LoadScene("GameScene");

        });

        btnChange.onClick.AddListener(() =>
        {
            //切换服务器逻辑
        });


    }

    public override void Showme()
    {
        base.Showme();

        //更新选择的服务器

    }
}
