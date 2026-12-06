using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //TipPanel tipPanel= UIManager.Instance.ShowPanel<TipPanel>();
        //tipPanel.ChangeInfo("第一次参加测试");
        //现实背景
        UIManager.Instance.ShowPanel<LoginBKPanel>();   
        //显示登录面板
        UIManager.Instance.ShowPanel<LoginPanel>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
