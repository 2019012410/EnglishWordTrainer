# EnglishWords Unity Project Fix Plan

## 目标

修复当前初步 Unity 项目中主界面 UI 集中挤在屏幕中间、Header 未出现在顶部、按钮引用未接线、导航可能失效等问题，使项目先达到一个可运行、可导航、可继续扩展的稳定基线。

本计划优先解决当前截图暴露的问题；PDF 完整一致性修复作为后续阶段处理。

---

## 现状诊断

### 1. UI RectTransform 没有正确布局

当前场景生成器 `Assets/Scripts/Editor/FullSetup.cs` 中的 `NewUI()` 只创建了 `RectTransform`：

```csharp
var go = new GameObject(name, typeof(RectTransform));
go.transform.SetParent(parent, false);
```

但没有设置：

- `anchorMin`
- `anchorMax`
- `pivot`
- `anchoredPosition`
- `sizeDelta`
- `offsetMin`
- `offsetMax`

Unity UI 对象默认会使用中心锚点和 `100 x 100` 大小，所以 `Header`、`ButtonPanel`、按钮和文本都会挤在画面中心。

### 2. LayoutGroup 只能排列子物体，不能定位父物体

`HorizontalLayoutGroup` 和 `VerticalLayoutGroup` 已经被添加到部分对象上，但它们只能控制子对象在父对象内部的排列，不能自动把父对象放到 Canvas 顶部或铺满屏幕。

因此即使 Header 内部有 `HorizontalLayoutGroup`，如果 Header 本身还是默认中心 100x100，它依然会显示在屏幕中间。

### 3. Header 引用未接线

`HeaderScript` 需要以下字段：

- `titleText`
- `leftButton`
- `leftButtonLabel`
- `rightButton`
- `rightButtonLabel`

但当前 `FullSetup.Step4_WireUpReferences()` 主要只自动接线 `data`、`mainButton`、`mainToggle`、`resultItemPrefab`，没有接线 Header 的 UI 字段。

### 4. MainScript 引用未接线

`MainScript` 需要：

- `header`
- `learnButton`
- `controlButton`
- `resultsButton`
- `settingsButton`
- `helpButton`

当前生成器创建了这些按钮，但没有把它们赋值给 `MainScript`。结果可能是画面显示按钮，但点击没有导航效果。

### 5. 主场景右按钮行为不正确

当前 `MainScript` 中右按钮配置为：

```csharp
rightAction: () => header.LoadScene(0)
```

这会重新加载主场景，而不是退出程序或隐藏按钮。按 PDF 基础版本，主场景可以让右按钮退出；如果实现 UnityE1，则应改成导航菜单。

### 6. Canvas 参考分辨率不适合当前竖屏 UI

当前 `CanvasScaler.referenceResolution = new Vector2(800, 600)`，偏横屏。PDF 项目主要按移动端竖屏布局调试，建议先改为类似：

```csharp
referenceResolution = new Vector2(360, 640);
matchWidthOrHeight = 0.5f;
```

或者保留较大竖屏参考值，例如 `480 x 800`。

---

## 修复原则

1. 先修生成器，再重新生成场景。
2. 不在 Unity Inspector 里手工逐个拖引用作为主要方案，避免下次重新生成又丢失。
3. 所有自动生成 UI 都必须有明确的锚点和尺寸策略。
4. 脚本既支持生成器接线，也提供 `Awake/Start` 自动查找兜底。
5. 每个阶段完成后立刻在 Unity Play 模式中验证，避免一次性大改后难定位问题。

---

## 阶段 0：安全准备

### 0.1 退出 Play 模式

确保 Unity 不在 Play 模式，避免保存场景或运行生成器时状态混乱。

### 0.2 备份当前场景

建议在修复前备份：

- `Assets/Scenes/S0Main.unity`
- `Assets/Scenes/S1Learn.unity`
- `Assets/Scenes/S2Control.unity`
- `Assets/Scenes/S4Settings.unity`
- `Assets/Scenes/S5Results.unity`
- `Assets/Scenes/S6Learn2.unity`
- `Assets/Scenes/S7Control2.unity`
- `Assets/Scenes/SHelp.unity`

