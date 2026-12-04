# ARLingo

An augmented-reality Spanish vocabulary app built with **Unity 6** and **Vuforia Engine 11.4**.
Point an Android phone at one of **30 printed marker cards** of everyday objects and a 3D model of the
object appears, with its Spanish name (including the article, so you learn the gender) floating beside it.

| Group | Spanish | English |
|---|---|---|
| kitchen | la taza | mug |
| kitchen | el vaso | glass |
| kitchen | el plato | plate |
| kitchen | la cuchara | spoon |
| kitchen | el tenedor | fork |
| kitchen | el cuchillo | knife |
| kitchen | la botella | bottle |
| food | la manzana | apple |
| food | el plátano | banana |
| food | el limón | lemon |
| home | la silla | chair |
| home | la mesa | table |
| home | el sofá | sofa |
| home | la cama | bed |
| home | la lámpara | lamp |
| home | el reloj | clock |
| home | la planta | plant |
| home | la vela | candle |
| home | la llave | key |
| home | la toalla | towel |
| study | el libro | book |
| study | el bolígrafo | pen |
| study | el lápiz | pencil |
| study | el portátil | laptop |
| study | el teléfono | phone |
| study | la maleta | suitcase |
| clothes | el paraguas | umbrella |
| clothes | el sombrero | hat |
| clothes | las botas | boots |
| clothes | la pelota | ball |

## Features

- **Image recognition:** 30 Vuforia Image Targets created from the marker cards (`Assets/ARLingo/Markers`).
- **3D models and animation:** each model pops in when its card is found, then slowly spins and bobs (`ModelAnimator`).
- **Audio:** a "found it" chime, Spanish and English pronunciation clips (Microsoft neural voices: Elvira for Spain Spanish, Sonia for British English), a tap sound, and an optional ambient loop that is off by default (`WordManager` → *Play Ambient*).
- **GUI:** a words-learned counter, a hint label, and a **Hear it** button that plays the Spanish word. The button only appears while a card is in view.
- **AR touch hotspot:** tapping the yellow **TAP: ENGLISH** chip printed on a card plays the English word and shows `la taza = mug` (`TranslateVirtualButton`). Vuforia 11 no longer includes Virtual Buttons, so this hotspot is anchored to the marker instead.

## Getting started

1. Clone the repo with **Git LFS** installed (`git lfs install` first). The Vuforia package and audio are stored in LFS.
2. Open the folder in **Unity 6000.6.0f1** or newer with Android Build Support.
3. Add a Vuforia licence key. The key is not included in this repo. Get a free Basic key from the
   [Vuforia Developer Portal](https://developer.vuforia.com/), then paste it into
   **Window → Vuforia Configuration → App License Key** (`Assets/Resources/VuforiaConfiguration.asset`).
4. Open `Assets/ARLingo/ARLingo.unity` and press **Play** to test with a webcam.
5. Print `Assets/ARLingo/Markers/ARLingo_markers_all.pdf` at 100% scale: cards are **10 cm** wide, four per A4 page.
6. Build for Android (API 29+, IL2CPP, ARM64) using **File → Build And Run**.

The **ARLingo → 0 Build Whole Scene** menu rebuilds the full scene from scratch.

## Project layout

```
Assets/ARLingo/
  Scripts/   WordTarget, WordManager, ModelAnimator, Billboard, TranslateVirtualButton, CardSize
  Editor/    ARLingo menu tools: ARLingoEditorTools (scene builder, UI, target setup),
             ARLingoModels (imports and scales the 3D models), ARLingoAndroidBuild (Android settings and APK build)
  ImportedModels/  Poly Haven and Sketchfab 3D models
  Prefabs/   one ready-to-use model per word
  Audio/     pronunciation clips and sound effects
  Markers/   printable marker cards
  ARLingo.unity
```

## Credits

All 30 cards use real 3D models: 23 from [Poly Haven](https://polyhaven.com) (CC0) and 7 from Sketchfab (CC BY 4.0). See `CREDITS.md` for the full list and attributions.

## AI disclosure

As permitted by my lecturer, I used an AI assistant (Claude, by Anthropic) to help write the scripts in this
project: the C# runtime scripts (`Assets/ARLingo/Scripts/`) and the Unity editor tools (`Assets/ARLingo/Editor/`).
AI also wrote one-off Python scripts that generated the marker cards, and the pronunciation clips (Microsoft neural
text-to-speech).

The project idea and use case, the design decisions, and the testing in Unity and on my phone are my own.
Every script written with AI help has a note at the top saying so.
