using UnityEngine.UI;
using UnityEngine;

public class LoginPanel : Basepanel
{
    //登陆界面的按键
    public Button btnRe;//注册按钮
    public Button btnSure;//确认按钮
    
    public Button btnBack;//关闭按钮
    public InputField inputUserName;//用户名输入框
    public InputField inputPassWord;//密码输入框

    public Toggle togPW;//记住密码的勾选框
    public Toggle togAutoLogin;//自动登录的勾选框
    public string userName;
    public string passWord;
    public override void Init()
    {

        btnRe.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<LoginPanel>(false);
            UIManager.Instance.ShowPanel<RegisterPanel>();
        });

        btnBack.onClick.AddListener(() =>
        {
            Application.Quit();
        });

        btnSure.onClick.AddListener(() =>
        {
            userName = inputUserName.text;
            passWord = inputPassWord.text;
            if (userName.Length <= 6 || passWord.Length <= 6)
            {
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("用户名或密码长度不合法");
                return;
            }

            if (!LoginMgr.Instance.CheckUserName(userName, passWord))
            {
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("用户名或密码错误");
                return;
            }

            LoginData loginData = LoginMgr.LoginData;
            loginData.userName = userName;
            loginData.passWord = passWord;
            loginData.isRemember = togPW.isOn;
            loginData.isAutoLogin = togAutoLogin.isOn;
            LoginMgr.Instance.SaveLoginData();
            OpenServerPanel();
        });

        togPW.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                return;
            }

            togAutoLogin.SetIsOnWithoutNotify(false);
            if (LoginMgr.LoginData.isRemember)
            {
                LoginMgr.LoginData.isRemember = false;
                LoginMgr.Instance.SaveLoginData();
            }
        });

        togAutoLogin.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                togPW.SetIsOnWithoutNotify(true);
            }
        });
    }

    public override void Showme()
    {
        base.Showme();
        LoginData loginData = LoginMgr.LoginData;
        togPW.SetIsOnWithoutNotify(loginData.isRemember);
        togAutoLogin.SetIsOnWithoutNotify(loginData.isAutoLogin);
        inputUserName.text = loginData.userName;
        inputPassWord.text = loginData.isRemember ? loginData.passWord : "";

        if (!loginData.isAutoLogin)
        {
            return;
        }

        if (LoginMgr.Instance.CheckUserName(inputUserName.text, inputPassWord.text))
        {
            OpenServerPanel();
            return;
        }

        loginData.isAutoLogin = false;
        LoginMgr.Instance.SaveLoginData();
        togAutoLogin.SetIsOnWithoutNotify(false);
        UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("用户名或密码错误");
    }

    private void OpenServerPanel()
    {
        UIManager.Instance.HidePanel<LoginPanel>(false);
        UIManager.Instance.ShowPanel<ServerPanel>();
    }

    // 注册成功后填入刚填写的账号和密码。
    public void SetInfo(string userName, string passWord)
    {
        inputUserName.text = userName;
        inputPassWord.text = passWord;
    }
}
