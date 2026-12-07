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
| Garbage (bytes per frame) | ~81B |

Supporting evidence: `Evidence/Performance/...`

## Experimental Measurements
| Row | Change | Frame (ms) | Game (ms) | Scripts (ms) | Garbage (bytes per frame) |
|---|---:|---:|---:|---:|---:|
|P0| Baseline | 10.38ms | 0.69ms | 0.69ms | ~81B |
|P1| Decrease spawn delay to 1s | 10.62ms | 0.69ms | 0.69ms | ~215B |
|P2| Decrease spawn delay to 0.5s | 11.13ms | 0.71ms | 0.71ms | ~215B |
|P3| Decrease spawn delay to 0.1s | 11.18ms | 0.83ms | 0.83ms | ~215B |
|P4| Decrease spawn delay to 0.001s | 13.2ms | 1.19ms | 1.2ms | ~215B |

## Analysis
From the experimental measurements of decreasing spawn delay (increasing spawn rate), the time it takes to process increases accordingly. All level readings appear to be below 16.7ms for a 60fps target.

Target behaviour with these measurements is as follows:
- Each target is instantiated from a prefab.
- Each target moves across the screen...
- When each target reaches a set position off screen, it is destroyed.

## Changes
Explain what you plan to change and why.

## Results

| Row | Change | Frame (ms) | Game (ms) | Scripts (ms) | Garbage (KB per frame) |
|---|---:|---:|---:|---:|---:|
|P0| Baseline | | | | |
|P1| | | | | |
|P2| | | | | |
|P3| | | | | |
|P4| | | | | |

Supporting evidence: `Evidence/Performance/...`

## Evaluation
Was the optimisation worthwhile?

Consider actual performance improvement, responsiveness, memory use, battery-sensitive work, maintainability, code readability, development time and limitations of the measurements.

## Further Work
- 
