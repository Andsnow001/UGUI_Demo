
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class btnServerRightItem : MonoBehaviour
{
    public Button btnSelf;
    public Text txtInfo;

    public Image imageState;
    public Image imageIsNew;

    public ServerInfo serverInfo;



    // Start is called before the first frame update
    void Start()
    {
        btnSelf.onClick.AddListener(() =>
        {
            //改变登陆面板的服务器信息
            LoginMgr.LoginData.serverId = serverInfo.id -1;
            LoginMgr.Instance.SaveLoginData();
            Debug.Log("修改后的 serverId：" + LoginMgr.LoginData.serverId);

            LoginMgr.Instance.SaveLoginData();
            //控制服务器列表的显示
            UIManager.Instance.HidePanel<ChooseServerPanel>(false);
            ServerPanel serverPanel = UIManager.Instance.ShowPanel<ServerPanel>();


            


        });
    }


    //初始化
    public void InitInfo(ServerInfo info)
    {
        serverInfo = info;
        txtInfo.text = serverInfo.id.ToString() + " 区 " + serverInfo.name;
        imageIsNew.gameObject.SetActive(serverInfo.isNew);

        imageState.gameObject.SetActive(true);

        SpriteAtlas sa = Resources.Load<SpriteAtlas>("Login"); 
        
        Debug.Log(sa == null);
        Debug.Log(sa.name);
        Debug.Log(sa.spriteCount);


        switch (serverInfo.state)
        {
            case 0:
        imageState.gameObject.SetActive(false);

                break;
            case 1://流畅
                imageState.sprite = sa.GetSprite("ui_DL_liuchang_01");
                break;
            case 2://繁忙
                imageState.sprite = sa.GetSprite("ui_DL_fanhua_01");

                break;
            case 3://爆满
                imageState.sprite = sa.GetSprite("ui_DL_huobao_01");

                break;
            case 4://维护
                imageState.sprite = sa.GetSprite("ui_DL_weihu_01");

                break;
        }

    }

}
