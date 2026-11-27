# HYP Audio Studio & Spatial Sound Engine

[![Unity](https://img.shields.io/badge/Unity-2021.3%20%7C%202022.3%20%7C%20Unity%206-black?style=flat-square&logo=unity)](https://unity.com/)
[![License](https://img.shields.io/badge/License-Standard%20Unity%20Asset-blue?style=flat-square)](LICENSE.md)
[![Platform](https://img.shields.io/badge/Platforms-Windows%20%7C%20macOS%20%7C%20Linux%20%7C%20Android%20%7C%20iOS%20%7C%20WebGL-success?style=flat-square)]()
[![Publisher](https://img.shields.io/badge/Publisher-WebSpider%20Studios-purple?style=flat-square)](https://webspiderstudios.com)

**HYP Audio Studio** is a professional-grade, dockable audio authoring suite and runtime acoustic engine for Unity. Engineered by **WebSpider Studios** as part of the sovereign **HYP Creative Suite**, it delivers procedural Foley & SFX generation, real-time dynamic stem cross-fading, 3D spatial acoustic zones, wall occlusion raycasting, and zero-allocation audio pooling.

---

## ⚡ Key Features

- **🎛️ Dockable In-Editor Studio (`Window > HYP > HypAudio Studio`)**:
  - Fully dockable modern Editor Window with dark DAW aesthetic.
  - Procedural sound generator: UI clicks, lasers, heavy impacts, explosions, power-up chimes, footsteps, and ambient drones.
  - Interactive audition player that lets you hear audio directly in the Editor before exporting.
  - 1-click lossless WAV synthesis (44.1kHz, 48kHz, or 96kHz) with automatic `HypAudioCue` generation.
- **🎼 Dynamic Stem Music Player (`HypDynamicMusicPlayer`)**:
  - Sample-accurate, DSP-synchronized multi-track audio playback.
  - Smooth gameplay-driven crossfading across layers (Ambient, Drums, Bass, Melody) using a single `Intensity` parameter.
- **🔊 3D Spatial Acoustic Zones (`HypSpatialZone`)**:
  - Box and Sphere trigger volumes with configurable reverb presets (Cave, Cathedral, Room, Forest, Underwater).
  - Scene View interactive gizmos and scale handles for rapid acoustic level design.
- **🧱 Dynamic Acoustic Occlusion (`HypOcclusionRaycaster`)**:
  - Real-time line-of-sight raycasting that dampens volume and applies low-pass filtering when obstacles block sounds.
- **🚀 Zero-Allocation Audio Pooling (`HypAudioManager`)**:
  - Pre-allocated, garbage-collection-free sound emitter pooling.
  - High-level static API: `Play2D()`, `PlayAtPosition()`, and `PlayAttached()`.
- **📦 Dual-Distribution Architecture**:
  - Supports installation via **Unity Package Manager (UPM via Git)**.
  - Supports **direct folder drag-and-drop** (`Assets/Plugins/HypAudio`).
  - Prepared for the **Unity Asset Store** and **Epic Fab**.

---

## 📥 Installation

### Method 1: Unity Package Manager (via Git URL)
1. Open Unity and go to **Window > Package Manager**.
2. Click the **`+`** icon in the top-left corner and choose **Add package from git URL...**.
3. Enter the repository URL:
   ```text
   https://github.com/VR-WebSpider/HypAudio.git
   ```
4. Click **Add**. Unity will resolve dependencies and load the package into your project.

### Method 2: Direct Folder Drag-and-Drop
1. Download or clone this repository.
2. Copy the entire `HypAudio` folder into your Unity project's `Assets/` or `Assets/Plugins/` directory:
   ```text
   YourProject/Assets/Plugins/HypAudio/
   ```
3. Unity will compile the assemblies automatically with zero configuration required.

---

## 🚀 Quick Start Guide

### 1. Generating SFX in the Editor
1. In Unity, go to **Window > HYP > HypAudio Studio** (or press `Tools > HYP Audio > Open Studio`).
2. Dock the window anywhere in your layout (e.g. next to the Inspector or Scene view).
3. Select a category (e.g., `Impact`, `Footstep`, `Laser`).
4. Click **▶ Audition Preview** to test the synthesized sound.
5. Click **💾 Synthesize & Save to Project** to generate a clean WAV file and ready-to-use `HypAudioCue` asset!

### 2. Playing Audio in Gameplay Code
```csharp
using UnityEngine;
using HypAudio;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private HypAudioCue _jumpCue;
    [SerializeField] private HypAudioCue _landCue;

    public void Jump()
    {
        // Plays a 2D sound
        HypAudioManager.Play2D(_jumpCue);
    }

    public void Land(Vector3 hitPoint)
    {
        // Plays a 3D positional sound with pitch & volume variations
        HypAudioManager.PlayAtPosition(_landCue, hitPoint);
    }
}
```

### 3. Dynamic Stem Music Integration
```csharp
using UnityEngine;
using HypAudio;

public class BattleMusicDirector : MonoBehaviour
{
    [SerializeField] private HypDynamicMusicPlayer _musicPlayer;

    private void Update()
    {
        // Dynamically adjust musical intensity based on enemy alert status
        float threatLevel = CalculateThreat(); // 0.0 = Calm, 1.0 = Intense Combat
        _musicPlayer.Intensity = threatLevel;
    }
}
```

---

## 📁 Package Structure

```
com.webspiderstudios.hypaudio/
├── package.json
├── package-icon.png
├── README.md
├── CHANGELOG.md
├── LICENSE.md
├── Runtime/
│   ├── HypAudio.Runtime.asmdef
│   ├── Core/               # Cues, AudioSource, and AudioManager
│   ├── Spatial/            # Spatial Zones & Occlusion
│   ├── Music/              # Dynamic Stem Player
│   ├── Synthesis/          # Algorithmic Procedural Synthesizer
│   └── Utilities/          # 16-bit PCM WAV Encoder
├── Editor/
│   ├── HypAudio.Editor.asmdef
│   ├── Windows/            # Dockable Studio Editor Window
│   ├── Inspectors/         # Custom Inspectors & Scene Handles
│   ├── Utilities/          # Editor Preview Audio & UI Styling
│   └── Resources/          # Branding & Icons
└── Samples~/
    └── Demo/               # Playable Showcase Scene & Controller
```

---

## 📜 License & Commercial Rights

Published by **WebSpider Studios**.  
Licensed for commercial and personal game development on the **Unity Asset Store** and **Fab**.

For support and feedback, visit [webspiderstudios.com](https://webspiderstudios.com) or join our [Discord](https://discord.gg/artcraft).
