# 🌿 Nature Hero (Doğa Kahramanı)

**Nature Hero** is an **educational game** built with Unity that teaches primary and middle school students about **food chains, energy flow and ecosystem balance** through play. Together with the researcher **Nora**, the player travels through six different biomes, restores the broken natural balance and earns a badge at the end of every mission.

> 🇹🇷 *Doğa Kahramanı, besin zinciri, enerji akışı ve ekosistem dengesini altı biyomda oyunla öğreten bir Unity eğitsel oyunudur. Türkçe, İngilizce ve Almanca oynanabilir.*

<p align="center">
  <img src="Docs/Screenshots/03_forest.jpg" width="49%" alt="Forest activity"/>
  <img src="Docs/Screenshots/10_swamp.jpg" width="49%" alt="Swamp activity"/>
</p>

## 🎮 Activities

| # | Biome | Learning objective | Mechanic |
|---|-------|--------------------|----------|
| 1 | 🌲 Forest | Tell producers, herbivores, carnivores, omnivores and decomposers apart | Drag each creature to the matching badge, observation notebook |
| 2 | 🦁 Savanna | Levels of a food chain (1st, 2nd, 3rd consumers) | Food-chain building game, information via radio |
| 3 | 🌊 Ocean | Bioaccumulation (toxins building up along the chain) | Feeding fish and observation animations |
| 4 | 🏜️ Desert | Energy flow and the 10% rule | Calculations with a broken "Energy Meter" |
| 5 | 🐸 Swamp | Food pyramid | Placing 12 creatures on the pyramid using clues |
| 6 | ❄️ Polar | Population size by trophic level | Matching population numbers to the pyramid |

Every activity includes dialogue guided by Nora, instant right/wrong feedback and an **observation notebook** (multiple-choice questions) that reinforces what was learned.

## ✨ Highlights

- **3 languages (TR / EN / DE):** Switch language instantly during play with the 🌐 button in the top-right corner. All dialogue, questions, options and feedback are managed by a JSON-based localization system, and the chosen language is saved.
- **Personalization:** The player's name is used in the dialogue (`{isim}` tag).
- **Accessible interface:** Consistent color palette, the Nunito typeface, a typewriter effect (click to complete), large touch targets, a progress bar and feedback cards that close automatically.
- **Robust drag and drop:** Correctly placed items are locked and never counted twice, wrongly dropped items return to their place, and target areas highlight on hover.

## 🖼️ Screenshots

| | |
|---|---|
| ![Start](Docs/Screenshots/01_start.jpg) | ![Language selection](Docs/Screenshots/02_language.jpg) |
| ![Savanna](Docs/Screenshots/04_savanna.jpg) | ![Savanna (German)](Docs/Screenshots/05_savanna_de.jpg) |
| ![Ocean](Docs/Screenshots/06_ocean.jpg) | ![Observation notebook](Docs/Screenshots/07_ocean_notebook.jpg) |
| ![Desert](Docs/Screenshots/08_desert.jpg) | ![Desert (English)](Docs/Screenshots/09_desert_en.jpg) |
| ![Polar](Docs/Screenshots/11_polar.jpg) | ![Ending](Docs/Screenshots/12_ending.jpg) |

## 🛠️ Tech Stack

- **Unity 6** (6000.2.7f2) · Universal Render Pipeline (2D)
- **C#** · Unity UI (uGUI) · **TextMeshPro** · Input System
- Python (a small tool that generates the localization files)

## 📁 Project Structure

```
Assets/
├── Art/
│   ├── Animations/     # Animator Controllers and animation clips
│   ├── Backgrounds/    # Biome backgrounds
│   ├── Badges/         # Badges
│   ├── Characters/     # Nora
│   ├── Creatures/      # Creature sprite sheets
│   ├── Fonts/          # Nunito (OFL) + TMP font assets
│   ├── GameUI/         # In-game art (notebook, radio, energy meter…)
│   └── UI/             # UI kit (rounded panels, icons)
├── Resources/Localization/   # tr.json, en.json, de.json
├── Scenes/DogaKahramani.unity
├── Scripts/
│   ├── Core/
│   │   ├── Localization/     # Loc, LocalizedText, LocalizedDropdown
│   │   ├── UI/               # TypewriterText, UIPop, LanguageSwitcher
│   │   ├── ObservationNotebook.cs
│   │   └── PlayerData.cs
│   └── Activities/
│       ├── Start/  Activity1_Forest/  Activity2_Savanna/  Activity3_Ocean/
│       ├── Activity4_Desert/  Activity5_Swamp/  Activity6_Polar/  Ending/
└── Settings/                 # URP and Input System settings
Tools/Localization/           # strings.py → JSON generator
Docs/Screenshots/
```

## 🌍 Localization

The single source of all text is `Tools/Localization/strings.py`. Each entry holds a key and its translation in three languages:

```python
add("a5.speech2",
    "Besin piramidimizi oluşturduk. Şimdi gözlemlerimizi not alabiliriz.",
    "We've built our food pyramid. Now we can write down our observations.",
    "Wir haben unsere Nahrungspyramide gebaut. Jetzt können wir unsere Beobachtungen notieren.")
```

After editing, regenerate the JSON files with:

```bash
python3 Tools/Localization/build_localization.py
```

In code, `Loc.Text("key")` returns the text in the selected language. Texts in the scene update automatically when the language changes through the `LocalizedText` component, and dropdowns through `LocalizedDropdown`.

## ▶️ Getting Started

1. Clone the repository.
2. Open the project with **Unity Hub** (Unity **6000.2.7f2** or a compatible Unity 6 version).
3. Open the `Assets/Scenes/DogaKahramani.unity` scene and press **Play**.
   The game is designed for a 1920×1080 (16:9) resolution.

## 👩‍💻 Developer

**Şeyma Çavdar** — Boğaziçi University, Computer Education and Instructional Technology

## 📄 License & Credits

- Source code: © Şeyma Çavdar. All rights reserved.
- **Nunito** typeface: SIL Open Font License 1.1 (`Assets/Art/Fonts/Nunito-OFL.txt`).
- Some of the visuals were generated with AI tools; others come from stock image sources.
