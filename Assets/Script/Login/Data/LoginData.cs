using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 登陆界面的数据
/// </summary>
public class LoginData
{
    public string userName;
    public string passWord;
    public bool isRemember;
    public bool isAutoLogin;

    //服务器相关数据
    //-1代表没有选择服务器，0代表第一个服务器，1代表第二个服务器
    public int serverId = -1;
}
