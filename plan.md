# EnglishWords — Code Plan & Logic Automaton Design

## Document Control

| Field | Value |
|-------|-------|
| Project | EnglishWords — English Vocabulary Trainer |
| Version | 1.0 |
| Engine | Unity (2D) |
| Language | C# |

---

## 1. Logic Automaton Design

The application is fundamentally event-driven with global state. Two deterministic finite automata (DFA) govern behavior: the **Scene Automaton** (navigation) and the **Test Automaton** (question flow).

---

### 1.1 Scene Automaton (Application-Level FSM)

The Scene Automaton defines valid navigation transitions between the application's eight scenes.

```
                         ┌──────────────┐
                         │   S0Main     │
                         │  (Main Menu) │
                         └──┬──┬──┬──┬──┘
                  F5/click │  │  │  │  │ F7/click
          ┌────────────────┘  │  │  │  └──────────────┐
          ▼                   │  │  │                  ▼
   ┌──────────────┐   F1     │  │  │  F2     ┌──────────────┐
   │  S1Learn     │◄─────────┘  │  └────────►│  S5Results   │
   │  (Topics)    │             │            │  (History)   │
   └──┬───────────┘    F6/click │            └──────────────┘
      │                         │
      │ select topic            │
      ▼                         ▼
   ┌──────────────┐    ┌──────────────┐
   │  S6Learn2    │    │  S2Control   │
   │  (Word List) │    │  (Test Setup)│
   └──────────────┘    └──────┬───────┘
                              │ start test
                              ▼
                       ┌──────────────┐
                       │  S7Control2  │
                       │  (Test Run)  │
                       └──────┬───────┘
                              │ test complete
                              ▼
                       ┌──────────────┐
                       │  S5Results   │
                       └──────────────┘

   ┌──────────────┐    ┌──────────────┐
   │  S4Settings  │    │   SHelp      │
   │  (Settings)  │    │  (Help)      │
   └──────────────┘    └──────────────┘
```

#### State Machine Definition

```
Q = { S0Main, S1Learn, S6Learn2, S2Control, S7Control2, S5Results, S4Settings, SHelp }

Σ = { nav_learn, nav_control, nav_results, nav_settings, nav_help,
      topic_selected, test_start, test_complete, back, esc }

δ: Q × Σ → Q

From S0Main:
  δ(S0Main, nav_learn)    = S1Learn
  δ(S0Main, nav_control)  = S2Control
  δ(S0Main, nav_results)  = S5Results
  δ(S0Main, nav_settings) = S4Settings
  δ(S0Main, nav_help)     = SHelp
  δ(S0Main, esc)          = EXIT

From S1Learn:
  δ(S1Learn, topic_selected) = S6Learn2
  δ(S1Learn, back)           = S0Main

From S6Learn2:
  δ(S6Learn2, back) = S1Learn

From S2Control:
  δ(S2Control, test_start) = S7Control2
  δ(S2Control, back)       = S0Main

From S7Control2:
  δ(S7Control2, test_complete) = S5Results
  δ(S7Control2, back)          = S2Control  (abort test)

From S5Results:
  δ(S5Results, back) = S0Main

From S4Settings:
  δ(S4Settings, back) = S0Main

From SHelp:
  δ(SHelp, back) = S0Main

q₀ = S0Main
F = { EXIT }  (application termination)
```

---

### 1.2 Test Automaton (Question-Level FSM)

The test automaton governs the lifecycle of a single question and the transitions driven by user answers.

```
                    ┌─────────────────────────────────────────┐
                    │                                         │
                    ▼                                         │
          ┌──────────────────┐                               │
          │   INIT           │                               │
          │   Prepare        │                               │
          │   question queue │                               │
          └────────┬─────────┘                               │
                   │                                          │
                   ▼                                          │
          ┌──────────────────┐     queue empty               │
    ┌────►│   PRESENT        ├──────────────────────────────►│
    │     │   Show question  │                               │
    │     │   + 5 choices    │                               │
    │     └──┬────────────┬──┘                               │
    │        │            │                                   │
    │  correct answer  wrong answer                           │
    │        │            │                                   │
    │        ▼            ▼                                   │
    │  ┌──────────┐  ┌──────────────────┐                    │
    │  │ CORRECT  │  │  ERROR           │                    │
    │  │ Answers++│  │  Errors++        │                    │
    │  │ Dequeue  │  │  Show correction │                    │
    │  │ qInd     │  │  Queue +2 words  │                    │
    │  └────┬─────┘  │  Reduce choices  │                    │
    │       │        └────────┬─────────┘                    │
    │       │                 │                               │
    │       │     user picks correct from remaining          │
    │       │                 │                               │
    │       │                 ▼                               │
    │       │        ┌──────────────────┐                    │
    │       │        │  AFTER_ERROR     │                    │
    │       │        │  Answers++       │                    │
    │       │        │  Dequeue qInd    │                    │
    │       │        └────────┬─────────┘                    │
    │       │                 │                               │
    │       ◄─────────────────┘                               │
    │       │                                                 │
    │       │  queue not empty                                │
    │       └─────────────────────────────────────────────────┘
    │
    │  queue empty
    ▼
┌──────────────┐
│  COMPLETE    │
│  Compute     │
│  final rating│
│  Save if ≥60%│
└──────────────┘
```

