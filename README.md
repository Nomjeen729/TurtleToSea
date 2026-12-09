# From sand to sea

> Two rocks separate a hatchling from the water. Can it learn a route around them?

[See one successful crossing](docs/demo.mp4)

[Environment](docs/environment.md) · [Observations](docs/observations.md) · [Actions](docs/actions.md) · [Rewards](docs/rewards.md) · [Hyperparameters](docs/hyperparameters.md) · [TensorBoard](docs/tensorboard.md)

## Follow one crossing

```mermaid
flowchart LR
    A["Start on sand"] --> B["Observe the two rocks and water"]
    B --> C["Choose a movement"]
    C --> D["Reach water or reset"]
```

The turtle observes six numbers: the local X and Z offsets to the water and both rocks, scaled by 16. Its PPO policy chooses one of four actions: idle, move forward, turn left, or turn right.

Reaching the water gives **+1**. Hitting a rock or leaving the beach gives **−1**. During movement, the turtle gets a small reward for reducing its distance to shore and a small penalty per decision. An episode ends on arrival, collision, leaving the beach, or after 600 agent steps.

## Why the demo uses an earlier checkpoint

On the wider beach, the checkpoint at **149,990 training steps** reached the sea in **48 of 60** independent attempts. Both batches finished at **24/30**. The final checkpoint at **180,025 steps** reached the sea in **44 of 60** attempts. Each attempt started from the full route and sampled the policy's actions. The game loads the checkpoint with more successful crossings.

<details>
<summary>Read the earlier learning-rate experiment</summary>

I kept the seed, course, and other settings fixed and compared two PPO runs of about 50,000 steps. In the 40k–50k window, the [baseline at 0.0003](config/turtle-baseline.yaml) averaged **−1.055** across 17 logged reward summaries. The [run at 0.0001](config/turtle-low-lr.yaml) averaged **−1.116** across 8 summaries. The baseline had the higher mean in this window. These runs used the earlier course and reward configuration.

![Reward curves for the two early runs](docs/reward.png)

[Episode length](docs/episode-length.png) · [Policy loss](docs/policy-loss.png) · [Longer training configuration](config/turtle-long-horizon.yaml)

</details>

## Take the controls

Open the project with **Unity 6000.6.12f1**. Open `Assets/Scenes/TurtleBeach.unity` and press **Play**.

- **Watch PPO Agent** runs the [selected model](Assets/TurtleWideBest.onnx) on Turtle Beach. If the scene is set up for training, stop Play and choose **TurtleToSea → Set Up Trained Demo** first.
- **Play Yourself** lets you drive the same route. Hold **W** to move forward and use **A / D** to turn.
- **Coral Passage** is a manual island challenge. Starting from a corner, pass three tide markers in order and reach the one sea exit between two beacons. Each marker earns 20 points and the exit earns 40. The HUD shows the current attempt and session results. The PPO evaluation above applies to Turtle Beach.

<details>
<summary>Training setup and TensorBoard</summary>

The Windows training environment used ML-Agents 1.1.0, PyTorch 2.14.1 CPU, and TensorBoard 2.20.0. In Unity, select **TurtleToSea → Set Up Training** and **Build Training Player**. The training player runs 24 copies of the beach in parallel. Run the Python launcher in `Assets/ML-Agents/Training` with that executable and a YAML configuration.

The current scene uses the wider course and shoreline-centered reward shaping. Reproducing the early comparison also requires the earlier course and reward configuration.

In the configured Windows environment, open [Open-TensorBoard.cmd](Open-TensorBoard.cmd) and visit [localhost:6006](http://localhost:6006) for the historical runs.

</details>
