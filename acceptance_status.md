# EnglishWords 验收状态

日期：2026-06-14

## 当前结论

当前代码已达到“脚本可编译、主要 UI/导航链路具备运行时兜底、静态验收 0 failure / 0 warning”的状态，但尚不能声明最终验收完成，因为 Unity Editor 当前打开了项目，存在 `Temp/UnityLockfile`，无法从命令行完成 Play 模式实测。

## 已验证证据

- `dotnet build "My project (2)\My project (2).sln"` 通过：0 warning，0 error。
- `python verify_acceptance.py` 通过：0 failure，0 warning。
- Build Settings 已包含 8 个目标场景：
  - `S0Main`
  - `S1Learn`
  - `S2Control`
  - `S7Control2`
  - `S4Settings`
  - `S5Results`
  - `S6Learn2`
  - `SHelp`
- 8 个目标场景均能在 YAML 中找到：
  - `Header`
  - `MainPanel`
  - `EventSystem`
  - `Main Camera`
  - `AudioSource`
  - 恰好一个挂在 `Main Camera` 上的 `AudioListener`
- 需要滚动内容的场景均能找到 `Scroll View`：
  - `S1Learn`
  - `S2Control`
  - `S5Results`
  - `S6Learn2`
  - `SHelp`
- 所有词汇数据行格式有效。
- 所有词汇数据引用的 MP3 音频文件均存在。

## 本轮已修复

- 点击单词无声：
  - `WordInfo` 解析并保存音频所属等级。
  - `DataScript.PlayAudio()` 自动查找/创建 `AudioSource`。
  - 自动补 `AudioListener`，避免 `AudioSource` 播放但听不到。
  - 支持 `01.mp3` 这类两位编号兜底。
- 后续重新生成场景时：
  - `FullSetup.BuildCamera()` 会创建带 `AudioListener` 和 `AudioSource` 的 `Main Camera`。
- 当前已落盘场景：
  - 使用 `repair_scene_audio_listeners.py` 给 8 个目标场景的 `Main Camera` 添加并保存了 `AudioListener`。
  - `verify_acceptance.py` 已验证每个目标场景恰好一个 `AudioListener`，且挂在 `Main Camera` 上。
- 旧场景运行时：
  - `RuntimeUILayoutFixer` 会给主相机补 `AudioListener`。
- 控制页：
  - 未选择任何主题时，`Start Test` 按钮会禁用。
- 测试流程：
  - `S2Control` 初始化后的测试不会在 `S7Control2` 再次重置。
  - 单次测试结果最多保存一次，避免重复记录。
  - 测试完成和“没有选择单词”已区分，完成时会显示最终成绩并进入结果页；无数据时返回控制页。
  - 未完成测试不会被保存为成绩。
  - 结果记录保存可读主题名称，而不是裸 topic 索引。
- 结果页：
  - 没有手工配置 `DialogWindowScript` 时，会运行时创建结果详情弹窗。
  - 按时间排序时，最近结果优先显示。
- 快捷键：
  - 非主菜单场景现在也支持 `F1/F2/F5/F6/F7` 导航。
  - 除测试页外，`Esc` 会退出程序/Editor Play；测试页 `Esc` 保留为中断测试并返回控制页。
- 主题列表：
  - 资源主题按文件名稳定排序。
  - 设置里的主题显示模式会影响主题名称格式。
- 数据资源：
  - 修复 `2.04.В спальне и в ванной (In the bedroom and bathroom).txt` 中 `duvet` 缺少音频编号的问题。
  - 同步修复源目录 `EnglishWordsAssets`，防止重新复制资源后回退。

## 本地验收脚本

新增：

```text
python verify_acceptance.py
```

该脚本检查：

- Build Settings 场景顺序。
- 8 个目标场景的 `Header`、`MainPanel`、`EventSystem`、`Main Camera`、`AudioSource`。
- 场景关键 UI 对象：
  - `S0Main`: `ButtonPanel`, `BtnLearn`, `BtnControl`, `BtnResults`, `BtnSettings`, `BtnHelp`
  - `S1Learn`: `MainDropdown`
  - `S2Control`: `TogglePanel`, `StartButton`
  - `S7Control2`: `ProgressBar`, `TestButtonPanel`, `Btn0`-`Btn5`
  - `S4Settings`: `AudioEnRuToggle`, `TopicsDisplayDropdown`, `FontSizeValue`, `FontSizeSlider`
- 滚动场景的 `Scroll View`。
- 必需 UI prefab。
- 词汇数据格式。
- 词汇数据引用的音频文件是否存在。

当前输出为 0 failure，0 warning。

## 仍需 Unity Editor 复验

因为本轮已从磁盘修改了场景 YAML，如果 Unity Editor 提示场景文件已被外部修改，应选择从磁盘重新加载。也可以在 Unity Editor 中等待脚本编译完成后执行：

```text
Tools > EnglishWords > Full Setup (One Click)
```

然后逐项 Play 模式验收：

1. `S0Main`：Header 在顶部，5 个主菜单按钮居中，点击进入对应场景。
2. `S1Learn`：Level 下拉能刷新主题列表，点击主题进入 `S6Learn2`。
3. `S6Learn2`：单词列表可滚动，点击具体单词能播放声音。
4. `S2Control`：选择测试类型和至少一个主题后，`Start Test` 启用并进入测试。
5. `S7Control2`：问题、5 个答案、进度条显示正常；答错后错误选项禁用，选对后进入下一题。
6. `S5Results`：有结果时列表可滚动，点击结果出现详情弹窗。
7. `S4Settings`：设置项可改，返回学习页后主题显示模式生效。
8. `SHelp`：帮助文本可滚动。
9. Console 不应出现 `NullReferenceException`、`MissingReferenceException`、场景加载失败或音频缺失警告。

## 当前阻塞

- 项目正在 Unity Editor 中打开，检测到 `My project (2)\Temp\UnityLockfile`。
- 因此尚未能由命令行进行真实 Play 模式视觉/交互验收。
