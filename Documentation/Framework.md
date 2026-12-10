# Shared Microgame Framework

## Purpose

*The framework works via 3 scripts: [MicrogameSession.cs](../../../../MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs), [MicrogameBehaviour.cs](../../../../MobileGameProject/Assets/Scripts/Framework/MicrogameBehaviour.cs), and [SceneNavigator.cs](../../../../MobileGameProject/Assets/Scripts/Framework/SceneNavigator.cs). The framework intends to handle common game management and navigation independently from each game, and for integration with each game.*

| Component | Responsibility |
|---|---|
| [MicrogameSession.cs](../../../../MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs) | Holds variables for common elements across the microgames. This includes an enum to track what phase the game is in, as well as references to common GameObjects. It also carries methods that are called by UI buttons and other game logic scripts to transition between game phases. |
| [MicrogameBehaviour.cs](../../../../MobileGameProject/Assets/Scripts/Framework/MicrogameBehaviour.cs) | A more basic script that has a reference to the [MicrogameSession.cs](../../../../MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs) and a boolean value for whether the game is running or not. It also has short methods to call to begin or end the game, and for when the player wins or loses the game. |
| [SceneNavigator.cs](../../../../MobileGameProject/Assets/Scripts/Framework/SceneNavigator.cs) | Carries references and methods to the different microgame scenes. These methods are accessed by buttons in the main menu and the intermediate menus in the microgames. |

## How it Works
### MicrogameSession.cs
First, variables are declared for the camera, the game phase, and the common in-game elements to be referred to be additional game-specific scripts.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs#L9-L45

All the methods are set to `virtual` so they can be overridden by child classes.

On `Awake()`, variables are assigned and UI is set.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs#L48-L77

A `SetCameraSize()` method is declared to ensure the play area is within view no matter the resolution or size of the screen the game is being played on. It does does by establishing a reference resolution, then getting the actual resolution of the game, and setting the camera size in line with the ratio.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs#L79-L96

`StartGame()` is called when we want to start the game from the ready menu at the start, then sets the UI accordingly and calls MicrogameBehaviour.cs `Begin()`.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs#L98-L115

`PauseGame()` is called by the pause button in the play UI, sets the game state to pause, the MicrogameBehaviour.cs `IsRunning` boolean to false, and sets the UI accordingly.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs#L117-L132

`ResumeGame()` acts similarly to `StartGame()`, but instead of calling `Begin()`, it just sets the MicrogameBehaviour.cs `IsRunning` boolean to true, and sets the UI accordingly.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs#L134-L149

`Finish()` sets the game state to result and then enables all of the game result UI. It also have a parameter for whether we won or lost the game so we can set the colour of the result panel to match the win/loss state.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs#L156-L175

### MicrogameBehaviour.cs
Variables are declared as so:
- A boolean to track whether or not the game is running.
- A float to track the time remaining for the game.
- An integer to track our current score for the game.
- A reference to the current microgame session script.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameBehaviour.cs#L8-L12

On `Start()`, the is running boolean is set to false as we have not actually started the game yet.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameBehaviour.cs#L14-L17

`Begin()` and `End()` methods are declared to set the is running boolean accordingly. `Begin()` additionally assigns the microgame session variable and initialises the timer to `20f`.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameBehaviour.cs#L19-L29

`Win()` and `Lose()` methods are declared and pass a call to the microgame session `Finish()` method accordingly.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/687e5bf060f9295003fdff5d9c075d8927249aca/MobileGameProject/Assets/Scripts/Framework/MicrogameBehaviour.cs#L31-L39

### SceneNavigator.cs
The scene navigator handles all of the scene loading as the microgame collection splits the different games into their own `.unity` scene files.

It first declares string variables to match the name of the scene files.

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/4bce93a629450de404364265bc132d32fb01553d/MobileGameProject/Assets/Scripts/Framework/SceneNavigator.cs#L8-L13

It then has methods to load each of the scenes. These methods are then bound to specific UI buttons throughout the game.
- *[Evidence: MicrogameCollection.mp4](../../../../Evidence/Media/v0.1.1/MicrogameCollection.mp4), notice how each button leads to the respective scene*

https://github.com/rielvis/MOD010307_GitHub_Portfolio/blob/4bce93a629450de404364265bc132d32fb01553d/MobileGameProject/Assets/Scripts/Framework/SceneNavigator.cs#L17-L45

## Framework Features
- [X] Microgame selection
- [X] Starting and ending games
- [X] Replay behaviour
- [X] Game pausing
- [X] Common UI
- [X] Common interfaces or base classes
- [X] Camera size setting to ensure consistent viewing across devices
- [X] Game timer

## Evidence & Integration with Microgames
See [Evidence/Media/v0.1.1/MicrogameSessionConnections/](../../../../Evidence/Media/v0.1.1/MicrogameSessionConnections/).

*See [Evidence: MicrogameCollection.mp4](../../../../Evidence/Media/v0.1.1/MicrogameCollection.mp4).*

## AI-Supported Development

*AI was not used to develop the framework for this microgame collection.*
