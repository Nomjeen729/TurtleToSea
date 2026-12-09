# TurtleToSea

A Unity ML-Agents project in which a sea turtle learns to reach the water while avoiding two rocks on a 3D beach. The project includes a keyboard-controlled mode and a trained PPO agent.

## Try it in Unity

Open this folder in Unity **6000.6.12f1**. Open `Assets/Scenes/TurtleBeach.unity` and press **Play**. Choose **Play Yourself** or **Watch PPO Agent** for Turtle Beach. Choose **Play Coral Passage** for the larger second level. Use **W** to move forward and **A / D** to turn.

For the AI demo, the scene uses `Assets/TurtleWideBest.onnx`. If the scene was switched to training mode, stop Play and select **TurtleToSea → Set Up Trained Demo**. No Python process is required to watch the trained model.

[Earlier gameplay recording](docs/demo.mp4) shows a successful run. It was captured before the current in-game menu.


### Coral Passage

Start at the southwest hatchery. Pass through the three route markers in order, then enter the sea through the gap between the beacons. Each marker is worth 20 points and the sea exit is worth 40. Hitting a rock or rail ends the attempt. The HUD shows current score, time, collisions, decisions, reward, and session results per current play mode. Switching mode or level starts a fresh session.

Coral Passage currently supports manual play. The independent PPO evaluation in the HUD is for the included Turtle Beach model, which completed 48 of 60 standalone evaluation episodes. Coral Passage has no recorded PPO evaluation yet.

## Environment and agent

| Component | Implementation |
|---|---|
| Environment | Sand, two static obstacles, and a water trigger. The agent resets on success, collision, leaving the beach, or timeout. |
| Observations | Six values. Local X and Z offsets to the water and to each rock, divided by 16. |
| Actions | One discrete branch. Idle, forward, turn left, turn right. |
| Rewards | +1 for touching water and −1 for hitting a rock or leaving the beach. The current agent also receives 0.18 × progress toward the shoreline center and a −0.002 step penalty. |
| Episode limit | 600 agent steps |
| Training speed | 24 copies of the beach in one Unity process |

## PPO learning-rate comparison

Two runs used the same original course, agent settings, and seed. Each ran for about 50,000 steps. The table averages the raw logged cumulative-reward summaries from 40,000 through 50,000 steps.

| Run | Learning rate | Mean of logged rewards | Logged summaries in window |
|---|---:|---:|---:|
| Baseline | 0.0003 | −1.055 | 17 |
| Low learning rate | 0.0001 | −1.116 | 19 |

The baseline had slightly higher mean reward over that window in this experiment. Both runs were exploratory versions of the agent, before the wider course and shoreline-centered shaping.

![Cumulative reward](docs/reward.png)
![Episode length](docs/episode-length.png)
![PPO policy loss](docs/policy-loss.png)

## Trained agent on the wider course

The selected checkpoint was evaluated on the wider course from the full starting position with sampled actions. It reached the sea in **48 of 60** completed trials, with **24 of 30** in each of two batches. The final checkpoint of that run reached the sea in **44 of 60** trials, so the earlier checkpoint was selected for the demo.

These are results from the standalone Unity evaluation. The live game counts its own attempts.

## Training and logs

The `config/` folder holds copies of the comparison YAML files and the longer-horizon configuration. To rerun against the current scene, select **TurtleToSea → Set Up Training** and **Build Training Player** in Unity, then run the Python launcher in `Assets/ML-Agents/Training` with that Windows executable. The project's Python environment used ML-Agents 1.1.0, PyTorch 2.14.1 CPU, and TensorBoard 2.20.0. The comparison used an earlier course and reward configuration, so these YAML files alone do not reproduce the original results on the current scene.

Open `Open-TensorBoard.cmd` to view the historical comparison logs at [localhost:6006](http://localhost:6006).

