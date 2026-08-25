# Moonmail

Moonmail is a story-driven 3D adventure about a postie who collects letters in a small town by day and delivers them to ghosts by night.

## Status

The project is currently at the vertical slice prototype foundation stage, before the main playable content has been implemented.

- Technical foundation: approximately 60% complete
- MVP content: approximately 10-15% complete
- Overall vertical slice progress: approximately one-third complete

### Completed

- Unity 6000.5.6f1 project with URP configured
- Keyboard and gamepad movement using the Input System
- CharacterController-based player movement
- Cinemachine isometric camera setup
- Interface-based interaction system and interaction prompt UI
- Repeatable Editor setup tool and project validator
- Placeholder player, mailbox, building, lamp, and ghost marker assets
- EditMode and PlayMode test foundation

### Not Yet Implemented

- Final environment, character, and audio assets
- Day/night system
- Letter quests and quest progression
- Ghosts and dialogue/choice system
- Journal, save/load, and start/end screens
- Final visual direction, polish, and full gameplay testing

## Requirements

- Unity Hub
- Unity 6000.5.6f1
- Unity Build Support for Windows

## Getting Started

1. Open the project through Unity Hub.
2. Open the `Assets/Moonmail/Scenes/MoonmailPrototype.unity` scene.
3. Open the `Tools > Moonmail > Project Setup` window.
4. Click `Setup Complete Prototype` for the initial setup or to recreate missing assets.
5. Press Play. Use WASD or a gamepad to move, then approach the mailbox to test the interaction flow.

## Tests

Run EditMode and PlayMode tests from `Window > General > Test Runner` in the Unity Editor.

Batchmode examples:

```powershell
Unity.exe -batchmode -projectPath C:\Users\cemre\MoonMail -runTests -testPlatform EditMode
Unity.exe -batchmode -projectPath C:\Users\cemre\MoonMail -runTests -testPlatform PlayMode
```

## Folder Structure

```text
Assets/Moonmail/Runtime   Runtime code
Assets/Moonmail/Editor    Repeatable Unity Editor tools
Assets/Moonmail/Tests     EditMode and PlayMode tests
Assets/Moonmail/Content   ScriptableObject content
Assets/Moonmail/Scenes    Prototype scenes
Assets/Moonmail/Prefabs   Placeholder prefabs
docs/                     Vision, architecture, art direction, and progress notes
```

## Next Steps

1. Build the town square and playable environment.
2. Add the day/night transition and basic lighting atmosphere.
3. Create the quest and dialogue flow for three letters.
4. Add ghost interactions, the journal, and completion conditions.
5. Replace placeholder content with final assets and verify the Windows build again.

See `docs/GAME_VISION.md`, `docs/TECHNICAL_ARCHITECTURE.md`, and `docs/BUILD_PROGRESS.md` for more detailed project decisions.