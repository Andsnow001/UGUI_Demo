# Unity UGUI 登录与选服 Demo

使用 Unity 和 C# 实现的离线客户端 Demo，涵盖账号注册、登录校验、区服分组、状态展示和最近选择回显。

## 实机演示

<!-- 录屏发布后，在此添加可公开访问的视频链接和选服界面封面。 -->
演示视频链接：https://www.bilibili.com/video/BV1vVCizHEYB/?spm_id_from=333.1387.list.card_archive.click&vd_source=2abd8cec91721cd78694829515ff05f6

注册→ 登录 → 选服务器 → 查看区服状态和新服标记 → 选择 8 区「不死聚落」→ 重新打开选服页查看上次选择。

## Windows 试玩

<!-- 将 Windows x64 ZIP 上传到 GitHub Release 后，在此添加 Release 或 ZIP 的实际下载链接。 -->

已完成 Windows x64 构建、压缩和解包验证。解压试玩包后，双击输出目录中的 `.exe`。首次体验时，使用自设的测试账号注册登录。用户名和密码均需至少 7 个字符。

## 技术实现

| 功能 | 实现方式 | 源码 |
| --- | --- | --- |
| 可复用的面板管理 | 通过 `ShowPanel<T>()` 按类型加载并实例化 UI Prefab，统一管理面板实例。基类使用 `CanvasGroup` 控制淡入淡出。 | [UIManager.cs](Assets/Script/UI/UIManager.cs) · [Basepanel.cs](Assets/Script/UI/Basepanel.cs) |
| JSON 驱动的区服列表 | 从配置读取 26 条模拟区服数据，每 5 条划为一组。切换分组时刷新右侧列表，按配置显示流畅、繁忙、爆满、维护及新服标记。 | [ServerInfo.json](Assets/StreamingAssets/ServerInfo.json) · [ChooseServerPanel.cs](Assets/Script/Login/Panel/ChooseServerPanel.cs) · [btnServerRightItem.cs](Assets/Script/Login/Panel/btnServerRightItem.cs) |
| 本地登录与选择回显 | 将模拟账号和登录设置保存在本机，支持记住密码和自动登录。根据区服 ID 找回上次选择，记录失效时重新打开选服页。 | [LoginMgr.cs](Assets/Script/Login/LoginMgr.cs) · [LoginPanel.cs](Assets/Script/Login/Panel/LoginPanel.cs) |

## 在 Unity 中运行

1. 使用 **Unity 2023.2.20f1** 打开工程。
2. 打开 [LoadingScene](Assets/Scenes/LoadingScene.unity) 并点击 **Play**。
3. 完成注册和登录后，按分组切换并选择区服。点击「进入游戏」可跳转至用于演示场景切换的 [GameScene](Assets/Scenes/GameScene.unity)。

## 开发记录

- [2026-11-29](https://app.notion.com/p/2026-11-29-427f60d4ce05809b9230e2a710d64bd5?source=copy_link)
- [2026-12-03](https://app.notion.com/p/11-30-12-3-42bf60d4ce0580d8859ad6583a22c9c6?source=copy_link)
