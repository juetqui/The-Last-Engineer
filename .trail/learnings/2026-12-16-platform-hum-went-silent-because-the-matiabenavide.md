---
title: "Platform hum went silent because the level exceeded Unity's real voice limit; the limit is now 64 and the hum has normal priority"
author: Matiabenavide
date: 2026-12-16
branch: fix/platform-hum-cutoff
id: l-14fc6377
scope: repo
status: active
src: agent
touches:
  - TheLastEngineer/Assets/Art-2/AssetsFer/FBXs/Reemplazar/Prefabs/Plataformas/Plataformas/PLTF_Plataforma_00.prefab
  - TheLastEngineer/Assets/Art-2/Shaders/Shader Materials/M_PlatformScanner.mat
  - TheLastEngineer/Assets/Art-2/Shaders/Shader_Graphs/S_PlatformScanner.shadergraph
  - TheLastEngineer/Assets/Art-2/Shaders/Shader_Graphs/S_PlatformStop.shadergraph
  - TheLastEngineer/Assets/Prefabs/Level/Loading Canvas.prefab
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/EmissiveListener.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformAudio.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/PlatformController.cs
  - TheLastEngineer/Assets/Scripts/Gameplay/Platform/StationScannerEffect.cs
  - TheLastEngineer/ProjectSettings/AudioManager.asset
---

## Decided
- The hum cut off because the level plays more sounds at once than the 32 real voices Unity was mixing. Over the limit Unity silences the least important sources first, and the hum had a lower priority than everything else.
- The user raised the real voices to 64 and gave the hum the same default priority as the other sounds. This supersedes the earlier choice of a low hum priority so one-shots win voices.
- The per-platform debug toggle stays in the hum component for future tests, but the diagnostic log that used it was removed at the user's request. The toggle does nothing on its own.

## Tried and ruled out
- Missing component, clip or event wiring, a clip that fades, and the platform losing power: at each cut the source was still playing at full volume and powered, only virtual.
- Estimating the voice count by counting sources in the scene file: it gave about 20, the running level had 37 to 47.

## Watch out
- A virtual source still reports as playing at its normal volume. Check whether it is virtual before suspecting the code.
- The CPU cost of 64 real voices was not measured; the target is modest PCs.
- The old platform prefab still has the low priority.

In the code:
- ProjectSettings/AudioManager.asset m_RealVoiceCount 32 to 64; PLTF_Plataforma_00.prefab _priority 160 to 128; the PlatformAudio.cs default and PlataformasViejas/Plataforma.prefab are still 160
- PlatformAudio._debug; AudioSource.isVirtual
- Log evidence: audible with 30-31 sources playing, virtual with 37-45
