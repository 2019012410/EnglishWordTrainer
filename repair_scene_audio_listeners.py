from pathlib import Path
import re
import sys


SCENE_DIR = Path("My project (2)") / "Assets" / "Scenes"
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


def find_block(text, marker_index):
    start = text.rfind("--- !u!1 &", 0, marker_index)
    if start < 0:
        raise ValueError("Could not find Main Camera GameObject block start")

    next_block = text.find("\n--- !u!", marker_index)
    if next_block < 0:
        next_block = len(text)
    else:
        next_block += 1

    return start, next_block


def unique_file_id(text, preferred):
    used = {int(value) for value in re.findall(r"&(\d+)", text)}
    candidate = preferred
    while candidate in used or candidate <= 0:
        candidate += 1000003
    return candidate


def repair_scene(path):
    text = path.read_text(encoding="utf-8-sig")
    if "AudioListener:" in text:
        return False, "already has AudioListener"

    marker = "  m_Name: Main Camera"
    marker_index = text.find(marker)
    if marker_index < 0:
        raise ValueError(f"{path.name}: Main Camera not found")

    block_start, block_end = find_block(text, marker_index)
    game_object_block = text[block_start:block_end]
    go_match = re.search(r"--- !u!1 &(\d+)\nGameObject:", game_object_block)
    if not go_match:
        raise ValueError(f"{path.name}: Main Camera GameObject id not found")
    game_object_id = int(go_match.group(1))

    component_matches = re.findall(r"  - component: \{fileID: (\d+)\}", game_object_block)
    if not component_matches:
        raise ValueError(f"{path.name}: Main Camera component list not found")

    listener_id = unique_file_id(text, game_object_id + 81)
    insertion = f"  - component: {{fileID: {listener_id}}}\n"
    component_insert_at = game_object_block.rfind("  m_Layer:")
    if component_insert_at < 0:
        raise ValueError(f"{path.name}: component insertion point not found")

    updated_block = (
        game_object_block[:component_insert_at]
        + insertion
        + game_object_block[component_insert_at:]
    )
    text = text[:block_start] + updated_block + text[block_end:]

    listener_block = (
        f"--- !u!81 &{listener_id}\n"
        "AudioListener:\n"
        "  m_ObjectHideFlags: 0\n"
        "  m_CorrespondingSourceObject: {fileID: 0}\n"
        "  m_PrefabInstance: {fileID: 0}\n"
        "  m_PrefabAsset: {fileID: 0}\n"
        f"  m_GameObject: {{fileID: {game_object_id}}}\n"
        "  m_Enabled: 1\n"
    )

    audio_source_index = text.find("\n--- !u!82", block_start)
    if audio_source_index < 0:
        raise ValueError(f"{path.name}: AudioSource block not found after Main Camera")
    audio_source_index += 1
    text = text[:audio_source_index] + listener_block + text[audio_source_index:]

    path.write_text(text, encoding="utf-8")
    return True, f"added AudioListener {listener_id}"


def main():
    changed = 0
    for scene in TARGET_SCENES:
        path = SCENE_DIR / f"{scene}.unity"
        if not path.exists():
            print(f"[FAIL] {path} missing")
            return 1
        did_change, message = repair_scene(path)
        changed += int(did_change)
        print(f"[{'CHANGED' if did_change else 'OK'}] {scene}: {message}")

    print(f"AudioListener repair complete: {changed} scene(s) changed.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
