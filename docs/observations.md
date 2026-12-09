# Observations

The Turtle Beach policy receives **six numbers** at each decision. They describe the positions of three objects relative to the turtle.

| Object | Inputs |
|---|---|
| Water goal | Local X offset, local Z offset |
| Left rock | Local X offset, local Z offset |
| Right rock | Local X offset, local Z offset |

For each object, the agent subtracts the turtle's position from the center of the object's collider. It rotates that difference into the turtle's local frame and divides the X and Z components by 16. Positive local X means the object is to the turtle's right. Positive local Z means it is ahead. For example, an object 4 units to the right and 8 units ahead is represented by **(0.25, 0.50)**.

This representation gives the policy information about the goal and nearby obstacles as the turtle turns. The model uses these six vector inputs and outputs a choice among four discrete actions.

[See the four actions](actions.md) · [Back to project overview](../README.md)
