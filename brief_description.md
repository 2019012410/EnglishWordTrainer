# EnglishWords — English Vocabulary Trainer for Unity

## Overview

**EnglishWords** is a 2D Unity-based interactive trainer for learning English vocabulary. It provides a multi-level study system with themed word lists, audio pronunciation playback, and adaptive testing with a sophisticated rating algorithm. The application targets both desktop (Windows) and mobile (Android) platforms.

The project is based on the instructional book *"Разработка тренажера по изучению английских слов в среде Unity"* (Development of an English Word Trainer in Unity) by M.E. Abramyan, 2023.

## Key Features

- **Four difficulty levels** (1–4), each containing dozens of thematic word lists
- **Three testing modes**:
  - English → Russian translation (Type 0)
  - Russian → English translation (Type 1)
  - Audio pronunciation → Russian translation (Type 2)
- **Adaptive test algorithm**: incorrect answers add extra questions, ensuring thorough review of weak vocabulary; every word is tested at least twice
- **Rating system** using a squared-ratio formula: `Rating = ((Answers − Errors) / Questions)²`
- **Grade thresholds**: 3 (60–70%), 4 (70–85%), 5 (>85%); results saved only when rating ≥ 60%
- **Persistent settings** via Unity ScriptableObject (`DataScript` / `GameData`)
- **Audio playback** for all vocabulary items (MP3 files organized by level)
- **Results history** with sort/filter capabilities, detailed test info via dialog windows
- **Dropdown menus** for navigation and settings
- **Hotkey navigation** (F1–F7, Esc) for quick scene switching
- **Scrollable help screen** with program documentation

## Technical Stack

- **Engine**: Unity (2D project)
- **Language**: C#
- **UI System**: Unity UI (Canvas, Layout Groups, Scroll Views, Toggles, Dropdowns, Sliders)
- **Data Persistence**: ScriptableObject (`DataScript`) with serializable fields
- **Resource Loading**: `Resources.LoadAll<T>()` for data files and audio clips
- **Prefab Instantiation**: Dynamic creation of UI button lists and toggle panels

## Asset Inventory

| Category | Location | Count | Description |
|----------|----------|-------|-------------|
| Word Data Files | `EnglishWordsAssets/Resources/Data/` | ~190 | Themed vocabulary lists (UTF-8 text) |
| Audio Files | `EnglishWordsAssets/Resources/Sounds/1–4/` | ~3,500+ | MP3 pronunciation clips per level |
| Help Text | `EnglishWordsAssets/Resources/help.txt` | 1 | Hotkey reference and program info |
| Sprite | `EnglishWordsAssets/Sprites/gear.png` | 1 | Settings gear icon |

## Scene Architecture

| Scene | Internal Name | Purpose |
|-------|---------------|---------|
| Main | `S0Main` | Entry point with navigation buttons |
| Learn — Topics | `S1Learn` | Topic selection by level with dropdown |
| Learn — Words | `S6Learn2` | Word list with audio playback per topic |
| Control — Setup | `S2Control` | Test type, level, and topic selection |
| Control — Test | `S7Control2` | Active testing with progress bar and question display |
| Results | `S5Results` | Test history with sort/filter and detail dialogs |
| Settings | `S4Settings` | Program options (level, display style, etc.) |
| Help | `SHelp` | Scrollable help with keyboard shortcut reference |

## Core Data Structures

- `WordInfo` — struct with `En` (English), `Au` (audio file id), `Ru` (Russian)
- `DataScript` — ScriptableObject holding all app state: level, topics, words, test configuration, results list
- `TestInfo` — serializable class for individual test results with rating and grade computation

## Data File Format

Each vocabulary data file uses the format:
```
english_word#level\audio_id#russian_translation
```
- Fields separated by `#`
- The `\` character separates the English/audio section from the Russian translation
- `level` is an integer (1–4)
- `audio_id` references the MP3 file in `Resources/Sounds/{level}/`
