# TensorBoard

## Cumulative reward

![Cumulative reward](reward.png)

From 40,000 to 50,000 steps, the baseline averaged **−1.055** across 17 logged summaries. The lower learning rate run averaged **−1.116** across 8 summaries. These were early training runs. The wider-course demo evaluation is described in the [project overview](../README.md#why-the-demo-uses-an-earlier-checkpoint).

## Episode length

![Episode length](episode-length.png)

## Policy loss

![Policy loss](policy-loss.png)

To view the historical runs in the configured Windows environment, launch [Open-TensorBoard.cmd](../Open-TensorBoard.cmd) and visit `http://localhost:6006`.

[← Back to project overview](../README.md)

The local address opens only after TensorBoard starts on your computer. The charts above can be viewed directly on GitHub.
