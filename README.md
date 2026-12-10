# MOD010307 Mobile Game Programming

## Microgame Programming Portfolio

**Student ID:** 2500162

**Module:** MOD010307 Mobile Game Programming

**Engine / Version:** Unity 6000.3.17f1

**Programming Language:** C#

*See submission release version and commit hash at bottom.*

---

## About this repository

This repository contains my assessment work for MOD010307 Mobile Game Programming.

The project consists of four short mobile microgames developed within a shared framework. Each microgame focuses on a different area of game programming.

This repository also contains evidence of:

- programming knowledge and application;
- use of game-engine features;
- student-authored programming;
- testing and debugging;
- iterative development using Git and GitHub;
- performance profiling and optimisation;
- responsible use of generative AI where permitted.

The repository history, branches and pull requests form part of the assessment evidence. Also see [Development-History.md](Documentation/Development-History.md) linking to such.

---

# Microgames

## 1. Movement and Control

**Game Title:** DuckDuck

**README:** [01-Movement-Control/README.md](Documentation/Microgames/01-Movement-Control/README.md)

**Main Technical Focus:**  
Player movement, navigation or aiming using input, vectors, delta time and game state.

### Primary student-authored scripts
| |
|-|
[MG1GameManager.cs](MobileGameProject/Assets/Scripts/Microgames/MG1_DuckDuck/MG1GameManager.cs)
[MG1Session.cs](MobileGameProject/Assets/Scripts/Microgames/MG1_DuckDuck/MG1Session.cs)
[HunterController.cs](MobileGameProject/Assets/Scripts/Microgames/MG1_DuckDuck/HunterController.cs)
[PlayerController.cs](MobileGameProject/Assets/Scripts/Microgames/MG1_DuckDuck/PlayerController.cs)

---

## 2. Physics and Interaction

**Game title:** Rubitals

**README:** [02-Physics-Interaction/README.md](Documentation/Microgames/02-Physics-Interaction/README.md)

**Main technical focus:**  
Physics-based gameplay using forces, velocity, gravity, collisions, triggers or related systems.

### Primary student-authored scripts
| |
|-|
[MG2GameManager.cs](MobileGameProject/Assets/Scripts/Microgames/MG2_Rubitals/MG2GameManager.cs)
[MG2Session.cs](MobileGameProject/Assets/Scripts/Microgames/MG2_Rubitals/MG2Session.cs)
[GravityController.cs](MobileGameProject/Assets/Scripts/Microgames/MG2_Rubitals/GravityController.cs)
[PlanetController.cs](MobileGameProject/Assets/Scripts/Microgames/MG2_Rubitals/PlanetController.cs)
[ShipController.cs](MobileGameProject/Assets/Scripts/Microgames/MG2_Rubitals/ShipController.cs)

---

## 3. Timing, State and Logic

**Game title:** Specifine

**README:** [03-Timing-State-Logic/README.md](Documentation/Microgames/03-Timing-State-Logic/README.md)

**Main technical focus:**  
Timing, sequencing, changing game states, rules, success/failure conditions or reaction-based gameplay.

### Primary student-authored scripts
| |
|-|
[MG3GameManager.cs](MobileGameProject/Assets/Scripts/Microgames/MG3_Specifine/MG3GameManager.cs)
[MG3Session.cs](MobileGameProject/Assets/Scripts/Microgames/MG3_Specifine/MG3Session.cs)
[MG3PlayerController.cs](MobileGameProject/Assets/Scripts/Microgames/MG3_Specifine/MG3PlayerController.cs)
[MG3Target.cs](MobileGameProject/Assets/Scripts/Microgames/MG3_Specifine/MG3Target.cs)

---

## 4. Data, Collections and Algorithms

**Game title:** U-Sort

**README:** [04-Data-Collections-Algorithms/README.md](/Documentation/Microgames/04-Data-Collections-Algorithms/README.md)

**Main technical focus:**  
Arrays, lists or other collections together with searching, sorting or ordered data.

### Primary student-authored scripts
| |
|-|
[MG4GameManager.cs](MobileGameProject/Assets/Scripts/Microgames/MG4_USort/MG4GameManager.cs)
[MG4Session.cs](MobileGameProject/Assets/Scripts/Microgames/MG4_USort/MG4Session.cs)
[ColumnController.cs](MobileGameProject/Assets/Scripts/Microgames/MG4_USort/ColumnController.cs)
[SlotController.cs](MobileGameProject/Assets/Scripts/Microgames/MG4_USort/SlotController.cs)

---

# Shared Framework

See [Framework.md](Documentation/Framework.md) for information on how the framework functions with the microgame collection.

---

# Testing and Debugging

See [Testing.md](Documentation/Testing.md) for testing processes and evaluations.

Supporting screenshots, recordings, and logs are stored in [Evidence/Testing](Evidence/Testing)

---

# Performance and Optimisation

See [Performance.md](Documentation/Performance.md) for performance investigation and optimisation.

Supporting profiler captures, measurements and related evidence are stored in [Evidence/Performance](Evidence/Performance)

---

# References and Credits

See [References and Credits](Documentation/References-and-Credits.md) for links to documentation and websites referred to during development.

---

# Learning Outcome Evidence

| Learning Outcome | Main Evidence |
|---|---|
| LO1 – Programming Knowledge and Explanation | Microgame source code, Microgame READMEs and relevant pull requests |
| LO2 – Engine and Mobile Framework | Shared framework, mobile input/UI and framework pull requests |
| LO3 – Student-Authored Microgame Programming | Identified source files within the four microgames |
| LO4 – Testing, Debugging, and Iterative Development | Testing documentation, commits, pull requests and supporting evidence |
| LO5 – Performance Evaluation and Optimisation | Performance investigation and profiler evidence |

---

# Build and Run Instructions

## Emulator

1. Open the Unity project.
2. Open `Assets/Scenes/MainMenu.unity`
3. Click run to play in emulator.

## Android

1. Open the Unity project.
2. Go to `File > Build Profiles`
3. In the Build Profiles window, select `Android` and switch to that platform.
4. Plug in your Android device you want to build to.
   - You may need to trust the computer on the Android device, enable debugging in developer settings, and set connection mode to file transfer.
5. Once connected, select your device in the `Run Device` menu.
6. Once selected, click `Build and Run` then wait for the game to compile and copy to your connected device.

## Windows

1. Open the Unity project.
2. Go to `File > Build Profiles`
3. In the Build Profiles window, select `Windows` and switch to that platform.
4. Ensure `Architecture` is set to your target device architecture and `Build and Run on` is set to `Local Machine` if your local machine is the build target.
5. Once selected, click `Build and Run` then wait for the game to compile and copy to your connected device.

---

# Submission State

**Git tag / release:**  [v0.1.1](https://github.com/rielvis/MOD010307_GitHub_Portfolio/releases/tag/v0.1.1)

**Commit hash:** 94b3a7a65929f4bbaae086bc6fa444ee40855b46

The version identified above is the version submitted for assessment.

Any commits made after this point are not part of the submitted assessment unless otherwise agreed with the Module Leader.
