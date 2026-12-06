using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//依然单例模式
public class LoginMgr
{
    private static LoginData loginData;
    public static LoginData LoginData => loginData;

    private static RegisterData registerData;
    public static RegisterData RegisterData => registerData;

    private static LoginMgr instance = new LoginMgr();

    //服务器数据
    private List<ServerInfo> serverData;

    public List<ServerInfo> ServerData => serverData; 

    public static LoginMgr Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new LoginMgr();
            }
            return instance;
        }
    }
    private LoginMgr()
    {
        //用Json管理器去管理，读取对应的数据
        loginData = JsonMgr.Instance.LoadData<LoginData>("LoginData");

        registerData = JsonMgr.Instance.LoadData<RegisterData>("RegisterData");

        serverData = JsonMgr.Instance.LoadData<List<ServerInfo>>("ServerInfo");


    }

    public void SaveLoginData()
    {
        JsonMgr.Instance.SaveData(loginData, "LoginData");
    }

    //清理登陆数据
    public void ClearLoginData()
    {
        loginData.userName = "";
        loginData.passWord = "";
        loginData.isRemember = false;
        loginData.isAutoLogin = false;
        loginData.serverId = -1;
        SaveLoginData();
    }


    //存储注册数据
    public void SaveRegisterData()
    {
        JsonMgr.Instance.SaveData(registerData, "RegisterData");
    }
    //注册方法
    public bool RegisterUser(string userName,string passWord)
    {
        if (registerData.registerInfo.ContainsKey(userName))
        {
            return false;
        }
        else
        {
            registerData.registerInfo.Add(userName, passWord);
            SaveRegisterData();
            return true;
        }
    }

    //验证用户名和密码是否正确  
    public bool CheckUserName(string userName, string passWord)
    {
        if (registerData.registerInfo.ContainsKey(userName))
        {
            if (registerData.registerInfo[userName] != passWord)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        else
        {
            return false;
        }
    }
}
