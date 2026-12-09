using System.Collections.Generic;


//依然单例模式
public class LoginMgr
{
    private readonly LoginData loginData;
    public static LoginData LoginData => Instance.loginData;

    private readonly RegisterData registerData;
    public static RegisterData RegisterData => Instance.registerData;

    public static LoginMgr Instance { get; } = new LoginMgr();

    //服务器数据
    private readonly List<ServerInfo> serverData;

    public List<ServerInfo> ServerData => serverData; 

    // 旧存档使用区服 ID 减一保存选择。
    public ServerInfo SelectedServer => loginData.serverId < 0
        ? null
        : serverData.Find(server => server.id - 1 == loginData.serverId);

    private LoginMgr()
    {
        //用Json管理器去管理，读取对应的数据
        loginData = JsonMgr.Instance.LoadData<LoginData>("LoginData") ?? new LoginData();

        registerData = JsonMgr.Instance.LoadData<RegisterData>("RegisterData") ?? new RegisterData();

        serverData = JsonMgr.Instance.LoadData<List<ServerInfo>>("ServerInfo") ?? new List<ServerInfo>();

        // 清理旧版本在未勾选“记住密码”时写入的密码。
        if (!loginData.isRemember && (!string.IsNullOrEmpty(loginData.passWord) || loginData.isAutoLogin))
        {
            SaveLoginData();
        }
    }

    public void SaveLoginData()
    {
        if (!loginData.isRemember)
        {
            loginData.passWord = "";
            loginData.isAutoLogin = false;
        }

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
