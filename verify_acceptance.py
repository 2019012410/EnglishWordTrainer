from pathlib import Path
import re
import sys


PROJECT = Path("My project (2)")
ASSETS = PROJECT / "Assets"
RESOURCES = ASSETS / "Resources"
SCENES = ASSETS / "Scenes"

TARGET_SCENES = [
    "S0Main",
    "S1Learn",
    "S2Control",
    "S7Control2",
    "S4Settings",
    "S5Results",
    "S6Learn2",
    "SHelp",
]

SCROLL_SCENES = ["S1Learn", "S2Control", "S5Results", "S6Learn2", "SHelp"]
REQUIRED_PREFABS = ["MainButton.prefab", "MainToggle.prefab", "ResultItem.prefab"]
REQUIRED_SCENE_OBJECTS = {
    "S0Main": ["ButtonPanel", "BtnLearn", "BtnControl", "BtnResults", "BtnSettings", "BtnHelp"],
    "S1Learn": ["MainDropdown"],
    "S2Control": ["TogglePanel", "StartButton"],
    "S7Control2": ["ProgressBar", "TestButtonPanel", "Btn0", "Btn1", "Btn2", "Btn3", "Btn4", "Btn5"],
    "S4Settings": ["AudioEnRuToggle", "TopicsDisplayDropdown", "FontSizeValue", "FontSizeSlider"],
    "S5Results": [],
    "S6Learn2": [],
    "SHelp": [],
}


def read_text(path):
    return path.read_text(encoding="utf-8-sig", errors="replace")


def check(condition, message, errors):
    if condition:
        print(f"[OK] {message}")
    else:
        print(f"[FAIL] {message}")
        errors.append(message)


def warn(condition, message, warnings):
    if condition:
        print(f"[OK] {message}")
    else:
        print(f"[WARN] Missing: {message}")
        warnings.append(message)


def verify_build_settings(errors):
    path = PROJECT / "ProjectSettings" / "EditorBuildSettings.asset"
    text = read_text(path)
    paths = re.findall(r"path: Assets/Scenes/(.+?)\.unity", text)
    check(paths == TARGET_SCENES, "Build Settings scene order matches expected 8 scenes", errors)


def verify_scenes(errors, warnings):
    for scene in TARGET_SCENES:
        path = SCENES / f"{scene}.unity"
        check(path.exists(), f"{scene}.unity exists", errors)
        if not path.exists():
            continue

        text = read_text(path)
        for name in ["Header", "MainPanel", "EventSystem", "Main Camera"]:
            check(f"m_Name: {name}" in text, f"{scene} contains {name}", errors)

        check("AudioSource:" in text, f"{scene} has an AudioSource", errors)

        main_camera_id = None
        camera_name_index = text.find("  m_Name: Main Camera")
        if camera_name_index >= 0:
            block_start = text.rfind("--- !u!1 &", 0, camera_name_index)
            block_end = text.find("\n--- !u!", camera_name_index)
            if block_start >= 0:
                block = text[block_start:block_end if block_end >= 0 else len(text)]
                match = re.search(r"--- !u!1 &(\d+)\nGameObject:", block)
                if match:
                    main_camera_id = match.group(1)

        listener_matches = re.findall(
            r"--- !u!81 &\d+\nAudioListener:\n(?:.*\n)*?  m_GameObject: \{fileID: (\d+)\}\n",
            text,
        )
        check(len(listener_matches) == 1, f"{scene} has exactly one saved AudioListener", errors)
        check(
            main_camera_id is not None and listener_matches == [main_camera_id],
            f"{scene} AudioListener is attached to Main Camera",
            errors,
        )

        if scene in SCROLL_SCENES:
            check("m_Name: Scroll View" in text, f"{scene} contains Scroll View", errors)

        for object_name in REQUIRED_SCENE_OBJECTS.get(scene, []):
            check(f"m_Name: {object_name}" in text, f"{scene} contains {object_name}", errors)


def verify_prefabs(errors):
    prefab_dir = RESOURCES / "Prefabs"
    for prefab in REQUIRED_PREFABS:
        check((prefab_dir / prefab).exists(), f"Prefab exists: {prefab}", errors)


def verify_audio_refs(errors):
    data_dir = RESOURCES / "Data"
    sound_dir = RESOURCES / "Sounds"
    data_files = sorted(data_dir.glob("*.txt"))
    check(len(data_files) > 0, "Vocabulary data files exist", errors)

    total = 0
    malformed = []
    missing = []

    for file_path in data_files:
        for line_number, line in enumerate(read_text(file_path).splitlines(), 1):
            raw = line.strip()
            if not raw:
                continue

            parts = raw.split("#")
            if len(parts) != 3:
                malformed.append((file_path.name, line_number, raw))
                continue

            audio_parts = parts[1].strip().replace("/", "\\").split("\\")
            if len(audio_parts) < 2 or not audio_parts[0] or not audio_parts[1]:
                malformed.append((file_path.name, line_number, raw))
                continue

            total += 1
            audio_file = sound_dir / audio_parts[0] / f"{audio_parts[1]}.mp3"
            if not audio_file.exists():
                missing.append((file_path.name, line_number, raw, str(audio_file)))

    check(total > 0, "Vocabulary rows with audio references exist", errors)
    check(len(malformed) == 0, f"No malformed vocabulary rows ({len(malformed)} found)", errors)
    check(len(missing) == 0, f"No missing audio files for vocabulary rows ({len(missing)} found)", errors)

    if malformed:
        print("First malformed rows:")
        for item in malformed[:10]:
            print("  " + " | ".join(map(str, item)))

    if missing:
        print("First missing audio refs:")
        for item in missing[:10]:
            print("  " + " | ".join(map(str, item)))


def main():
    errors = []
    warnings = []

    check(PROJECT.exists(), "Unity project folder exists", errors)
    if not PROJECT.exists():
        return 1

    verify_build_settings(errors)
    verify_scenes(errors, warnings)
    verify_prefabs(errors)
    verify_audio_refs(errors)

    print("")
    print(f"Acceptance static check complete: {len(errors)} failure(s), {len(warnings)} warning(s).")
    if warnings:
        print("Warnings do not fail this static check, but should be cleared before final manual acceptance.")

    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
