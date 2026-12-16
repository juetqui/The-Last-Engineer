---
title: "Music and ambience go to the Music mixer channel, every other sound goes to SFX, and options save on every slider step"
author: Matiabenavide
date: 2026-12-16
branch: main
cost: { minutes: 1, tokens: 1526 }
id: l-b7f44dfd
scope: repo
status: active
src: agent
---

## Decided
Chosen by the user on 2026-12-16.
- Background music and the ambience loop both output to the Music channel, so the music slider controls them together. Every other sound goes to SFX.
- Scope: the build scenes plus every prefab, including prefabs no level uses, so none reaches a level unrouted.
- An EditMode test should fail when a prefab or build scene has an audio source with no mixer channel.
- The user asked that each slider change applies and saves at once, with the Back button doing both again as a safety net.

## Tried and ruled out
Options offered and not picked, none was tried:
- Music through SFX too: the music slider would control nothing.
- Ambience on SFX, like other environment sounds: the user chose the music slider for it.
- Only what the build uses: an unused prefab would still be unrouted if placed later.
- The whole project, with the HUB, old and test scenes: bigger diff and more merge conflicts.

## Watch out
- An audio source with no mixer channel ignores every volume slider, Master included.
- Setting an option to the value it already has raises no change event, so reapplying on Back needs its own path.

In the code:
- Assets/AudioMixer.mixer groups Music and SFX; AudioSource field OutputAudioMixerGroup
- AmbientMusicLoopTest1.wav and AmbientSounds.wav on the Camera of Assets/Prefabs/Level/CameraContainer.prefab and of the main menu scene
- Assets/Scripts/UI/Menus/GameSettings.cs (Set), Assets/Scripts/UI/Menus/OptionsPanel.cs (Commit)
