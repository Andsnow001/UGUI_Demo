using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ChooseServerPanel : Basepanel
{
    public Text txtRange;
    public Text txtLastLogin;
    public Image imageState;

    public ScrollRect svLeft;
    public ScrollRect svRight;

    //用于存储右侧列表的item
    //通过svRIght的content直接管理，不维护list
    //private List<GameObject> itemList = new List<GameObject>();



    public override void Init()
    {

        //获取服务器的数据
        List<ServerInfo> infoList = LoginMgr.Instance.ServerData;


        //得到一共需要创造多少个leftitem,每五个服务器数据创造一个leftitem
        int num = (infoList.Count + 4) / 5;
        for (int i = 0; i < num; i++)
        {
            //动态创建
            btnServerLeftItem item = Instantiate(Resources.Load<btnServerLeftItem>("UI/btnServerLeftItem"));
            item.transform.SetParent(svLeft.content, false);
            btnServerLeftItem bSLI = item.GetComponent<btnServerLeftItem>();
            if ((i + 1) * 5 < infoList.Count)
            {
                bSLI.InitInfo(i * 5 + 1, (i + 1) * 5,updatePanel);
            }
            else
            {
                bSLI.InitInfo(i * 5 + 1, infoList.Count,updatePanel);
            }

            
        }

    }

    public override void Showme()
    {
        base.Showme();

        //显示上一次登陆的服务器
        ServerInfo info = LoginMgr.Instance.SelectedServer;
        if (info != null)
        {
            txtLastLogin.text = info.id.ToString() + " 区 " + info.name;

            //改变状态图片
            SpriteAtlas sa = Resources.Load<SpriteAtlas>("Login");
            imageState.gameObject.SetActive(true);
            switch (info.state)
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
        else
        {
            txtLastLogin.text = "未选择服务器";
            imageState.gameObject.SetActive(false);
        }

        int serverCount = LoginMgr.Instance.ServerData.Count;
        if (serverCount == 0)
        {
            txtRange.text = "暂无服务器";
            return;
        }

        updatePanel(1, Mathf.Min(5, serverCount));

    }


    public void updatePanel(int beginIndex, int endIndex)
    {
       //服务器区间
       txtRange.text = "服务器" + beginIndex.ToString() + "-" + endIndex.ToString() ;

        //List<ServerInfo> serverInfos = new List<ServerInfo>();


        //判断索引是否越界
        if (beginIndex < 1 || endIndex > LoginMgr.Instance.ServerData.Count || beginIndex > endIndex)
        {
            Debug.LogError("索引越界");
            return;
        }

        //判断索引是否超过服务器数据的数量
        if (endIndex > LoginMgr.Instance.ServerData.Count)
        {
            endIndex = LoginMgr.Instance.ServerData.Count;
        }


        //清空右侧列表
        foreach (Transform child in svRight.content)
        {
            Destroy(child.gameObject);
        }

        //取值并显示
        //无需取值，直接显示就行，通过content去管理
        for (int i = beginIndex - 1; i < endIndex; i++)
        {
            //serverInfos.Add(LoginMgr.Instance.ServerData[i]);
            btnServerRightItem item = Instantiate(Resources.Load<btnServerRightItem>("UI/btnServerRightItem"));
            item.transform.SetParent(svRight.content, false);
            btnServerRightItem bSRI = item.GetComponent<btnServerRightItem>();
            bSRI.InitInfo(LoginMgr.Instance.ServerData[i]);
        }



    }
}
