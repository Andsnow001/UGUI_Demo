using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoginPanel : Basepanel
{
    //登陆界面的按键
    public Button btnRe;//注册按钮
    public Button btnSure;//确认按钮
    
    public InputField inputUserName;//用户名输入框
    public InputField inputPassWord;//密码输入框

    public Toggle togPW;//记住密码的勾选框
    public Toggle togAutoLogin;//自动登录的勾选框
    public string userName;
    public string passWord;
    public override void Init()
    {

        userName = inputUserName.text;
        passWord = inputPassWord.text;

        //点击注册逻辑
        btnRe.onClick.AddListener(() =>
        {
            //显示注册面板 
            RegisterPanel registerPanel = UIManager.Instance.ShowPanel<RegisterPanel>();
            //隐藏当前面板
            UIManager.Instance.HidePanel<LoginPanel>(false);
        });

        //点击确认逻辑
        btnSure.onClick.AddListener(() => {
            userName = inputUserName.text;
            passWord = inputPassWord.text;
            //获取输入框的内容并验证
            if (userName.Length <= 6 || passWord.Length <= 6)
            {
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                panel.ChangeInfo("用户名或密码长度不合法");
                return;

            }
            if(LoginMgr.Instance.CheckUserName(userName, passWord))
            {
                //登陆成功，保存数据到本地
                LoginMgr.LoginData.userName = userName;
                LoginMgr.LoginData.passWord = passWord;
                LoginMgr.LoginData.isRemember = togPW.isOn;
                LoginMgr.LoginData.isAutoLogin = togAutoLogin.isOn;
                LoginMgr.Instance.SaveLoginData();


                //跳转到服务器面板，-1代表没有进入过，直接进入选服务器面板否则进入serverpanel面板
                if (LoginMgr.LoginData.serverId  >= 0)
                {
                    //进入serverpanel面板
                    ServerPanel serverPanel = UIManager.Instance.ShowPanel<ServerPanel>();

                    //隐藏
                    UIManager.Instance.HidePanel<LoginPanel>(false);
                }
                else
                {
                    //进入选择服务器面板
                    UIManager.Instance.HidePanel<LoginPanel>(false);
                    ChooseServerPanel chooseServerPanel = UIManager.Instance.ShowPanel<ChooseServerPanel>();
                }
            }
            else
            {
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                panel.ChangeInfo("用户名或密码错误");

                return;
            }



        });
        //点击记住密码逻辑
        togPW.onValueChanged.AddListener((isOn) =>
        {
            //如果勾选了记住密码，则保存密码到本地
            //如果取消勾选记住密码则取消自动登录
            if (!isOn)
            {
                togAutoLogin.isOn = false;
            }


        });
        //点击自动登录逻辑
        togAutoLogin.onValueChanged.AddListener((isOn) =>
        {
            //如果勾选了自动登录，则保存登录状态到本地
            //如果勾选了自动登陆，去记住密码
            if (isOn)
            {
                togPW.isOn = true;

            }
        });
    }

    public override void Showme()
    {
         base.Showme();
        //显示界面时，读取本地数据，显示在输入框中


        //得到数据
        LoginData loginData = LoginMgr.LoginData;

        //初始化面板显示
        togPW.isOn = loginData.isRemember;
        togAutoLogin.isOn = loginData.isAutoLogin;
        inputUserName.text = loginData.userName;
        inputPassWord.text = loginData.passWord;


        //更新本地数据
        inputUserName.text = loginData.userName;
        if (togPW.isOn)
        {
            inputPassWord.text = loginData.passWord;
        }
        if(togAutoLogin.isOn)
        {
            //自动登录
            if(LoginMgr.Instance.CheckUserName(inputUserName.text, inputPassWord.text))
            {
                UIManager.Instance.ShowPanel<ServerPanel>();
                UIManager.Instance.HidePanel<LoginPanel>(false);
            }
            else
            {
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                panel.ChangeInfo("用户名或密码错误");
                return;
            }
        }

    }


    //外部调用，设置输入框的内容，主要是注册面板
    public void SetInfo(string userName,string passWord)
    {
        inputUserName.text = userName;
        inputPassWord.text = passWord;
        LoginMgr.LoginData.isRemember = false;
        LoginMgr.LoginData.isAutoLogin = false;

        LoginMgr.LoginData.serverId = -1;
        LoginMgr.Instance.SaveLoginData();
    }
}