#### State Machine Definition (Test Automaton)

```
Q_test = { INIT, PRESENT, CORRECT, ERROR, AFTER_ERROR, COMPLETE }

Σ_test = { start, answer_correct, answer_wrong, error_resolved, queue_empty }

δ_test: Q_test × Σ_test → Q_test

δ_test(INIT, start)          = PRESENT
δ_test(PRESENT, answer_correct)  = CORRECT
δ_test(PRESENT, answer_wrong)    = ERROR
δ_test(ERROR, answer_correct)    = AFTER_ERROR
δ_test(CORRECT, queue_empty)     = COMPLETE
δ_test(CORRECT, ¬queue_empty)    = PRESENT
δ_test(AFTER_ERROR, queue_empty) = COMPLETE
δ_test(AFTER_ERROR, ¬queue_empty) = PRESENT

q₀_test = INIT
F_test  = { COMPLETE }
```

#### Test Automaton: Internal Variables

| Variable | Type | Initial Value | Description |
|----------|------|---------------|-------------|
| `words` | `List<WordInfo>` | Loaded from topic | All words in test scope |
| `testInd` | `List<int>` | 2× indices of words (shuffled) | Question queue (indices into `words`) |
| `ansInd` | `int` | 0 | Current question index within `testInd` |
| `qInd` | `int` | `testInd[ansInd]` | Index into `words` for current word |
| `Answers` | `int` | 0 | Cumulative correct answer count |
| `Errors` | `int` | 0 | Cumulative error count |
| `Questions` | `int` | `2 × words.Count` | Total questions (grows with errors) |
| `labels[0..5]` | `string[6]` | — | Prompt + 5 answer choice texts |
| `progress` | `float` | 0.0 | `ansInd / testInd.Count` |

#### Test Automaton: Transition Predicates

- `¬queue_empty` ≡ `ansInd < testInd.Count`
- `queue_empty` ≡ `ansInd >= testInd.Count`

#### Non-Consecutive Constraint

When selecting the next question index `qInd`, enforce:
```
qIndₙ ≠ qIndₙ₋₁  ∧  qIndₙ ≠ qIndₙ₋₂
```
If no candidate satisfies this constraint (rare, when `|words|` ≤ 2), relax to:
```
qIndₙ ≠ qIndₙ₋₁
```

---

### 1.3 Header Automaton (Per-Scene Header Behavior)

Each scene has a header with left/right buttons. The header behavior is parameterized by the active scene.

```
┌────────────────────────────────────────────────┐
│                  HeaderState                    │
│  scene         : SceneEnum                      │
│  leftAction    : Action                         │
│  rightMenu     : List<MenuCommand>               │
│  title         : string                          │
└────────────────────────────────────────────────┘
```

| Scene | Left Button Action | Right Button Menu |
|-------|--------------------|--------------------|
| S0Main | (none/hidden) | Navigation shortcuts |
| S1Learn | Back to S0Main | Level change |
| S6Learn2 | Back to S1Learn | Display options |
| S2Control | Back to S0Main | Level change, select-all |
| S7Control2 | Abort test | — |
| S5Results | Back to S0Main | Sort mode, filter mode |
| S4Settings | Back to S0Main | Reset defaults |
| SHelp | Back to S0Main | Section jump |

---

## 2. Code Architecture

### 2.1 Layer Diagram

