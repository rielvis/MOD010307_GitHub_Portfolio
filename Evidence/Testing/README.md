# Testing Evidence

Below are images and evidence demonstrating use of the VS Code debugger and playtesting.

### VS Code Debugging
This one below demonstrates use of a breakpoint, as well as watching certain variables, in order to solve issue #4. The ratio arithmetic appears to be working as intended to scale the camera with the end-device resolution.

![image](/Evidence/Testing/debugging-issue4.png)

These two below demonstrate a breakpoint at (and watching of) a line of code that should be changing a sprite renderer colour for issue #6.

The first one here is the first attempt at solving by using if statements to "snap" the colour from full yellow, to orange, and then to red. The watched variable is showing that this is not working as intended as the G value remains at 255 (integer value equal to `1f`).

![image](/Evidence/Testing/MG1-debugging-issue6-2.png)

The second one here is a later attempt by binding the G value to the shot timer and gradually fade from yellow to red. The watched variable shows this to be working as the G is less than `1f` (float value equal to 255).

![image](/Evidence/Testing/MG1-debugging-issue6-1.png)

Before investigating issue #4 and #6:

![image](MG1-debugging-issue6-before.png)

After investigating issue #4 and #6:

![image](MG1-debugging-issue6-result.png)
