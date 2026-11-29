using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class UIManager 
{
    private static UIManager instance = new UIManager();
    public static UIManager Instance => instance;

    //面板容器
    private Dictionary<string, Basepanel> panelDic = new Dictionary<string, Basepanel>();

    //面板的父类，canvas
    private Transform canvasTrans;


    private UIManager()
    {
        //得到canvas
        canvasTrans = GameObject.Find("Canvas").transform;
        GameObject.DontDestroyOnLoad(canvasTrans.gameObject);
    }

    // 显示面板
    public T ShowPanel<T>() where T : Basepanel
    {
        //保证泛型T的类型和面板的名字一致，方便使用
        string name = typeof(T).Name;

        //判断是否已经显示
        if (panelDic.ContainsKey(name))
        {
            return panelDic[name] as T ;
        }

        //显示面板，动态创建面板
        //得到的类名就是预设体的名字，所以很简单就能批量
        GameObject panelObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/"+ name));
        panelObj.transform.SetParent(canvasTrans,false);

        T panel = panelObj.GetComponent<T>();

        //存储
        panelDic.Add(name, panel);
        panel.Showme();


        return panel;   
    }


    //隐藏面板
    //参数一，是否选择淡入淡出，若否，则立即
    public void HidePanel<T>(bool isFade = true) where T: Basepanel
    {
        //根据泛型类型得到名字
        string panelName = typeof(T).Name;
        //判断面板是否在字典里
        if (panelDic.ContainsKey(panelName))
        {
            if (isFade)
            {
                panelDic[panelName].Hideme(() =>
                {
                    //面板淡出的回调函数
                    GameObject.Destroy(panelDic[panelName].gameObject);
                    panelDic.Remove(panelName);
                });
            }
            else
            {
                //不想淡出，立刻删除
                GameObject.Destroy(panelDic[panelName].gameObject);
                panelDic.Remove(panelName);
            }


        }


    }

    //获得面板
    public T GetPanel<T>() where T :Basepanel
    {
        string panelname = typeof(T).Name;
        if (panelDic.ContainsKey(panelname))
        {
            return panelDic.ContainsKey(panelname) as T ;
        }
        else
        {
            throw new System.Exception("未找到");
            return null;
        }
    }
}

//备注：
//面板类型和面板预设体一定要同名！