```
┌─────────────────────────────────────────────────────┐
│                    SCENE SCRIPTS                     │
│  MainScript  LearnScript  Learn2Script  ControlScript│
│  Control2Script  ResultsScript  SettingsScript       │
│  HelpScript                                          │
├─────────────────────────────────────────────────────┤
│                SHARED UI COMPONENTS                   │
│  HeaderScript  MainButtonScript  MainToggleScript    │
│  DropdownMenuScript  DialogWindowScript              │
├─────────────────────────────────────────────────────┤
│                   DATA LAYER                         │
│  DataScript (ScriptableObject)                        │
│  ├── WordInfo (struct)                               │
│  ├── TestInfo (class)                                │
│  └── TestResult (serializable class)                  │
├─────────────────────────────────────────────────────┤
│                  RESOURCE LAYER                       │
│  Resources/Data/*.txt   Resources/Sounds/{level}/*.mp3│
│  Resources/help.txt                                   │
└─────────────────────────────────────────────────────┘
```

---

### 2.2 Class Descriptions

#### 2.2.1 Data Layer

##### `WordInfo` (struct)
```csharp
[System.Serializable]
public struct WordInfo
{
    public string En;   // English word/phrase
    public string Au;   // Audio file identifier (e.g., "263")
    public string Ru;   // Russian translation

    public WordInfo(string[] w);  // Constructor from split data line
}
```

##### `TestInfo` (class)
```csharp
[System.Serializable]
public class TestInfo
{
    public int Answers;       // Correct answers
    public int Errors;        // Wrong answers
    public int Questions;     // Total questions
    public int Type;          // 0=En→Ru, 1=Ru→En, 2=Au→Ru
    public int Level;         // Difficulty level
    public string Topics;     // Comma-separated topic names
    public int WordCount;     // Unique words in test
    public string StartTime;  // "yy.MM.dd HH:mm" format

    public TestInfo(DataScript data);  // New test constructor
    public TestInfo(string info);      // Deserialization constructor

    public float Rating { get; }  // ((Answers-Errors)/Questions)²
    public int Mark { get; }      // 2,3,4,5 based on Rating

    public override string ToString();  // Pipe-delimited serialization
}
```

##### `DataScript` (ScriptableObject)
```csharp
[CreateAssetMenu(fileName = "GameData", menuName = "Game Data", order = 51)]
public class DataScript : ScriptableObject
{
    // --- Serialized Fields ---
    [SerializeField] int level;
    [SerializeField] List<string> data;        // All topic names
    [SerializeField] List<string> topics;      // Topics for current level
    [SerializeField] List<WordInfo> words;     // Words for selected topic
    [SerializeField] List<TestInfo> results;   // Saved test results

    // --- Public Configuration Fields ---
    public int TestType;                       // 0-2
    public int CurrentTopicIndex;              // For Learn mode
    public string[] testTopics;               // Topics per level

    // --- Learn Mode ---
    public void Awake();                       // Load Resources & init
    public int Level { get; }
    public void SetLevel(int newLevel);       // Filter topics by level
    public int TopicCount { get; }
    public string Topic(int i);               // Display-friendly name

    // --- Word Loading ---
    public void LoadWords(int topicIndex);    // Parse data file → words
    public int WordCount { get; }             // words.Count

    // --- Test Engine ---
    public void InitTest();                   // Build shuffled 2× word queue
    public bool PrepareQuestion();            // Generate 5 choices, set labels
    public bool CheckAnswer(int choiceIndex); // Verify & update state
    public string GetCorrectAnswerInfo();     // For error display

    // --- Test State (non-serialized) ---
    List<int> testInd;                        // Question index queue
    int ansInd;                              // Current position in queue
    int qInd;                                // Current word index
    int Answers, Errors, Questions;          // Running counters
    string[] labels;                          // [0]=prompt, [1..5]=choices

    // --- Results ---
    public void SaveResult();                 // If rating ≥ 60%
    public List<TestInfo> Results { get; }    // Sorted results access
}
```

---

#### 2.2.2 Shared UI Components

##### `HeaderScript`
- Attached to the Header prefab
- Fields: `Text titleText`, `Button leftButton`, `Button rightButton`
- Provides abstract/virtual methods for left/right button actions
- Handles F3/F4 keyboard shortcuts
- Registers the header instance globally

##### `MainButtonScript`
- Attached to the `MainButton` prefab
- Fields: `Text label`, `Button button`
- Method: `Init(string text, int index, Action<int> onClick)`
- Handles click → invokes callback with button index (or `SiblingIndex`)

##### `MainToggleScript`
- Attached to the `MainToggle` prefab (extends `MainButtonScript`)
- Fields: `Toggle toggle`
- Method: `InitToggle(string text, int index, Action<int, bool> onToggle)`

##### `DropdownMenuScript`
- Base class for dropdown menus
- Fields: `List<MenuCommand> commands`
- Method: `Show()` / `Hide()`
- Abstract: `protected virtual void OnCommandSelected(int index)`
- Supports disabled commands and current-selection asterisk

