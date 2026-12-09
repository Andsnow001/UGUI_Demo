using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RegisterPanel : Basepanel
{
    public Button btnCancel;
    public Button btnSure;

    public InputField inputUserName;
    public InputField inputPassWord;

    public string userName;
    public string passWord;

    public override void Init()
    {
        //取消注册，删除注册面板，返回登陆面板
        btnCancel.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<RegisterPanel>(false);
            LoginPanel loginPanel = UIManager.Instance.ShowPanel<LoginPanel>();
        });

        btnSure.onClick.AddListener(() =>
        {
            //获取输入框的账号和密码
            userName = inputUserName.text;
            passWord = inputPassWord.text;

            if(userName.Length <= 6 || passWord.Length <= 6)
            {
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                panel.ChangeInfo("用户名或密码长度不合法");
                return;

            }

            //先检测用户名是否合法再进行注册xxxx不需要检测，检测在注册流程中检测过
            if (LoginMgr.Instance.RegisterUser(userName, passWord))
            {
                //注册成功，返回登陆面板
                UIManager.Instance.HidePanel<RegisterPanel>(false);
                LoginMgr.Instance.ClearLoginData();
                LoginPanel loginPanel = UIManager.Instance.ShowPanel<LoginPanel>();
                loginPanel.SetInfo(userName, passWord);
                 

            }
            else
            {
                //注册失败，提示用户已存在
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                inputPassWord.text = "";    
                inputUserName.text = "";    
                panel.ChangeInfo("注册失败，用户名已存在");
            }



        });
    }
}
