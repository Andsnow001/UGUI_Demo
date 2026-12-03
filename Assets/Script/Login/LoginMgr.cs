using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//依然单例模式
public class LoginMgr
{
    private static LoginData loginData;
    public static LoginData LoginData => loginData;

    private static RegisterData registerData;

    private static LoginMgr instance = new LoginMgr();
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
   public static RegisterData RegisterData => registerData;
    private LoginMgr()
    {
        //用Json管理器去管理，读取对应的数据
        loginData = JsonMgr.Instance.LoadData<LoginData>("LoginData");

        registerData = JsonMgr.Instance.LoadData<RegisterData>("RegisterData");
    }

    public void SaveLoginData()
    {
        JsonMgr.Instance.SaveData(loginData, "LoginData");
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

    //验证用户名是否合法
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