如果使用版本控制，先提交当前初始状态。

### 0.3 清理 Console

修复前清空 Unity Console，后续只看新错误。

---

## 阶段 1：修复 FullSetup UI 布局基础设施

修改文件：

- `My project (2)/Assets/Scripts/Editor/FullSetup.cs`

### 1.1 新增 RectTransform 辅助方法

增加通用 helper：

```csharp
private static RectTransform RT(GameObject go)
{
    return go.GetComponent<RectTransform>();
}

private static void Stretch(GameObject go, float left = 0, float right = 0, float top = 0, float bottom = 0)
{
    var rt = RT(go);
    rt.anchorMin = Vector2.zero;
    rt.anchorMax = Vector2.one;
    rt.offsetMin = new Vector2(left, bottom);
    rt.offsetMax = new Vector2(-right, -top);
}

private static void AnchorTop(GameObject go, float height)
{
    var rt = RT(go);
    rt.anchorMin = new Vector2(0, 1);
    rt.anchorMax = new Vector2(1, 1);
    rt.pivot = new Vector2(0.5f, 1);
    rt.anchoredPosition = Vector2.zero;
    rt.sizeDelta = new Vector2(0, height);
}

private static void AnchorBelowHeader(GameObject go, float headerHeight)
{
    var rt = RT(go);
    rt.anchorMin = Vector2.zero;
    rt.anchorMax = Vector2.one;
    rt.offsetMin = Vector2.zero;
    rt.offsetMax = new Vector2(0, -headerHeight);
}

private static void FillParent(GameObject go)
{
    Stretch(go);
}
```

### 1.2 修复 CanvasScaler

将：

```csharp
scaler.referenceResolution = new Vector2(800, 600);
```

改成：

```csharp
scaler.referenceResolution = new Vector2(360, 640);
scaler.matchWidthOrHeight = 0.5f;
```

### 1.3 修复 Header 位置

创建 Header 后立即：

```csharp
AnchorTop(headerObj, 60);
```

Header 子对象布局建议：

- `HLButton`: preferred width 50, preferred height 50
- `HText`: flexible width 1, preferred height 50
- `HRButton`: preferred width 50, preferred height 50

不要只设置 `minHeight`，还要设置 `preferredWidth/preferredHeight`。

### 1.4 修复文本 RectTransform

`MakeText()` 创建 Text 后，应让文本铺满父按钮：

```csharp
FillParent(go);
```

否则文字也可能保持默认 `100 x 100`，在按钮内偏移或裁切。

### 1.5 修复按钮 LayoutElement

扩展 `AddLE()`：

```csharp
private static void AddLE(GameObject go, int minH = 30, float flexH = 0f, int preferredW = -1, int preferredH = -1, float flexW = 0f)
{
    var le = go.AddComponent<LayoutElement>();
    le.minHeight = minH;
    le.flexibleHeight = flexH;
    le.flexibleWidth = flexW;
    if (preferredW > 0) le.preferredWidth = preferredW;
    if (preferredH > 0) le.preferredHeight = preferredH;
}
```

---

## 阶段 2：修复 S0Main 主界面

修改文件：

- `My project (2)/Assets/Scripts/Editor/FullSetup.cs`
- `My project (2)/Assets/Scripts/MainScript.cs`
- `My project (2)/Assets/Scripts/HeaderScript.cs`

### 2.1 创建 MainPanel

不要直接把 `ButtonPanel` 放在 Canvas 下并保持默认位置。

应创建：

```text
Canvas
├── Header
└── MainPanel
    └── ButtonPanel
```

`MainPanel` 铺满 Header 下方区域：

```csharp
AnchorBelowHeader(mainPanel, 60);
```

`MainPanel` 添加 `VerticalLayoutGroup`：

- `childAlignment = MiddleCenter`
- `childControlWidth = false`
- `childControlHeight = false`
- `childForceExpandWidth = false`
- `childForceExpandHeight = false`

