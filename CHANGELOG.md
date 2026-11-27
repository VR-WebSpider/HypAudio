# Changelog

All notable changes to the **HYP Audio Studio & Spatial Sound Engine** package will be documented in this file.

## [1.0.0] - 2026-11-27
### Added
- **Dockable Studio Window**: Integrated `HypAudioStudioWindow` (`Window > HYP > HypAudio Studio`) with dark DAW styling.
- **Procedural Sound Generator**: Algorithmic generation for UI Click, Laser, Impact, Explosion, PowerUp, Footsteps, and Ambient Drones.
- **WAV Exporter**: In-editor 16-bit PCM WAV exporter supporting 44.1kHz, 48kHz, and 96kHz lossless export.
- **HypAudioCue Asset**: ScriptableObject with round-robin, shuffle, and random playback, plus polyphony throttling.
- **Dynamic Stem Player**: Sample-accurate DSP synchronized stem playback and cross-fading based on intensity.
- **3D Spatial Acoustic Zones**: Reverb volume zones with interactive Scene View handles and Gizmos.
- **Dynamic Occlusion Raycaster**: Real-time line-of-sight low-pass filter and volume dampening for obstructed sounds.
- **Zero-Allocation Audio Manager**: Pre-allocated emitter pooling and global volume bus controls.
- **Interactive Showcase**: Demo sample controller and scripts in `Samples~/Demo`.
- Dual-installation compatibility for UPM Git repositories and local folder inclusion.
