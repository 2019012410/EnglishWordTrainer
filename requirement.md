# EnglishWords — Requirements Specification

## Document Control

| Field | Value |
|-------|-------|
| Project Name | EnglishWords — English Vocabulary Trainer |
| Version | 1.0 |
| Author | Based on M.E. Abramyan, 2023 |
| Platform | Unity 2D (Windows Desktop + Android Mobile) |
| Language | C# |

---

## 1. Functional Requirements

### FR-1: Scene Management

#### FR-1.1 Main Scene (`S0Main`)
- **FR-1.1.1** The application shall display a main menu with navigation buttons: Learn, Control, Results, Settings, Help.
- **FR-1.1.2** Each button shall navigate to its corresponding scene upon click.
- **FR-1.1.3** A header shall be displayed across all scenes, containing a title and left/right action buttons.
- **FR-1.1.4** The header shall be implemented as a reusable prefab (`Header`).

#### FR-1.2 Learn — Topic Selection (`S1Learn`)
- **FR-1.2.1** The scene shall display a dropdown (`Dropdown`) for selecting the difficulty level (1–4).
- **FR-1.2.2** Upon level change, a dynamically generated list of topic buttons shall be displayed.
- **FR-1.2.3** Topic names shall be derived from data file names (level prefix stripped).
- **FR-1.2.4** Clicking a topic button shall navigate to the Word List scene (`S6Learn2`), passing the selected topic index.

#### FR-1.3 Learn — Word List (`S6Learn2`)
- **FR-1.3.1** The scene shall display all words from the selected topic in a scrollable list.
- **FR-1.3.2** Each list item shall display the English word and its Russian translation.
- **FR-1.3.3** Clicking a word item shall play its corresponding audio pronunciation (MP3).
- **FR-1.3.4** A back button shall return to the Topic Selection scene (`S1Learn`).

#### FR-1.4 Control — Test Setup (`S2Control`)
- **FR-1.4.1** The scene shall provide a `ToggleGroup` for selecting the test type:
  - English → Russian (Type 0)
  - Russian → English (Type 1)
  - Audio → Russian (Type 2)
- **FR-1.4.2** The scene shall provide a dropdown for selecting the difficulty level (1–4).
- **FR-1.4.3** A dynamically generated list of topic toggles shall be displayed, allowing selection of one or multiple topics.
- **FR-1.4.4** A "Start Test" button shall navigate to the Test scene (`S7Control2`), initializing the test with selected parameters.

#### FR-1.5 Test Execution (`S7Control2`)
- **FR-1.5.1** The scene shall display one question at a time, consisting of a prompt and five answer choices.
- **FR-1.5.2** For Type 0 (En→Ru): the prompt shall be an English word; choices shall be Russian translations.
- **FR-1.5.3** For Type 1 (Ru→En): the prompt shall be a Russian word; choices shall be English translations.
- **FR-1.5.4** For Type 2 (Au→Ru): the prompt shall be `[Audio]` with automatic playback; choices shall be Russian translations.
- **FR-1.5.5** A progress bar shall show the current position within the test question sequence.
- **FR-1.5.6** The current rating (percentage) shall be displayed and updated live.

#### FR-1.6 Results Scene (`S5Results`)
- **FR-1.6.1** The scene shall display a scrollable list of all saved test results.
- **FR-1.6.2** Each result entry shall show: date/time, topics, test type, rating, grade.
- **FR-1.6.3** Clicking a result entry shall open a dialog window with full test details (answers, errors, questions, word count, start time).
- **FR-1.6.4** A dropdown menu shall provide sorting options (by time, by rating, by topic).
- **FR-1.6.5** A dropdown menu shall provide filter options (all results, best results per topic).

#### FR-1.7 Settings Scene (`S4Settings`)
- **FR-1.7.1** The scene shall provide options for:
  - Default difficulty level
  - Topic name display format
  - Other configurable parameters
- **FR-1.7.2** Settings shall persist across application sessions via ScriptableObject serialization.