### 2.2 ButtonPanel 使用固定内容布局

`ButtonPanel` 可使用 `VerticalLayoutGroup`：

- `spacing = 12`
- `childAlignment = MiddleCenter`
- `childControlWidth = true`
- `childControlHeight = true`
- `childForceExpandWidth = false`
- `childForceExpandHeight = false`

按钮尺寸：

- preferred width: 180
- preferred height: 50

### 2.3 移除不必要的 ContentSizeFitter

当前 `ButtonPanel` 上直接加 `ContentSizeFitter`，但没有完整设置，可能与 LayoutGroup 互相影响。主菜单可以不用 `ContentSizeFitter`，靠 LayoutElement 和父 LayoutGroup 即可。

### 2.4 主界面右按钮

基础版本建议：

- 主界面左按钮隐藏或禁用
- 主界面右按钮显示 `x`，绑定 `Application.Quit()`

`MainScript` 中改为：

```csharp
rightAction: () => header.OnClickHandler(-1)
```

---

## 阶段 3：修复脚本自动接线

### 3.1 HeaderScript 增加自动查找

在 `HeaderScript.Awake()` 中自动找子对象：

```csharp
private void Awake()
{
    if (titleText == null)
        titleText = transform.Find("HText")?.GetComponent<Text>();
    if (leftButton == null)
        leftButton = transform.Find("HLButton")?.GetComponent<Button>();
    if (rightButton == null)
        rightButton = transform.Find("HRButton")?.GetComponent<Button>();
    if (leftButtonLabel == null)
        leftButtonLabel = transform.Find("HLButton/Text")?.GetComponent<Text>();
    if (rightButtonLabel == null)
        rightButtonLabel = transform.Find("HRButton/Text")?.GetComponent<Text>();
}
```

### 3.2 MainScript 增加自动查找

在 `MainScript.Awake()` 或 `Start()` 开头：

```csharp
if (header == null)
    header = FindObjectOfType<HeaderScript>();

if (learnButton == null)
    learnButton = GameObject.Find("BtnLearn")?.GetComponent<Button>();
if (controlButton == null)
    controlButton = GameObject.Find("BtnControl")?.GetComponent<Button>();
if (resultsButton == null)
    resultsButton = GameObject.Find("BtnResults")?.GetComponent<Button>();
if (settingsButton == null)
    settingsButton = GameObject.Find("BtnSettings")?.GetComponent<Button>();
if (helpButton == null)
    helpButton = GameObject.Find("BtnHelp")?.GetComponent<Button>();
```

生成器接线仍然可以保留，但运行时自动查找能减少 Inspector 漏接导致的 NullReference。

### 3.3 FullSetup 中显式接线

生成 S0Main 时，创建按钮后直接给 `MainScript` 赋值：

- `mainScript.header = headerObj.GetComponent<HeaderScript>()`
- `mainScript.learnButton = BtnLearn.GetComponent<Button>()`
- `mainScript.controlButton = BtnControl.GetComponent<Button>()`
- `mainScript.resultsButton = BtnResults.GetComponent<Button>()`
- `mainScript.settingsButton = BtnSettings.GetComponent<Button>()`
- `mainScript.helpButton = BtnHelp.GetComponent<Button>()`

Header 创建后直接给：

- `header.titleText`
- `header.leftButton`
- `header.leftButtonLabel`
- `header.rightButton`
- `header.rightButtonLabel`

---

## 阶段 4：修复其他场景的基础布局

当前所有场景都由同一个生成器创建，因此主界面修完后，其他场景也要一起修。

### 4.1 通用结构

所有普通场景使用：

```text
Canvas
├── Header
└── MainPanel
```

`Header` 固定顶部高度 60。

`MainPanel` 铺满剩余区域。

### 4.2 S1Learn

结构建议：

```text
MainPanel
├── MainDropdown
└── Scroll View
```

布局：

- `MainDropdown`: 顶部，高 40
- `Scroll View`: 占用剩余高度

### 4.3 S2Control

结构建议：

