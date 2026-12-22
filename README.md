# 零号协议 · 失控实验室

隔离失效，出口封锁。你在 R-07 实验室醒来，必须在倒计时结束前恢复供电、破解门禁，在巡逻机器人的监视下找到出路。

![实机画面 · 控制室入口](Media/Preview.jpg)

[下载实机演示](Media/Gameplay.mp4) · 3 分 12 秒。公开版录屏经过压缩并移除了音轨，游戏保留音乐和音效。

## 开始游戏

- **Windows**　下载并完整解压仓库，运行 `Windows/ZeroProtocol.exe`。请保留旁边的数据目录和动态链接库。
- **Unity**　在 Unity Hub 中添加 `Unity` 文件夹，使用 6000.6.8f1 打开，加载 [R07_Art 场景](Unity/Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity)，点击 Play。

第一步，进入标有 **CONTROL** 的控制室，靠近抽屉按 E，找到保险丝。遇到锁住的设备时，先看看附近的维修记录。

| 按键 | 操作 |
| --- | --- |
| WASD、鼠标 | 移动、观察 |
| Shift、空格 | 奔跑、跳跃 |
| E、F | 交互、手电筒 |
| Tab、M | 背包、地图 |
| Esc | 暂停 |
| F8、F9、F10、F11 | 音乐、帧率显示、性能模式、全屏 |

## 工程与素材

[Unity 资源与 C# 代码](Unity/Assets/ZeroProtocol) · [Photoshop 图层文件](Design/PSD) · [3ds Max 单件模型](Design/MAX) · [装配场景](Design/MaxScene) · [模型与贴图对应表](Design/AssetMap.txt)

本项目基于 ZeroProtocol_DevKit 制作，开发过程使用了 AI 辅助。部分素材包的作者和许可尚未核实，详见[来源说明](Design/Sources.txt)。仓库未授予第三方素材的再分发许可。
