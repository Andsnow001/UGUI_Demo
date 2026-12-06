using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 单个服务器数据
/// </summary>
public class ServerInfo
{
    public int id;//服务器id
    public string name;//服务器名称
    public int state;//服务器状态 0-维护中 1-流畅 2-繁忙 3-爆满 4-推荐

    public bool isNew;//是否是新服
}
