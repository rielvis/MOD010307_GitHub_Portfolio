# Testing and Debugging

This document records representative evidence of testing and debugging across the microgame collection.

*No AI assistance was used in testing.*

## Playtest Evaluation
To conduct testing, a playtest session was organised.
- Playtesters were given a v0.1.0 build of the game.
- The developer-observer let them play the games independently, occasional interruptions where instructions were not clear enough.
- After the playtesters played all of the games, the observer asked a series of questions to fill a Microsoft form. The questions asked:
  - Behavioural information about the players like gaming frequency, preferred platforms, and favourite games.
  - Details of the playtest and overall ratings before game-specific opinions
  - Game-specific questions regarding the primary input method, the appeared performance, overall difficulty and enjoyment, and any bugs encountered while playing.

### Strengths of Playtest
The observer used an interview method to gather the data rather than giving the playtesters a form to fill out. This was done to foster more of a natural discussion so minor details could be clocked if the observer deemed them more important.

For questions that asked for a numbered rating, 3 stars were used instead of a traditional 5 or 10. This was done to simplify the judgement process to 3 qualities: "bad", "meh", and "good".

### Limitations of Playtest
The 3-number rating system, although intentionally simple, seemed to be too limiting. Playtesters appeared to have wanted finer judgement options. To address this and maintain the 3-quality system, perhaps a 6-number or 9-number rating system would suffice as they can be divided easily into 3 levels.

Some questions were skipped due to recording results from two players simultaneously, as well as having a limited amount of time for the playtest session. Skipped questions would have asked for specific notes or opinions on the games. And due to the limited facilitation of the playtest, some data may have also been missed from the record. In future, a good observer-to-playtester ratio should avoid having more playtesters than observers, such as 1:1 or 2:1.

### Results
*Playtest Results: [MOD-MGP_W11_Playtest_Results.csv](/Evidence/Testing/MOD-MGP_W11_Playtest_Results.csv)*

After playtesting, the below faults were identified as a priority for investigation and resolution.

