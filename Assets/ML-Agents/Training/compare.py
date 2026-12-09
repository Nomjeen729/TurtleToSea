"""Print comparable reward summaries from the two TensorBoard runs."""
from pathlib import Path
from statistics import mean

from tensorboard.backend.event_processing.event_accumulator import EventAccumulator


def load_rewards(run):
    folder = Path(__file__).parent / "results" / run / "TurtleToSea"
    events = EventAccumulator(str(folder), size_guidance={"scalars": 0}).Reload()
    return {entry.step: entry.value for entry in events.Scalars("Environment/Cumulative Reward")}


if __name__ == "__main__":
    runs = ("turtle-baseline-parallel", "turtle-low-lr")
    try:
        baseline, low_lr = (load_rewards(run) for run in runs)
        shared_steps = sorted(baseline.keys() & low_lr.keys())
        if not shared_steps:
            raise ValueError("The two runs do not have a shared logged step yet.")
    except (OSError, KeyError, ValueError) as error:
        raise SystemExit(f"Comparison unavailable: {error}")

    final_step = shared_steps[-1]
    recent_steps = shared_steps[-5:]
    print(f"Common final step: {final_step:,}")
    for run, rewards in zip(runs, (baseline, low_lr)):
        print(f"{run}: final reward {rewards[final_step]:+.3f}; "
              f"mean of last {len(recent_steps)} logged rewards "
              f"{mean(rewards[step] for step in recent_steps):+.3f}")


