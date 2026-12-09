# Turtle to Sea

**A Unity reinforcement learning project about finding a safe route from beach to ocean.**

[Watch the agent demo](docs/demo.mp4) · [Explore training configs](config/) · [See the learning curves](#training-notebook)

```text
TURTLE BEACH       Two rocks, one shoreline     PPO agent or keyboard
CORAL PASSAGE      Three gates, one sea exit    Keyboard challenge
```

## From hatchery to shoreline

In **Turtle Beach**, the turtle starts inland and learns to reach the water without colliding with either rock. Choose **Watch PPO Agent** to see the trained policy or **Play Yourself** to try the same course.

**Coral Passage** is a larger 3D island with staggered reefs and one exit between two beacons. Clear the three tide markers in order for 20 points each, then reach the sea for another 40. The HUD tracks time, collisions, score, and session results. This course currently supports manual play.

### Launch the demo

1. Open the project in **Unity 6000.6.12f1**.
2. Open `Assets/Scenes/TurtleBeach.unity` and press **Play**.
3. Select a mode. In manual play, hold **W** to move forward and use **A / D** to turn.

The AI demo uses [TurtleWideBest.onnx](Assets/TurtleWideBest.onnx) directly in Unity. If the scene is configured for training, stop Play and select **TurtleToSea → Set Up Trained Demo**.

## How the turtle learns

| Part | Turtle Beach implementation |
|---|---|
| Observation | Six numbers representing the local X/Z offsets to the water and both rocks, scaled by 16 |
| Action | One discrete choice per decision among idle, forward, turn left, and turn right |
| Reward | +1 for reaching the water, −1 for hitting a rock or leaving the beach, with progress shaping and a small step penalty |
| Episode | Ends on success, collision, leaving the beach, or timeout after 600 agent steps |
| Trainer | PPO in ML-Agents, with 24 parallel copies of the beach in the training player |

## Training notebook

The early learning-rate experiment kept the course, seed, and other settings fixed. Each run used about **50,000 steps**. The values below average the logged cumulative-reward summaries in the **40k–50k** window.

| Run | Learning rate | Mean of logged rewards | Summaries |
|---|---:|---:|---:|
| [Baseline](config/turtle-baseline.yaml) | 0.0003 | −1.055 | 17 |
| [Lower learning rate](config/turtle-low-lr.yaml) | 0.0001 | −1.116 | 8 |

![TensorBoard cumulative reward for the learning-rate runs](docs/reward.png)

<details>
<summary>Episode length and policy loss</summary>

![TensorBoard episode length](docs/episode-length.png)

![TensorBoard PPO policy loss](docs/policy-loss.png)

</details>

On this early course, the baseline had a slightly higher average reward in the measured window. The wider course and shoreline-centered reward shaping came later.

### Independent demo evaluation

| Checkpoint on the wider course | Sea reached | Success rate |
|---|---:|---:|
| Selected for the demo, 149,990 training steps | 48 / 60 | 80% |
| Final checkpoint, 180,025 training steps | 44 / 60 | 73.3% |

Both checkpoints were tested separately from training, from the full starting position with sampled actions. The selected checkpoint recorded **24 / 30** successes in each of two batches. These results apply to **Turtle Beach**. Coral Passage has no recorded PPO evaluation.

## Training and TensorBoard

The Windows training environment used ML-Agents 1.1.0, PyTorch 2.14.1 CPU, and TensorBoard 2.20.0. In Unity, select **TurtleToSea → Set Up Training** and **Build Training Player**. Run the Python launcher in `Assets/ML-Agents/Training` with that executable and a YAML configuration. The early comparison used an earlier course and reward configuration, so the YAML files alone do not reproduce the original curves with the current scene.

Open [Open-TensorBoard.cmd](Open-TensorBoard.cmd) in the configured Windows environment and go to [localhost:6006](http://localhost:6006) to view the historical runs.
