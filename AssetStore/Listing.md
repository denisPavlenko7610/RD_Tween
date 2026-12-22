# Asset Store listing: RD Tween

- **Title:** RD Tween
- **Publisher:** RD
- **Price:** Free
- **Category:** Tools / Animation
- **Version:** 1.0.2
- **Minimum Unity:** 6000.0 (verified on 6000.0.85f2)
- **Render pipeline:** independent
- **Tags:** tween, animation, easing, sequence, ui, awaitable, punch, shake

## Short description

Lightweight allocation-conscious tween library: values, transforms, UI, sequences, punch/shake and Awaitable support.

## Key features

- Tween int, float, Vector2, Vector3, Color and Quaternion, with relative/from values and 31 easing curves.
- Transform, material, light, audio, physics, CanvasGroup, UI Toolkit and optional uGUI and TextMeshPro extensions (`com.unity.ugui`).
- Sequences, delays, jump, punch and shake effects.
- `await tween`, cancellation and safe kill on owner destruction.
- One static `Tween` facade; no domain-reload setup required.
- Source code, 128 Edit Mode and 56 Play Mode tests, UI Toolkit demo scene.

## Technical details

- Assemblies: `RD.Tween`, `RD.Tween.Components`, `RD.Tween.Editor`, `RD.Tween.UGUI` (optional), `RD.Tween.Internal`.
- Demo scene: `Assets/RD/Tween/Demo/TweenExample.unity`.
- Documentation: `Assets/RD/Tween/README.md`.
- Dependencies: none beyond built-in modules (uGUI integration is enabled only if installed).

## Release notes (1.0.2)

New API with auto-start, inspector component with preview and path editing, UI Toolkit, paths, backwards playback.
Breaking changes since 1.0.1 are listed in the CHANGELOG.

## Media (AssetStore/Media)

- Icon 160x160 (make_art.py), card 420x280 and cover 1950x1300 (make_brand.py), 6 screenshots 1920x1080
  (make_shots.py). Card, cover and screenshots use real frames from the showcase scene in `AssetStore/Captures`.
- Video: `RD.Tween_showcase.mp4` (48 s, 1080p60, all six tabs). The store takes YouTube or Vimeo links only:
  upload it there and paste the link in the Media tab.
- Refresh captures and video: `Tools/RD/Showcase/Build Capture Player`, then run
  `Build/Showcase/RDTweenShowcase.exe -screen-width 1920 -screen-height 1080 -screen-fullscreen 0` with
  `-showcase-capture <folder>` (screenshots) or `-showcase-record <file.mp4> -ffmpeg <ffmpeg.exe>` (video).