##### `DialogWindowScript`
- Modal dialog implementation
- Methods: `Show(string title, string body, Action onOk, Action onCancel)`
- Supports configurable button text and single/multi-button modes
- Uses dedicated overlay Canvas for modal behavior

---

#### 2.2.3 Scene Scripts

| Script | Scene | Key Responsibilities |
|--------|-------|---------------------|
| `MainScript` | S0Main | Navigation button wiring, Esc handler |
| `LearnScript` | S1Learn | Dropdown for level, dynamic topic button list |
| `Learn2Script` | S6Learn2 | Word list display, audio playback on click |
| `ControlScript` | S2Control | Test type toggles, level dropdown, topic list, Start button |
| `Control2Script` | S7Control2 | Question display, answer buttons, progress bar, rating display |
| `ResultsScript` | S5Results | Results list, dialog on click, sort/filter menu |
| `SettingsScript` | S4Settings | Options toggles/dropdowns/sliders, save/restore |
| `HelpScript` | SHelp | Load help.txt, scrollable display |

---

### 2.3 Data Flow

```
┌──────────────────────────────────────────────────────────────┐
│                        STARTUP                                │
│  DataScript.Awake()                                           │
│    ├── Resources.LoadAll<TextAsset>("Data") → data list       │
│    ├── SetLevel(level) → topics list (filtered by level)      │
│    └── (results list already serialized)                      │
└──────────────────────────┬───────────────────────────────────┘
                           │
                           ▼
┌──────────────────────────────────────────────────────────────┐
│                      LEARN MODE                               │
│  S1Learn: User selects level (dropdown)                       │
│    └── data.SetLevel(newLevel) → topics updated               │
│  S1Learn: User selects topic (button click)                   │
│    └── data.LoadWords(topicIndex) → words list                │
│    └── Navigate to S6Learn2                                   │
│  S6Learn2: User clicks word item                              │
│    └── Play audio: Resources.Load<AudioClip>("Sounds/{level}/{id}")│
└──────────────────────────────────────────────────────────────┘

┌──────────────────────────────────────────────────────────────┐
│                     TEST MODE                                 │
│  S2Control: User configures test                              │
│    └── data.TestType = selected type                          │
│    └── data.SetLevel(selected level)                          │
│    └── data.testTopics = selected topics                      │
│  S2Control: User clicks "Start Test"                          │
│    └── data.LoadWords(topics) → words list                    │
│    └── data.InitTest() → shuffled 2× testInd                  │
│    └── Navigate to S7Control2                                 │
│  S7Control2: Question loop                                    │
│    └── data.PrepareQuestion() → labels[0..5]                  │
│    └── Update UI labels                                       │
│    └── User clicks answer button                              │
│    └── data.CheckAnswer(choiceIndex) → correct/wrong          │
│    └── Update rating display, progress bar                    │
│    └── If wrong: show correction, choices reduce               │
│    └── Loop until queue empty                                 │
│  S7Control2: Test complete                                    │
│    └── data.SaveResult() (if rating ≥ 60%)                    │
│    └── Navigate to S5Results                                  │
└──────────────────────────────────────────────────────────────┘

┌──────────────────────────────────────────────────────────────┐
│                    RESULTS MODE                               │
│  S5Results: Display saved results                             │
│    └── data.Results → sorted/filtered list                    │
│    └── Click result → DialogWindow with full TestInfo         │
│    └── Sort menu: by time / by rating / by topic              │
│    └── Filter menu: all / best per topic+type                 │
└──────────────────────────────────────────────────────────────┘
```

---

### 2.4 Key Algorithm: `DataScript.InitTest()`

```
Algorithm InitTest
Input:  words (List<WordInfo>), testTopics (string[])
Output: testInd (List<int>) — shuffled question index queue

1.  wordIndices ← empty list of int
2.  For each topicName in testTopics:
3.      Load all words from topicName data file
4.      Add their global indices to wordIndices
5.  testInd ← wordIndices (shuffled) + wordIndices (shuffled)
    // Ensures each word appears exactly twice
6.  Shuffle testInd using Fisher-Yates
7.  Enforce non-consecutive constraint:
8.      For i = 2 to testInd.Count-1:
9.          If testInd[i] == testInd[i-1] OR testInd[i] == testInd[i-2]:
10.             Find j > i where testInd[j] satisfies constraint
11.             Swap testInd[i] ↔ testInd[j]
12.             If no valid j found, skip constraint for this position
13. ansInd ← 0
14. Answers ← 0, Errors ← 0
15. Questions ← testInd.Count
16. Return
```

