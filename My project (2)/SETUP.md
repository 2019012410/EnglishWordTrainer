# EnglishWords — Setup Guide

This document describes how to set up the EnglishWords project in Unity after the C# scripts have been created.

## Current Fix Workflow

After the layout fixes, existing `.unity` scene files must be regenerated before pressing Play. The old generated scenes keep Unity's default centered `100 x 100` RectTransform values and will still show the broken centered UI.

In the Unity Editor, run:

```
Tools > EnglishWords > Full Setup (One Click)
```

This performs the required sequence:

1. Copy resources.
2. Generate all 8 scenes using the fixed `Canvas > Header + MainPanel` layout.
3. Configure Build Settings.
4. Ensure list prefabs in `Assets/Resources/Prefabs`.
5. Wire `GameData` and prefab references.
6. Open `S0Main`.

If the Unity Editor is closed, `run_setup.ps1` can perform the scene generation and reference wiring in batch mode. Do not run the batch script while the project is already open in Unity; Unity will reject a second instance.

## Prerequisites

- Unity 2021.3 LTS or newer
- .NET 4.x scripting runtime
- The EnglishWordsAssets folder must be adjacent to the Unity project folder

## Quick Setup (Automated)

In the Unity Editor:

1. **Copy Resources**: Tools > EnglishWords > Copy Resources
   - Copies all 190+ vocabulary data files to `Assets/Resources/Data/`
   - Copies all 3,500+ MP3 audio files to `Assets/Resources/Sounds/`
   - Copies `help.txt` to `Assets/Resources/`
   - Copies sprites to `Assets/Sprites/`

2. **Create GameData**: Tools > EnglishWords > Create GameData Asset
   - Creates the `GameData.asset` ScriptableObject in `Assets/Resources/`

3. **Generate Scenes**: Tools > EnglishWords > Generate All Scenes
   - Creates all 8 scenes in `Assets/Scenes/` with proper GameObject hierarchy

4. **Build Settings**: File > Build Settings
   - Add all 8 scenes in this order:
     0. S0Main
     1. S1Learn
     2. S2Control
     3. S7Control2
     4. S4Settings
     5. S5Results
     6. S6Learn2
     7. SHelp

## Manual Setup (if automated tools fail)

### 1. Resource Files

Copy from `EnglishWordsAssets/` into the project's `Assets/`:
```
EnglishWordsAssets/Resources/Data/*.txt    → Assets/Resources/Data/*.txt
EnglishWordsAssets/Resources/Sounds/*/     → Assets/Resources/Sounds/*/
EnglishWordsAssets/Resources/help.txt      → Assets/Resources/help.txt
EnglishWordsAssets/Sprites/gear.png        → Assets/Sprites/gear.png
```

### 2. Scripts

All `.cs` files are already in `Assets/Scripts/`. Verify Unity compiles them without errors.

### 3. GameData Asset

Right-click in Project window > Create > Game Data. Name it `GameData` and place in `Assets/Resources/`.

### 4. Scene Structure Per Scene

#### S0Main (build index 0)
- **Canvas** with Canvas Scaler (800×600 reference, scale with screen size)
- **Header** (prefab placeholder, add HeaderScript)
  - HText: "English Words"
  - HLButton: (hidden)
  - HRButton: "✕"
- **ButtonPanel** (VerticalLayoutGroup)
  - 5 buttons: Learn, Control, Results, Settings, Help
- **EventSystem**
- Attach `MainScript`

#### S1Learn (build index 1)
- **Canvas**, **EventSystem**
- **Header**: title "Learn — Topics", HLButton "←"
- **MainDropdown** (Dropdown with 4 level options)
- **Scroll View** > Viewport > **Content** (VerticalLayoutGroup)
- Attach `LearnScript` to Content

#### S6Learn2 (build index 6)
- **Canvas**, **EventSystem**
- **Header**: title "Words", HLButton "←"
- **Scroll View** > Viewport > **Content**
- Attach `Learn2Script` to Content
- Add **AudioSource** to Main Camera

#### S2Control (build index 2)
- **Canvas**, **EventSystem**
- **Header**: title "Control — Setup", HLButton "←"
- **TogglePanel** (HorizontalLayoutGroup) with 3 Toggles (En→Ru, Ru→En, Au→Ru) in a ToggleGroup
- **Scroll View** > Viewport > **Content** (for topic toggles)
- **StartButton**: "Start Test"
- Attach `ControlScript` to Content

#### S7Control2 (build index 3)
- **Canvas**, **EventSystem**
- **Header**: title "Test", HLButton "←"
- **ProgressBar** (Image, filled, green color)
- **MainPanel** (VerticalLayoutGroup): 6 buttons
  - Btn0 (question text, flexibleHeight=0.7)
  - Btn1-Btn5 (answer choices, flexibleHeight=1.0)
- Attach `Control2Script` to MainPanel
- Add **AudioSource** to Main Camera

#### S5Results (build index 5)
- **Canvas**, **EventSystem**
- **Header**: title "Results", HLButton "←"
- **Scroll View** > Viewport > **Content**
- Attach `ResultsScript` to Content
- Add `DialogWindowScript` to a separate overlay Canvas (sortingOrder=10)

#### S4Settings (build index 4)
- **Canvas**, **EventSystem**
- **Header**: title "Settings", HLButton "←"
- **Scroll View** > Viewport > **Content** (VerticalLayoutGroup)
  - AudioEnRuToggle (Toggle + label)
  - FontSizeSlider (Slider + label)
  - TopicsDisplayDropdown (Dropdown)
- Attach `SettingsScript` to Content

#### SHelp (build index 7)
- **Canvas**, **EventSystem**
- **Header**: title "Help", HLButton "←"
- **Scroll View** > Viewport > **Content**
  - Text object for displaying help content
- Attach `HelpScript` to Content

### 5. Prefab Creation

Create these prefabs in `Assets/Prefabs/`:

- **MainButton.prefab**: Button + Text, attach `MainButtonScript`
- **MainToggle.prefab**: Toggle + Text, attach `MainToggleScript`
- **ResultItem.prefab**: Button + Text for results display

### 6. Component Wiring

After scene creation, in each scene's Inspector:
1. Drag `GameData` asset to each script's `data` field
2. Drag prefabs to the appropriate `mainButton`/`mainToggle` fields
3. Wire up button onClick events
4. Configure header left/right button navigation targets

### 7. Test

1. Run from S0Main scene
2. Click Learn → verify topic list appears
3. Click a topic → verify word list with audio playback
4. Go to Control → select test type + topics → Start Test
5. Answer questions → verify rating updates and progress bar
6. Complete test → verify results are saved and displayed
