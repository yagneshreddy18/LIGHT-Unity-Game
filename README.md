# LIGHT

Hi!  
This repository contains our Unity project **LIGHT**, a first-person stealth + puzzle game prototype where the player enters a hostile facility, completes objective-based interactions, and secures final intel to finish the mission.

This project was built as a practical game development project, with focus on:
- atmosphere,
- simple but clear objective flow,
- interactive gameplay,
- and a complete playable loop from menu to mission completion.

---

## What LIGHT Is About

In **LIGHT**, the player is dropped into a controlled sci-fi environment and has to move carefully, interact with key objects, and progress through mission states.

The gameplay loop is:
1. Start from cinematic main menu
2. Enter mission scene
3. Explore and interact (keys, doors, switches, intel)
4. Manage danger and survive
5. Reach final intel objective
6. Trigger mission completion state (`GAME COMPLETED`)

---

## Why We Built It This Way

Our goal was not only to create gameplay mechanics, but also to make the project feel presentable like an actual game demo.  
So we included:
- a cinematic intro video,
- theme audio,
- delayed menu reveal for better first impression,
- polished pause flow,
- and end-state UI for completion.

This helped us demonstrate both **game programming** and **user experience polish** in one project.

---

## Main Features

### 1) Cinematic Main Menu
- Intro background video
- Theme sound
- Delayed button appearance (Start / Exit) for a more professional feel
- Hover effects on menu text/buttons

### 2) Core Gameplay
- First-person movement and look
- Interaction prompts
- Key/intel based progression
- Objective-based mission flow

### 3) Pause System
Accessible with `Esc` during gameplay:
- Resume
- Restart
- Main Menu
- Exit

### 4) Mission Completion Flow
After collecting final intel:
- mission complete logic is triggered
- game enters completion state
- `GAME COMPLETED` panel appears

### 5) UI Flow Integration
UI and game state are connected through modular scripts so menu/gameplay/end-state transitions are consistent.

---

## Tech Details

- **Engine:** Unity 6.3 LTS (6000.3.3f1)
- **Language:** C#
- **UI:** Unity UI + TextMeshPro
- **Input:** Unity Input System
- **Build Target Used:** Windows (64-bit)

---

## Scenes Used

Please keep this order in Build Profiles/Build Settings:

1. `Scenes/MainMenu`
2. `Scenes/MAIN SCENE`

This order is required because the game starts from MainMenu and loads MAIN SCENE on Start.

---

## Controls

- `W`, `A`, `S`, `D` → Move  
- `Mouse` → Look  
- `E` → Interact / collect  
- `Esc` → Pause / resume menu

---

## Project Folder Overview

- `Assets/`  
  Contains scenes, scripts, prefabs, UI, audio/video and art assets used by the project.

- `Packages/`  
  Unity package dependency definitions.

- `ProjectSettings/`  
  Unity project-level settings.

---

## How to Open and Run

1. Clone or download this repository.
2. Open it in **Unity 6.3 LTS**.
3. Open `MainMenu` scene.
4. Press Play.
5. Click **Start** to enter gameplay.

---

## Build Steps (Windows)

1. Open **Build Profiles** (or Build Settings).
2. Select **Windows** platform.
3. Confirm scene list is:
   - `MainMenu` (index 0)
   - `MAIN SCENE` (index 1)
4. Click **Build** or **Build And Run**.

---

## Notes About Repository Size

Some raw asset packs / very large files were excluded from version control to satisfy GitHub file size constraints.  
If someone reuses this project and sees missing prefab/material warnings, they need the same local source asset packs imported back into Unity.

---

## Known Limitations

This is a playable project demo/prototype, so there are still areas we can improve:
- deeper enemy behavior and balancing,
- more level variety,
- save/checkpoint system,
- more polished transitions and VFX.

---

## Future Improvements Planned

- Better AI patrol + alert states
- Additional mission scenarios
- Stronger HUD readability and animation polish
- Expanded audio layering
- Better packaging for public release

---

## Author

GitHub: [yagneshreddy18](https://github.com/yagneshreddy18)

---

## Final Note

This project was made as a hands-on game development effort to combine coding, level logic, UI/UX, and presentation quality into one complete playable flow.  
Thanks for checking out **LIGHT**.