#### FR-1.8 Help Scene (`SHelp`)
- **FR-1.8.1** The scene shall display program documentation in a scrollable view.
- **FR-1.8.2** Content shall be loaded from the `help.txt` resource file.
- **FR-1.8.3** Keyboard shortcut reference shall be included.

---

### FR-2: Data Management

#### FR-2.1 Vocabulary Data
- **FR-2.1.1** Each vocabulary data file shall be a UTF-8 text file in `Resources/Data/`.
- **FR-2.1.2** File naming convention: `{level}.{index}. {TopicName (Russian)}. {TopicName (English)}.txt`.
- **FR-2.1.3** Each line shall follow the format: `english_word#level\audio_id#russian_translation`.
- **FR-2.1.4** The application shall load all data files at startup via `Resources.LoadAll<TextAsset>("Data")`.
- **FR-2.1.5** Files shall be filtered by level prefix (`{level}.`) when populating topic lists.

#### FR-2.2 Audio Assets
- **FR-2.2.1** Audio files shall be stored as MP3 files in `Resources/Sounds/{level}/`.
- **FR-2.2.2** File naming: `{audio_id}.mp3`, where `audio_id` corresponds to the value in data files.
- **FR-2.2.3** Audio shall be loaded and played via Unity's `AudioSource` component.

#### FR-2.3 Global State (GameData)
- **FR-2.3.1** All application state shall be managed by a single ScriptableObject instance (`DataScript` / `GameData`).
- **FR-2.3.2** The object shall persist across scene loads (do-not-destroy behavior).
- **FR-2.3.3** Serializable fields shall include: `level`, `data` (topic list), `topics` (current-level topics), `words`, `testType`, `testTopics`, `results`.

---

### FR-3: Testing Algorithm

#### FR-3.1 Question Generation
- **FR-3.1.1** Every word from the selected topic(s) shall be presented exactly twice (in random order).
- **FR-3.1.2** The same word shall not appear consecutively or with only one other question in between (whenever possible).
- **FR-3.1.3** For each question, exactly 5 answer choices shall be displayed.
- **FR-3.1.4** The correct answer shall be randomly placed among the 5 choices.
- **FR-3.1.5** The 4 incorrect choices shall be randomly selected from other words in the test set.

#### FR-3.2 Error Handling
- **FR-3.2.1** On an incorrect answer, the correct word and the mistakenly chosen word shall be displayed.
- **FR-3.2.2** Both the correct word and the mistakenly chosen word shall be added to the end of the question queue (2 extra questions per error).
- **FR-3.2.3** The current question shall remain active; the user must select the correct answer from the remaining choices (choices reduced by 1).

#### FR-3.3 Rating Computation
- **FR-3.3.1** Rating formula: `Rating = ((Answers − Errors) / Questions)²` when `Answers > Errors`, otherwise `0`.
- **FR-3.3.2** The rating shall be expressed as a float in [0.0, 1.0] (displayed as percentage).
- **FR-3.3.3** Maximum rating (100%) requires completing all questions with zero errors.

#### FR-3.4 Grade Assignment
- **FR-3.4.1** Grade 3: 60% ≤ rating < 70%
- **FR-3.4.2** Grade 4: 70% ≤ rating < 85%
- **FR-3.4.3** Grade 5: rating ≥ 85%
- **FR-3.4.4** Grade 2: rating < 60% (result not saved)

#### FR-3.5 Result Persistence
- **FR-3.5.1** Test results shall be saved only when rating ≥ 60%.
- **FR-3.5.2** Saved data: Answers, Errors, Questions, Type, Level, Topics, WordCount, StartTime.
- **FR-3.5.3** Results shall be serialized in Pipe-delimited format: `Answers|Errors|Questions|Type|Level|Topics|WordCount|StartTime`.
- **FR-3.5.4** Results shall persist across application sessions.

---

### FR-4: User Interface

