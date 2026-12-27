# 明天也顺路 · Same Way Tomorrow

**[在电脑浏览器里开始故事](https://xiaohongbushilv.online/sameway/)**

![在栖湾大学南门，亲自走过去和她打个招呼](Documentation/SouthGate.jpg)

> 我说南门见。她说，刚好顺路。<br>
> 很久以后我才知道，她宿舍就在三教楼下。

一款可以在微缩校园里走动的中文恋爱叙事游戏。陈屿爱收集声音，林一禾喜欢画房子。两个新生从一张拿反的地图开始，在图书馆传便签，在雨里挪一挪伞柄，后来还得想办法把两个城市的日历对在一起。

十二章，一个圆满的结局。你给猫取的名字、陪她走过的路、写在照片背后的那一行字，都会留在故事里。

## 怎么玩

在封面点「开始故事」，用方向键走向拖着绿色行李箱的女生，按 E 打招呼。可以先绕去摸摸橘猫，也可以直接点她头顶的气泡。她会和你一起过桥。到暑假实习那一章，轮到你操控一禾，去海边找一段想寄给陈屿的声音。

十二章里有 39 个走动目标、11 段桌面互动。毕业前还要在草坪上找回被风吹散的四张照片。每一章结束，照片背面都有一篇一禾的手记。

![在图书馆找到她](Documentation/Library.jpg)

只想散散步时，从封面进入「校园漫步」任选 14 个地点，寻找 28 件路边小事。漫步时收集的发现会保留，主线仍从原来的地方继续。

| 操作 | 鼠标或按键 |
| --- | --- |
| 行走、快走 | WASD 或方向键，按住 Shift 快走，点击地面也能寻路 |
| 走近后互动、闲聊、寻找路边小事 | E、Q、G |
| 自动走向下一处目标 | 空格、点击气泡或下方指引 |
| 对话时自由走动、回到原对话 | Tab |
| 校园漫步时发现小事、切换地点 | 空格、Tab |
| 显示整句、继续 | 点击画面、空格或回车 |
| 做出选择 | 点击选项或数字键 |
| 回到上一句、打开对白回看 | 左方向键、L |
| 自动阅读、隐藏对白 | T、H |
| 回忆手册、书签、旅途设置 | B、K、Esc |
| 全屏、静音 | F、M |

进度、走路的位置、三枚手动书签、已收集的手记和小镇都保存在本机。线上、本地预览、离线文件和 Windows 客户端各自存档。清除网站数据、移动离线文件或关闭隐私浏览窗口可能丢失进度。可以在设置中调整音量、文字速度、整句显示、大号对白和减少动效。

封面还有「河畔小筑」。选好颜色，点击格子搭一层小屋或种树。右键拆一层，按住空白处左右拖动旋转小岛。

## 打开 Unity 工程

使用 Unity 6000.5.8f1，面向电脑浏览器和 Windows x64。剧情与选项写在 [Script.cs](Assets/Scripts/Script.cs)，插画和配乐随工程保存在 StreamingAssets 中。

1. 用 Unity Hub 打开仓库根目录。编辑器安装 Web Build Support 后即可构建网页。
2. 打开 `Assets/Scenes/南门.unity`，在 Game 视图运行。推荐先用 16:9 预览。
3. 通过「顺路」菜单构建网页版或 Windows 版。也可以关闭编辑器，在工程根目录运行下列 PowerShell 命令。若编辑器装在自定义目录，给构建脚本追加 `-Unity` 和 Unity.exe 路径。

```powershell
./Tools/Build.ps1 -Target Web
node Tools/Serve.cjs
```

用电脑浏览器访问 [本地预览](http://127.0.0.1:8848/sameway/)。装有 Node.js 时，构建脚本还会生成单文件版 `Builds/明天也顺路.html`，用新版 Chrome 或 Edge 双击打开即可离线玩。若是从编辑器构建的，在工程根目录运行 `node Tools/Offline.cjs` 生成该文件。双击根目录的 `Play.cmd` 会优先打开已构建的离线版，其次是 Windows 版，只有源码时会打开公开试玩网址。

服务器可以参考 [Nginx 配置](Tools/SameWay.nginx.conf)。`node Tools/WebPackage.cjs` 仅打包当前加载器引用的资源，并在 `Local/Deploy` 生成校验清单和网页压缩包。

```powershell
./Tools/Build.ps1 -Target Windows
./Builds/Windows/SameWayTomorrow.exe
```

## 修改与测试

* [Script.cs](Assets/Scripts/Script.cs) 用 15 个选择编号记录回忆。修改已有的编号、章节和句子顺序时，注意旧存档的兼容性。
* [Game.cs](Assets/Scripts/Game.cs) 负责流程，[Journal.cs](Assets/Scripts/Journal.cs) 负责存档，[Studio.cs](Assets/Scripts/Studio.cs) 按章节加载插图和声音。互动逻辑在 [Interactions.cs](Assets/Scripts/Interactions.cs) 和 [Walk.cs](Assets/Scripts/Walk.cs)，微缩场景在 [Campus.cs](Assets/Scripts/Campus.cs) 和 [Model.cs](Assets/Scripts/Model.cs)。
* [Stroll.cs](Assets/Scripts/Stroll.cs) 控制角色与相机，[Places.cs](Assets/Scripts/Places.cs) 负责地点和任务，[Footpath.cs](Assets/Scripts/Footpath.cs) 计算障碍和路径，[Doll.cs](Assets/Scripts/Doll.cs) 构建人物和动作。场景是用 Unity 网格实时绘制的，另有插画用于近景和回忆手册。
* 工程已包含运行用的字体和图片。新增汉字时，把 [LXGW WenKai Regular](https://github.com/lxgw/LxgwWenKai/tree/main/fonts/TTF) 和 [Ma Shan Zheng Regular](https://github.com/google/fonts/tree/main/ofl/mashanzheng) 分别放到 `Local/Fonts/Wen.ttf`、`Local/Fonts/Brush.ttf`。在装有 fonttools 的 Python 环境里运行 `python Tools/Subset.py`。
* 美术生成辅助脚本保留了标志、道具和压缩流程。重新导出插画需要自行提供同名的无损 PNG 原图到 `Local/Art`。常规构建、运行和测试直接读取仓库内素材。

在完成 Web 构建后，可用 Node.js 和本机 Chrome 运行端到端测试。测试浏览器使用独立的临时配置，截图和测试记录保存在 `Local/QA`。可用 `CHROME` 环境变量指定浏览器可执行文件。

```powershell
npm install --prefix Local --no-audit --no-fund playwright-core@1.56.1
node Tools/Explore.cjs
node Tools/Trips.cjs
node Tools/Controls.cjs
$env:ROUTE = '2'
node Tools/Walkthrough.cjs
```

Windows 也有独立测试版。它用临时存档检查两条路线、寻路和场景渲染，不读写玩家的进度。

```powershell
./Tools/Build.ps1 -Target Proof
./Tools/CheckWindows.ps1
```

## 素材说明

[画面、音频与字体来源](Documentation/Art.md)

插画、配乐和脚步声在制作阶段使用生成式工具创作。故事和代码有 AI 辅助。游戏运行期间不调用生成模型。