```text
MainPanel
├── TogglePanel
├── Scroll View
└── StartButton
```

布局：

- `TogglePanel`: 高 50
- `Scroll View`: flexible height
- `StartButton`: 高 52

### 4.4 S6Learn2 / S5Results / SHelp

结构建议：

```text
MainPanel
└── Scroll View
```

`Scroll View` 铺满 `MainPanel`。

### 4.5 S7Control2

结构建议：

```text
MainPanel
├── ProgressBar
└── TestButtonPanel
    ├── Btn0
    ├── Btn1
    ├── Btn2
    ├── Btn3
    ├── Btn4
    └── Btn5
```

布局：

- `ProgressBar`: 高 12
- `TestButtonPanel`: 剩余高度
- 问题按钮 `Btn0`: 高度略大
- 答案按钮 `Btn1` 到 `Btn5`: 等高

### 4.6 S4Settings

结构建议：

```text
MainPanel
└── Scroll View
    └── Content
        ├── AudioEnRuToggle
        ├── TopicNameDropdown
        ├── VolumeSlider
        ├── ButtonFontSizeSlider
        └── ButtonHeightSlider
```

当前 Settings 只生成了部分控件，后续按 PDF 再补完整。

---

## 阶段 5：ScrollView 专项修复

`BuildScrollView()` 当前也没有完整设置 RectTransform。应设置：

### 5.1 Scroll View 铺满父容器

```csharp
FillParent(sv);
```

### 5.2 Viewport 铺满 Scroll View，但给右侧 Scrollbar 留空间

```csharp
Stretch(vp, 0, 18, 0, 0);
```

### 5.3 Content 顶部拉伸

```csharp
var rt = RT(content);
rt.anchorMin = new Vector2(0, 1);
rt.anchorMax = new Vector2(1, 1);
rt.pivot = new Vector2(0.5f, 1);
rt.anchoredPosition = Vector2.zero;
rt.sizeDelta = new Vector2(0, 0);
```

### 5.4 Scrollbar 固定右侧

```csharp
var rt = RT(sbObj);
rt.anchorMin = new Vector2(1, 0);
rt.anchorMax = new Vector2(1, 1);
rt.pivot = new Vector2(1, 0.5f);
rt.sizeDelta = new Vector2(18, 0);
rt.anchoredPosition = Vector2.zero;
```

### 5.5 Sliding Area / Handle 铺满

`Sliding Area` 和 `Handle` 都要设置合理锚点，否则滚动条 Handle 可能不可见。

---

## 阶段 6：重新生成场景

修改 `FullSetup.cs` 后，在 Unity 中执行：

```text
Tools > EnglishWords > Full Setup (One Click)
```

或者分步执行：

1. `Step 2: Generate All Scenes`
2. `Step 3: Configure Build Settings`
3. `Step 4: Wire Up References`
4. `Step 5: Open Main Scene`

如果资源已经复制过，`Step 1` 可以暂时跳过。

---

## 阶段 7：验证主界面

### 7.1 视觉验证

在 Unity Play 模式检查：

- Header 位于顶部
- Header 宽度铺满设备屏幕
- 标题居中显示
- 左按钮在左侧，右按钮在右侧
- 主菜单五个按钮垂直居中
- 按钮大小一致
- 文字没有挤压或溢出
- iPad Mini Simulator 竖屏下显示正常

### 7.2 功能验证

点击：

- `Learn` 进入学习场景
- `Control` 进入控制场景
- `Results` 进入结果场景
- `Settings` 进入设置场景
- `Help` 进入帮助场景

热键：

- `F1` Help
- `F2` Settings
- `F5` Learn
- `F6` Control
- `F7` Results
- `Esc` 退出 Play 或退出程序

### 7.3 Console 验证

Console 中不应出现：

- `NullReferenceException`
- `MissingReferenceException`
- `Scene ... couldn't be loaded`
- `Button has no target`
- `Font not found`

---

## 阶段 8：验证所有场景

### S1Learn

- Dropdown 出现在顶部
- 主题列表显示在 ScrollView 中
- 切换 Level 后列表刷新
- 点击主题进入 S6Learn2