#### FR-4.1 Header Prefab
- **FR-4.1.1** A reusable header prefab shall be used across all scenes.
- **FR-4.1.2** The header shall display the scene title.
- **FR-4.1.3** Left button: context-dependent (back navigation or scene-specific action).
- **FR-4.1.4** Right button: context-dependent dropdown menu trigger.
- **FR-4.1.5** The header shall support keyboard shortcuts (F3 for left button, F4 for right button).

#### FR-4.2 Dropdown Menu System
- **FR-4.2.1** Right-click or button press on the header right button shall open a dropdown menu.
- **FR-4.2.2** Menu commands shall be defined per scene via subclassing.
- **FR-4.2.3** Disabled commands shall appear grayed out.
- **FR-4.2.4** The currently selected command shall be marked with an asterisk (*).

#### FR-4.3 Dialog Window System
- **FR-4.3.1** Modal dialog windows shall be implemented using additional Canvas objects.
- **FR-4.3.2** Dialogs shall support customizable title, message body, and button configuration.
- **FR-4.3.3** The dialog system shall be reusable across scenes.

#### FR-4.4 Dynamic List Creation
- **FR-4.4.1** Topic lists, word lists, and toggle lists shall be created by instantiating prefabs.
- **FR-4.4.2** Prefab buttons shall be configured at runtime with text labels and click handlers.
- **FR-4.4.3** Lists shall be scrollable using `ScrollRect` + `Scrollbar`.

#### FR-4.5 Keyboard Navigation
- **FR-4.5.1** F1: Open Help scene.
- **FR-4.5.2** F2: Open Settings scene.
- **FR-4.5.3** F3: Trigger left header button action.
- **FR-4.5.4** F4: Trigger right header button action.
- **FR-4.5.5** F5: Open Learn scene.
- **FR-4.5.6** F6: Open Control scene.
- **FR-4.5.7** F7: Open Results scene.
- **FR-4.5.8** Esc: Exit application.

---

### FR-5: Cross-Platform Support

- **FR-5.1** The application shall function on Windows desktop.
- **FR-5.2** The application shall function on Android mobile devices.
- **FR-5.3** UI shall adapt to different screen resolutions via Unity Canvas Scaler.
- **FR-5.4** Touch input shall be supported on mobile (button presses, scrolling).

---

## 2. Non-Functional Requirements

### NFR-1: Performance
- **NFR-1.1** Scene transitions shall complete within 1 second.
- **NFR-1.2** Audio playback shall start within 200ms of user interaction.
- **NFR-1.3** Dynamic list creation for up to 50 topics shall complete within 500ms.
- **NFR-1.4** The application shall maintain 30+ FPS on target devices.

### NFR-2: Usability
- **NFR-2.1** All interactive elements shall have clear visual feedback (color change on hover/press).
- **NFR-2.2** Text shall be legible at all supported resolutions (minimum 12pt equivalent).
- **NFR-2.3** Color coding shall be used to distinguish test grades and rating ranges.

### NFR-3: Maintainability
- **NFR-3.1** Code shall follow C# naming conventions.
- **NFR-3.2** Scene-specific scripts shall be separated from shared utility scripts.
- **NFR-3.3** Prefabs shall be used for all reusable UI components.
- **NFR-3.4** Resource paths shall be defined as constants (no magic strings).

### NFR-4: Data Integrity
- **NFR-4.1** ScriptableObject serialization shall preserve all field values across editor play/stop cycles.
- **NFR-4.2** Corrupted data files shall not crash the application (graceful error handling).
- **NFR-4.3** Invalid test results (e.g., from corrupted save data) shall be filtered out on load.

---

## 3. Constraints

- **C-1** The application targets Unity's built-in UI system (not UI Toolkit / UXML).
- **C-2** All resources are loaded from `Resources` folders (no AssetBundles or Addressables).
- **C-3** Data file format uses `#` as field separator and `\` as the English-audio / Russian delimiter.
- **C-4** ScriptableObject is used as the sole persistent storage mechanism (no `PlayerPrefs` for core data).
- **C-5** .NET DateTime is not serializable in Unity; dates are stored as formatted strings (`yy.MM.dd HH:mm`).
