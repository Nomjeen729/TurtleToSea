# Environment

## Turtle Beach

The turtle starts inland on a 3D beach. Two static rocks stand between the start and the shoreline. The task is complete when the turtle enters the water trigger. The rocks are solid obstacles, so route choice matters. Hitting a rock, leaving the beach, or reaching the 600-step episode limit ends the attempt. The next episode resets the turtle at the start during the full-route evaluation.

The training player runs **24 copies** of the beach in parallel to collect experience. In Unity, **Watch PPO Agent** runs the selected model and **Play Yourself** lets you try the course with the keyboard.

## Coral Passage

The second course starts in the southwest corner of a larger island. Three staggered rows of rocks force the route across the beach. Pass the tide markers in order, then enter the sea through the single gap between the beacons. Each marker is worth 20 points and the exit is worth 40. This course is played manually. The trained model and independent success rate are for Turtle Beach.

[How the turtle observes the course](observations.md) · [Back to project overview](../README.md)