## Fault 1: "Timer resets on pause"
| | |
|-|-|
|GitHub Issue| [#28](https://github.com/rielvis/MOD010307_GitHub_Portfolio/issues/28) |
|Game/System| All games; framework |
|Found Via| Solo developer testing |
|Date| 30/11/2026 |

### Reproduce
Steps:
1. Open any Microgame
2. Press start to initiate the game
3. Pay attention to what count the timer is at
4. Pause the game
5. Resume the game
6. Notice a larger value for the timer

| | |
|-|-|
|Platform| Unity Editor, Mobile (Android) |
|Expected Behaviour| When you resume the game, the timer should be at the value it was last at. |
|Actual Behaviour| When you resume the game, the timer resets to the default value of 20f(s). |
|Frequency| 5/5 runs; 100% |

### Diagnose
| | |
|-|-|
|Hypothesis| I think the timer resets because when you resume the game, it calls `ResumeGame()` in MicrogameSession.cs which ends by calling the MicrogameBehaviour.cs `Begin()` function, which sets the timer to 20f. |
|Technique| Check in the `ResumeGame()` function for a call to `Begin()`, remove it and instead put `game.IsRunning = true`. |
|Observation| Upon implementation, the fault disappears. |
|Cause| The `ResumeGame()` function was including scripts that should only happen at the start of the game, not during. |

### Fix
| Change | Commit | Details |
|-|-|-|
|C1| a3ed15067aa19979c83f84c6d5a9d9857fde5143 | Set the game `IsRunning` boolean instead of calling the `Begin()` method |

### Validate
| | |
|-|-|
|Frequency| 0/5; 0%|

## Fault 2: "Swiping feels delayed"
| | |
|-|-|
|GitHub Issue| [#29](https://github.com/rielvis/MOD010307_GitHub_Portfolio/issues/29) |
|Game/System| MG1: DuckDuck |
|Found Via| Solo developer testing & official play testing |
|Date| 30/11/2026 |

### Reproduce
Steps:
1. Open MG1: DuckDuck
2. Press start to play the game
3. Try swiping to move the player

| | |
|-|-|
|Platform| Mobile (Android) |
|Expected Behaviour| When you swipe, the player should move in the direction you swipe in. |
|Actual Behaviour| Expected behaviour occurs, however it appears delayed or lagged from your actual swipe. |
|Frequency| 5/5 runs; 100% |

### Diagnose
| | |
|-|-|
|Hypothesis| I think the swipe input for MG1 feels laggy because it is only applying the directional force after you lift your finger. Specifically, it doesn't even calculate that vector until the finger is lifted. |
|Technique| Check in the `SwipeInputHandler()` function in [PlayerController.cs]() for how the swipe is handled. |
|Observation| Confirmed in the function that the swipe is not being calculated/applied upon a conditional statement `Pointer.current.press.wasReleasedThisFrame` |
|Cause| Swipe input only completes when you release your finger from the screen. |

### Fix
| Change | Commit | Details |
|-|-|-|
|C1| 2fce5997546c0ecedb732d93d05866639f1426d7 | Change SwipeInputHandler() to check if the swipeTimer reaches 0 instead of the player releasing press to apply swipe |
|C2| 91821d23e90cac27a7013f1859e0a48af77b2dc7 | Fix SwipeInputHandler to handle swipeTimer correctly and reset endPos conditionally |
|C3| 0008cf4553d5f7618c95f259f40c45f214b42476 | Add 'else' to sequel if statement in SwipeInputHandler() for appropriate checking, and lower swipe timer to 0.025f for more responsiveness |

### Validate
| | |
|-|-|
|Frequency| 0/5; 0%|

## Fault 3: "Launch button still works after launch"
| | |
|-|-|
|GitHub Issue| [#30](https://github.com/rielvis/MOD010307_GitHub_Portfolio/issues/30) |
|Game/System| MG2: Rubitals |
|Found Via| Official play testing |
|Date| 30/11/2026 |

### Reproduce
Steps:
1. Open MG2: Rubitals
2. Press start to play the game
3. Launch the planet and orbit around a planet so it is moving in an alternative direction than start
4. Press launch again.

| | |
|-|-|
|Platform| Mobile (Android) |
|Expected Behaviour| Once you press launch, you cannot launch again. |
|Actual Behaviour| When you press launch, and the ship is flying in the same original direction, and you press launch again, no change is observed. But if the ship has turned or orbited around a planet, and you press launch, the ship snaps back to it's original direction. |
|Frequency| 5/5 runs; 100% |

### Diagnose
| | |
|-|-|
|Hypothesis| I think this is happening because I either incorrectly or forgot to guard the function to launch the ship, which the UI launch button is attached to. |
|Technique| Check that the `LaunchShip()` function is wrapped in an if statement or guarded depending on whether the ship has launched. |
|Observation| Confirmed that `LaunchShip()` sets `hasLaunched` to true, but there is no guard statement checking the boolean before running it again. |
|Cause| `LaunchShip()` is not guarded from running depending on `hasLaunched` boolean. |

### Fix
| Change | Commit | Details |
|-|-|-|
|C1| 4595184889279443a04076adab6983276fa5d533 | Add guard statement to LaunchShip function to prevent it from being used after it has been launched. |

### Validate
| | |
|-|-|
|Frequency| 0/5; 0%|

## Fault 4: "Game always won on timer end"
| | |
|-|-|
|GitHub Issue| [#31](https://github.com/rielvis/MOD010307_GitHub_Portfolio/issues/31) |
|Game/System| MG2: Rubitals |
|Found Via| Official play testing |
|Date| 30/11/2026 |

### Reproduce
Steps:
1. Open MG2: Rubitals
2. Press start to play the game
3. Do not touch anything. Wait for the timer to run to 0.

| | |
|-|-|
|Platform| Unity Editor, Mobile (Android) |
|Expected Behaviour| If you don't get any successful landings with the ship to destination planet, the game should be set to lose. |
|Actual Behaviour| The game indicates a win even if you just sit there. |
|Frequency| 5/5 runs; 100% |

### Diagnose
| | |
|-|-|
|Hypothesis| I think this is happening because the game manager's `Update()` only checks if the timer reaches 0 before calling `Win()`, assuming that if you have not lost the game by triggering a losing condition, you must have done something worth being a winner. |
|Technique| Check that the `Update()` function is as hypothesised. |
|Observation| Confirmed that `Update()` checks if the timer reaches 0 and that a player loss was not triggered. This does not account for leaving the game to run while at a 0 score, which definitely is not win worthy. |
|Cause| Incorrect conditional for result for a 0 score and inactive ending of the game. |

### Fix
| Change | Commit | Details |
|-|-|-|
|C1| 09fe664f3f5065fbfeff0b7d08d22c711fd36d2d | Add new loss conditions for when the player does not interact at all and the timer runs out |

### Validate
| | |
|-|-|
|Frequency| 0/5; 0%|

## Fault 5: "Tapping unresponsive on mobile"
| | |
|-|-|
|GitHub Issue| [#32](https://github.com/rielvis/MOD010307_GitHub_Portfolio/issues/32) |
|Game/System| MG3: Specifine |
|Found Via| Solo developer testing & official play testing |
|Date| 30/11/2026 |

### Reproduce
Steps:
1. Open MG3: Specifine
2. Press start to play the game
3. Try tapping any of the targets.
   - *Notice that tapping ahead of the targets registers a tap more often than not...*

| | |
|-|-|
|Platform| Mobile (Android) |
|Expected Behaviour| Tapping on the targets should result in the tap being registered and score changed accordingly. |
|Actual Behaviour| The touching seems to barely work to register a tap. |
|Frequency| 5/6 runs; 84% |

### Diagnose
| | |
|-|-|
|Hypothesis| With the targets moving and the touch-pointer position being stationary, there is a discrepancy between the two points. The player may tap on the correct position, but the target moves before it can process that it has been tapped. |
|Technique| Increasing their size invisibly or moving their "collider" (no collider components are used, but whatever Unity uses to register it as touched) to trail behind so that the perceived tap is truer to what the player thinks (like how Coyote Time works). |
|Observation| Employing the above technique results in taps being registered far more often. |
|Cause| There is a delay between when the player assumes to tap and where the target ends up at time of process. |

### Testing Hypothesis
| Test # | Conditions | Findings | Frequency of Original Fault |
| - | - | - | - |
| T0 | Target BoxCollider2D has no changed conditions. | Behaviour is as originally reported. | 5/6, 84% |
| T1 | Target BoxCollider2D offset was changed to a new Vector2(+/-0.5f, 0f) depending on it's SpawnType which also determines the direction it moves in. | Tapping is far more responsive. Occasionally lazy tapping misses the target marginally which is still frustrating. | 1/9, 11% |
| T2 | Target BoxCollider2D size was changed to a new Vector2(1.5f, 1.5f). | Tapping is marginally more responsive than T0. Noticing the space covered by the collider behind the target is smaller than that in T1. | 4/6, 66% |
| T3 | Target BoxCollider2D size was changed to a new Vector2(2f, 1f). | Tapping was very consistent, more so than T1. | 0/12, 0% |
| T4 | Target BoxCollider2D offset and size were changed according to T1 and T3 conditions. | Tapping was as consistent as T3. TheBoxCollider2D covers an area twice the size of the target itself, one half covering the sprite itself and the other half right behind it. | 0/16, 0% |

### Fix
| Change | Commit | Details |
|-|-|-|
|C1| a183f639f117249d9351e8b1969b0bc76b58d312 | Made the box collider of the target larger and offset to make percieved tapping more inline with player perception. |

### Validate
| | |
|-|-|
|Frequency| 0/5; 0%|

## Fault 6: "Columns randomise in correct order"
| | |
|-|-|
|GitHub Issue| [#33](https://github.com/rielvis/MOD010307_GitHub_Portfolio/issues/33) |
|Game/System| MG4: U-Sort |
|Found Via| Solo developer testingn & official play testing |
|Date| 30/11/2026 |

### Reproduce
Steps:
1. Open MG4: U-Sort
2. Press start to play the game
3. Play until the columns randomise themselves into correct position.

| | |
|-|-|
|Platform| Mobile (Android) |
|Expected Behaviour| Although technically possible, it should be very unlikely for the columns to randomise in correct order. |
|Actual Behaviour| They seem to randomise so more often than expected, and when they do it doesn't register as a score until the player taps and releases triggering the `SnapPosition()` function. |
|Frequency| 1/7 runs; 14% |

### Diagnose
| | |
|-|-|
|Hypothesis| I'm not sure if there is anything beside pure chance causing the columns to randomise in correct order. |

### Fix
| Change | Commit | Details |
|-|-|-|
|C1| e977f8de846b92addad2e0e3451df326127b9360 | Update CheckColumnOrder method to re-randomise the column order if the columns randomise in correct order. |

### Validate
| | |
|-|-|
|Frequency| (In theory) 0/5; 0% |

## Testing Evaluation
Testing allowed the developer to identify issues that they did not notice as well as confirming minor issues to be larger than anticipated.
- The developer had not expected faults #1, #3 and #4, and testing helped identify them.
- The developer was aware of faults #2, #5, and #6, but had underestimated the effect they would have on the enjoyment of the game.

Upon finding a fault, running through the cycle of hypothesis, iteration, and observation to solve the issue proved to be a valuable framework for addressing the issues explicitly. If a project on-boards multiple people to develop it, having this procedure helps make the teamwork predictable and the project more manageable.

A limitation found with this is the time it takes from development to document the issues. For solo developers testing new game ideas, rapid prototyping is performed to quickly build an idea. However, it is only the documentation that takes time and not the procedure itself. The developer of this project found they were already utilising the steps of hypothesis, iteration, and observation implicitly, especially early on in development.