### 2.5 Key Algorithm: `DataScript.PrepareQuestion()`

```
Algorithm PrepareQuestion
Input:  testInd, ansInd, words, TestType
Output: labels[0..5] (string[]), qInd updated

1.  qInd ← testInd[ansInd]
2.  If TestType == 1 (Ru→En):
3.      labels[0] ← words[qInd].Ru          // Prompt: Russian
4.  Else If TestType == 0 (En→Ru):
5.      labels[0] ← words[qInd].En          // Prompt: English
6.  Else (TestType == 2, Au→Ru):
7.      labels[0] ← "[Audio]"               // Prompt: play audio
8.      PlayAudio(qInd)
9.  correctIndex ← Random(1, 5)             // Where correct answer goes
10. labels[correctIndex] ← (TestType==1) ? words[qInd].En : words[qInd].Ru
11. wrongPool ← { indices of words not equal to qInd }
12. Shuffle wrongPool, take first 4
13. For i = 1 to 5, i ≠ correctIndex:
14.     labels[i] ← correct translation of words[wrongPool[i]]
15. Return true
```

### 2.6 Key Algorithm: `DataScript.CheckAnswer(choiceIndex)`

```
Algorithm CheckAnswer
Input:  choiceIndex (0-based, 0=prompt, 1..5=answers)
Output: bool (correct?), updates internal state

1.  correctIndex ← position of correct answer in labels[1..5]
2.  If choiceIndex == correctIndex:
3.      Answers++
4.      ansInd++
5.      Return true
6.  Else:
7.      Errors++
8.      // Error handling:
9.      wrongWordIndex ← index of word user chose
10.     testInd.Add(qInd)           // Re-add correct word
11.     testInd.Add(wrongWordIndex) // Re-add wrong word
12.     ansInd++
13.     Return false
```

---

### 2.7 Prefab Hierarchy

```
Prefabs/
├── Header.prefab
│   ├── CanvasGroup (for fade control)
│   ├── Title (Text)
│   ├── LeftButton (Button + Image)
│   └── RightButton (Button + Image)
├── MainButton.prefab
│   ├── Button
│   └── Text (label)
├── MainToggle.prefab (variant of MainButton)
│   ├── Toggle
│   └── Text (label)
├── ResultItem.prefab
│   ├── Button
│   └── Multiple Text children (date, topics, rating, mark)
├── DialogWindow.prefab
│   ├── Canvas (sorting order: high)
│   ├── Panel (background overlay)
│   ├── TitleBar (Text)
│   ├── Content (Text, scrollable)
│   └── ButtonPanel
│       ├── OkButton
│       └── CancelButton
└── DropdownMenu.prefab
    ├── Canvas
    ├── Panel (menu background)
    └── VerticalLayoutGroup
        └── MenuItem prefabs (instantiated dynamically)
```

---

### 2.8 Scene Initialization Sequence

Each scene script follows a consistent initialization pattern in `Start()`:

```
1.  data ← FindObjectOfType<DataScript>()      // Get global state
2.  header ← FindObjectOfType<HeaderScript>()   // Get header reference
3.  Configure header (title, left/right actions)
4.  Instantiate dynamic UI elements (if any):
5.      For each item in data.Topics:
6.          btn ← Instantiate(MainButton, contentTransform)
7.          btn.Init(text, index, OnTopicClick)
8.  Wire up static UI elements (dropdowns, toggles, buttons)
9.  Restore saved scroll positions (from data.S2ScrollbarValue etc.)
```

---

### 2.9 Resource Path Constants

```csharp
public static class ResourcePaths
{
    public const string DataFolder      = "Data";
    public const string SoundsFolder    = "Sounds/{0}";      // {0} = level
    public const string AudioFormat     = "Sounds/{0}/{1}";  // {0}=level, {1}=id
    public const string HelpFile        = "help";
    public const string MainButtonPrefab = "MainButton";
    public const string HeaderPrefab     = "Header";
}
```

---

### 2.10 Error Handling Strategy

| Scenario | Handling |
|----------|----------|
| Data file unreadable | Skip file, log warning, continue with remaining files |
| Malformed data line | Skip line, log warning, continue parsing the file |
| Audio file not found | Skip playback, show visual indicator, no crash |
| Invalid saved result string (wrong format) | Skip entry, continue loading other results |
| Test with 0 words (no topics selected) | Show error dialog, prevent test start |
| Scene not found | Log error, return to S0Main |
