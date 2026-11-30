# Testing and Debugging

This document records representative evidence of testing and debugging across the microgame collection.

*No AI assistance was used in testing.*

Testing should focus on meaningful risks, behaviours and edge cases rather than producing a large generic checklist.

## Testing Overview

| Microgame / System | Test Focus | Technique Used | Result |
|---|---|---|---|
| Framework | | | |
| MG1: DuckDuck | | | |
| MG2: Rubitals | | | |
| MG3: Specifine | | | |
| MG4: U-Sort | | | |

Techniques may include structured playtesting, Unity Console / engine diagnostics, IDE breakpoints, watches, logging, assertions, automated tests, unit tests, device testing and peer testing.

### Debugging Example 1

#### Problem
Describe the observed problem.

#### Reproduction
Explain how the problem could be reproduced reliably.

#### Diagnosis
Explain how you investigated the cause.

#### Cause
What caused the problem?

#### Fix
What did you change?

#### Validation
How did you confirm the fix worked?

#### Repository Evidence
**Commit:**  
**Pull request:**  
**Supporting evidence:**  

### Debugging Example 2

#### Problem
#### Reproduction
#### Diagnosis
#### Cause
#### Fix
#### Validation

#### Repository Evidence
**Commit:**  
**Pull request:**  
**Supporting evidence:**  

### Regression Testing
Describe checks used to confirm that changes did not break other parts of the project.

### Evaluation
Briefly evaluate the testing techniques you used.

### AI-Assisted Testing or Debugging
If generative AI was used to suggest tests, interpret errors or support debugging, identify the relevant pull request or activity here.

**Relevant evidence:**
- ...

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
| | |
|-|-|
|Change| #a3ed15067aa19979c83f84c6d5a9d9857fde5143 |

### Validate
| | |
|-|-|
|Frequency| 0/5; 0%|