using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public abstract class Basepanel : MonoBehaviour
{
    //控制淡入淡出
    private CanvasGroup canvasGroup;
    private float alphaSpeed = 10;

    private bool isShow;

    //淡出成功的委托函数
    private UnityAction hideCallBack;
    protected virtual void Awake()
    {
        canvasGroup = this.GetComponent<CanvasGroup>();
        if (!canvasGroup)
        {
            canvasGroup = this.gameObject.AddComponent<CanvasGroup>();

        }
    }

    // Start is called before the first frame update
   protected virtual void Start()
    {
        Init();
    }


    //用于初始化的抽象函数，按钮事件监听等
    public abstract void Init();


    //显示自己要做的事
    public virtual void Showme()
    {
        isShow = true;
        canvasGroup.alpha = 0;
        
        // this.gameObject.SetActive(true);
    }
    //隐藏自己要做的事
    public virtual void Hideme(UnityAction callback)
    {
        isShow = false;
        canvasGroup.alpha = 1;
        //this.gameObject.SetActive(false);

        hideCallBack = callback;
    }

    // Update is called once per frame
    void Update()
    {
        if (isShow && canvasGroup.alpha < 1)
        {
            canvasGroup.alpha += alphaSpeed * Time.deltaTime;
            if (canvasGroup.alpha >= 1)
            {
                canvasGroup.alpha = 1;
            }
        }
        else if (!isShow)
        {
            canvasGroup.alpha -= alphaSpeed * Time.deltaTime;
            if (canvasGroup.alpha <= 0)
            { 
                canvasGroup.alpha = 0;
                //完全淡出，触发管理器删除
                hideCallBack?.Invoke();

        }
        }
    }
}
