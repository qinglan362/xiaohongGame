# 明天也顺路 · Same Way Tomorrow

**[在电脑浏览器里开始故事](https://xiaohongbushilv.online/sameway/)**

![栖湾大学河岸的陈屿和林一禾](Assets/StreamingAssets/art/cover.jpg)

> 我说南门见。她说，刚好顺路。<br>
> 很久以后我才知道，她宿舍就在三教楼下。

一部以中国大学校园为背景的中文互动绘本。陈屿爱收集声音，林一禾喜欢画房子。两个新生从一张拿反的地图开始，在图书馆传便签，在雨里挪一挪伞柄，后来还得想办法把两个城市的日历对在一起。

十二章，一个圆满的结局。你给猫取的名字、陪她走过的路、写在照片背后的那一行字，都会留在故事里。

## 怎么玩

在封面点「开始故事」，或按空格。从报到那天走到婚礼，再到一个不用赶车的星期天。十一段小互动里，有些事情要两个人一起做，有些时候只要坐一会儿。每一章结束，照片背面都有一篇一禾的手记。

| 操作 | 鼠标或按键 |
| --- | --- |
| 显示整句、继续 | 点击画面、空格或回车 |
| 做出选择 | 点击选项或数字键 |
| 回到上一句、打开对白回看 | 左方向键、L |
| 自动阅读、隐藏对白 | A、H |
| 回忆手册、书签、旅途设置 | B、S、Esc |
| 全屏、静音 | F、M |

进度、三枚手动书签、已收集的手记和小镇都保存在本机。网页版使用当前网站的浏览器本地存储。清除该网站的数据或关闭隐私浏览窗口可能丢失进度，Windows 版另存。可以在设置中调整音量、文字速度、整句显示、大号对白和减少动效。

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

用电脑浏览器访问 [本地预览](http://127.0.0.1:8848/sameway/)。Unity 的 Web 构建需要正确的 HTTP 响应头，直接双击 HTML 无法载入压缩包。服务器可以参考 [Nginx 配置](Tools/SameWay.nginx.conf)。`node Tools/WebPackage.cjs` 仅打包当前加载器引用的资源，并在 `Local/Deploy` 生成校验清单和网页压缩包。

```powershell
./Tools/Build.ps1 -Target Windows
./Builds/Windows/SameWayTomorrow.exe
```

## 修改与测试

* [Script.cs](Assets/Scripts/Script.cs) 用 15 个选择编号记录回忆。修改已有的编号、章节和句子顺序时，注意旧存档的兼容性。
* [Game.cs](Assets/Scripts/Game.cs) 负责流程，[Journal.cs](Assets/Scripts/Journal.cs) 负责存档，[Studio.cs](Assets/Scripts/Studio.cs) 按章节加载插图和声音。互动逻辑在 [Interactions.cs](Assets/Scripts/Interactions.cs) 和 [Walk.cs](Assets/Scripts/Walk.cs)，微缩场景在 [Campus.cs](Assets/Scripts/Campus.cs) 和 [Model.cs](Assets/Scripts/Model.cs)。
* 工程已包含运行用的字体和图片。新增汉字时，把 [LXGW WenKai Regular](https://github.com/lxgw/LxgwWenKai/tree/main/fonts/TTF) 和 [Ma Shan Zheng Regular](https://github.com/google/fonts/tree/main/ofl/mashanzheng) 分别放到 `Local/Fonts/Wen.ttf`、`Local/Fonts/Brush.ttf`。在装有 fonttools 的 Python 环境里运行 `python Tools/Subset.py`。
* 美术生成辅助脚本保留了标志、道具和压缩流程。重新导出插画需要自行提供同名的无损 PNG 原图到 `Local/Art`。常规构建、运行和测试直接读取仓库内素材。

在完成 Web 构建后，可用 Node.js 和本机 Chrome 运行端到端测试。测试浏览器使用独立的临时配置，截图和测试记录保存在 `Local/QA`。可用 `CHROME` 环境变量指定浏览器可执行文件。

```powershell
npm install --prefix Local --no-audit --no-fund playwright-core@1.56.1
node Tools/Controls.cjs
$env:ROUTE = '2'
node Tools/Walkthrough.cjs
```

## 素材说明

[画面、音频与字体来源](Documentation/Art.md)

插画、配乐和脚步声在制作阶段使用生成式工具创作。故事和代码有 AI 辅助。游戏运行期间不调用生成模型。
