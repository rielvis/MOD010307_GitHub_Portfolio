# Performance Investigation and Optimisation

## Target
| | |
|-|-|
|**Microgame investigated:**| MG3: Specifine |
|**Target platform / emulator / device:**| Unity Editor |
|**Engine profiling or measurement tool used:**| Unity Profiler |

## Initial Observation
Specifine instantiates multiple targets on the screen at once. Investigation and optimisation will analyse how the game handles different amounts of these targets spawning.

## Baseline Measurement
| Measure | P0 (avg) |
|---|---:|
| Frame (ms) | 10.38ms |
| Game (ms) | 0.69ms |
| Scripts (ms) | 0.69ms |
| Garbage (bytes per frame) | ~86B |

Supporting evidence: [Evidence/Performance](../Evidence/Performance/)

## Experimental Measurements
| Row | Change | Frame (ms) | Game (ms) | Scripts (ms) | Garbage (bytes per frame) |
|---|---:|---:|---:|---:|---:|
|P0.0| Baseline, spawn delay @ 2s | 10.38ms | 0.69ms | 0.69ms | ~86B |
|P0.1| Decrease spawn delay to 1s | 10.62ms | 0.69ms | 0.69ms | ~215B |
|P0.2| Decrease spawn delay to 0.5s | 11.13ms | 0.71ms | 0.71ms | ~215B |
|P0.3| Decrease spawn delay to 0.1s | 11.18ms | 0.83ms | 0.83ms | ~215B |
|P0.4| Decrease spawn delay to 0.001s | 13.2ms | 1.19ms | 1.2ms | ~215B |

Supporting evidence: [Evidence/Performance](../Evidence/Performance/)

## Analysis
From the experimental measurements of decreasing spawn delay (increasing spawn rate), the time it takes to process increases accordingly. All level readings appear to be below 16.7ms for a 60fps experience.

Target behaviour with these measurements is as follows:
- Each target is instantiated from a prefab.
- Each target moves across the screen...
- When each target reaches a set position off screen, it is destroyed.

## Changes
Upon evaluating suggestions from AI following the above readings and analysis (see [AIDeclaration.md](../Documentation/AIDeclaration.md) in `MG3: Specifine` section), I will implement the following changes:
- Object pooling the targets instead of instantiate-destroying them
- Review code being run in update for redundancies
- Set a maximum limit for targets in play

## Results v1

*See commit 3203dc5e379874e0638e97b244d06a1c5f1d653d*

| Row | Change | Frame (ms) | Game (ms) | Scripts (ms) | Garbage (bytes per frame) |
|---|---:|---:|---:|---:|---:|
|P0| Baseline, spawn delay @ 2s | 10.38ms | 0.69ms | 0.69ms | ~86B |
|P1| Implement object pooling to run at the start of the game with maximum limit set to 6 | 10.58ms | 0.75ms | 0.75ms | ~86B |
|P2| Remove redundant code in MG3Target.Update() assigning BoxCollider value | 10.56ms | 0.74ms | 0.74ms | ~86B |
|P3| Implement random variable speed to eliminate uniformity of movement | 10.61ms | 0.74ms | 0.74ms | ~86B |

Supporting evidence: [Evidence/Performance](../Evidence/Performance/)

## Evaluation of Results v1
The frame time, game time, and scripts time seem to have risen after implementing object pooling. This is the opposite effect of what was expected. Through professional guidance, I realise this is due to the objects never being properly disabled during play. Instead, the targets just immediately respawn. In other words, it was an incorrect implementation of object pooling.

This implementation of object pooling would benefit from utilising a collection variable (a list or array) to handle disabling and re-enabling on a sort of timer, likely held in the game manager. However, the P0 to P5 implementation instead instantiates the maximum number of targets in one frame at the start of the game, and the "recycling" of the targets is handled within each target.

In each target, they have a `Respawn()` function which resets all of it's attributes including type, color, spawn location, movement direction, and movement speed. It is instantly called once the target reaches the "out of bounds" position.x.

Unless the targets can be re-enabled internally while disabled, use of an array or list in an external object like the game manager may be needed to properly implement object pooling. With that implementation, the processor will be freed up and it should result in a lower frame time, game time, and scripts time.

## Results v2

*See commit b3d554366de5029e1e4875c5a7567ddc95098c59*

| Row | Change | Frame (ms) | Game (ms) | Scripts (ms) | Garbage (bytes per frame) |
|---|---:|---:|---:|---:|---:|
|P0| Baseline, spawn delay @ 2s | 10.38ms | 0.69ms | 0.69ms | ~86B |
|P4| Reimplement object pooling, maximum number of targets set to 6 | 6.95ms | 0.67ms | 0.67ms | ~64B |

Supporting evidence: [Evidence/Performance](../Evidence/Performance/)

### Experimental Measurements
| Row | Change | Frame (ms) | Game (ms) | Scripts (ms) | Garbage (bytes per frame) |
|---|---:|---:|---:|---:|---:|
|P0.3| Decrease spawn delay to 0.1s | 11.18ms | 0.83ms | 0.83ms | ~215B |
|P0.4| Decrease spawn delay to 0.001s | 13.2ms | 1.19ms | 1.2ms | ~215B |
|P5| Increase maximum number of targets to 10 | 7.23ms | 0.63ms | 0.63ms | ~64B |
|P6| Increase maximum number of targets to 100 | 8.2ms | 1.1ms | 1.1ms | ~64B |

Supporting evidence: [Evidence/Performance](../Evidence/Performance/)

## Evaluation of Results v2
After a more proper implementation of object pooling, the frame time is now significantly lower by ~3.43ms. Game and script time are marginally lower on average, however the profiler shows more dips and spikes than before which had a steadier plateau of activity. The hikes and dips are more apparent when the number of pooled objects is increased.

In both results v1 and results v2, there are spikes every other frame. I suspect this is due to running the game in editor, as the game was tested in the Unity emulator rather than on a target mobile device. This is a limitation of this performance investigation and optimisation process, however performance issues have not been noticeable when built to mobile as shown in playtesting (see [Evidence/Testing](../Evidence/Testing/)).

I am concluding that if the game can run this well with the overhead of the Unity Editor emulator, it is highly likely to run just as well if not better on a mobile device using efficient ARM processors.
