# Hyperparameters

| Parameter | [Baseline](../config/turtle-baseline.yaml) | [Lower learning rate](../config/turtle-low-lr.yaml) |
|---|---:|---:|
| Learning rate | 0.0003 | 0.0001 |
| Batch size | 128 | 128 |
| Buffer size | 2048 | 2048 |
| Gamma | 0.99 | 0.99 |
| Time horizon | 64 | 64 |
| Maximum training steps | 50,000 | 50,000 |
| Network | 2 × 64 | 2 × 64 |

Both early runs used the same course and seed. [See the measured results](tensorboard.md).

[← Back to project overview](../README.md)