### S6Learn2

- 单词列表可滚动
- 每项显示英文和俄文
- 点击单词可播放音频

### S2Control

- 三个测试类型 Toggle 正常显示
- 主题 Toggle 列表可滚动
- Start Test 按钮固定在底部或下方明显位置

### S7Control2

- 进度条可见
- 题目按钮和五个答案按钮不重叠
- 点击问题按钮可触发附加动作
- 答题后进度/评分更新

### S5Results

- 结果列表可滚动
- 点击结果能弹出详情
- 菜单按钮不跑偏

### S4Settings

- 设置项垂直排列
- Toggle/Slider 文本可读
- 修改设置后可影响对应 UI

### SHelp

- 帮助文本可滚动
- 文字没有超出 Viewport

---

## 阶段 9：PDF 一致性后续修复

当前项目仍有一些与 PDF 不一致的地方，应在 UI 基线稳定后再处理。

### 9.1 场景编号

PDF 正文使用：

- `S0Main`
- `S1Learn`
- `S2Control`
- `S3Results`
- `S4Settings`
- `S5Help`
- `S6Learn2`
- `S7Control2`

当前项目使用：

- `S5Results`
- `SHelp`

需要决定是继续保留当前命名，还是改回 PDF 命名。

### 9.2 持久化方式

PDF 后半段使用 `PlayerPrefs` 保存独立运行程序中的设置和结果。

当前需求文档里写过“只用 ScriptableObject”，这一点需要修正。

### 9.3 测试算法

PDF 的真实结构是：

- `remainInd`: 剩余待测词索引，初始每个词出现两次
- `testInd`: 当前题的题目词和五个选项

当前 plan 里把 `testInd` 写成完整题目队列，这与 PDF 不一致。后续代码也要按 PDF 真实算法核对。

### 9.4 UnityE1 到 UnityE6

后续若要满足 PDF 第 2 章扩展任务，需要补：

- UnityE1: Header 左按钮下拉导航菜单
- UnityE2: 快速测试和 `PreviousSceneIndex`
- UnityE3: `MainToggle` 和 `TestButton` 外观设置
- UnityE4: 帮助分章节与数字热键
- UnityE5: 主题列表显示测试成绩和颜色
- UnityE6: 结果页按单主题拆分、排序、过滤、星号标识、设置保存

---

## 建议修改顺序

1. 修改 `FullSetup.cs` 的 RectTransform helper。
2. 修复 `Header` 和 `MainPanel` 布局。
3. 修复 `MakeText()`，让文本铺满父对象。
4. 修复 `BuildMainBody()`。
5. 给 `HeaderScript` 和 `MainScript` 加自动接线兜底。
6. 重新生成 `S0Main`，只验证主界面。
7. 主界面通过后，再修复 `BuildScrollView()`。
8. 重新生成所有场景。
9. 逐场景验证。
10. 最后处理 PDF 命名、持久化、测试算法和 UnityE 扩展。

---

## 验收标准

满足以下条件即可认为第一轮修复完成：

- 主界面不再挤在屏幕中心。
- Header 固定在顶部。
- 主菜单按钮居中且大小一致。
- 所有导航按钮可点击并进入对应场景。
- 无 `NullReferenceException`。
- 所有普通场景至少有可见 Header 和 MainPanel。
- ScrollView 场景能显示内容且可滚动。
- iPad Mini Simulator 竖屏和 Game 视图 Free Aspect 下均无明显重叠。

---

## 风险点

1. 重新运行 Full Setup 会覆盖手工改过的场景。
2. 如果 Unity 正打开同一项目，命令行批处理验证会失败，日志中会出现 “another Unity instance is running”。
3. `ContentSizeFitter` 和 `LayoutGroup` 混用容易导致布局循环警告，应尽量减少不必要的 `ContentSizeFitter`。
4. 如果场景编号后续改回 PDF 命名，所有 `LoadScene(index)` 都要同步检查。
5. 自动查找对象依赖名称，生成器中对象命名必须稳定。

