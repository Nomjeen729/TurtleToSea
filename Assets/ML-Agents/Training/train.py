"""Run ML-Agents with TorchScript ONNX export and the selected Editor port."""
from functools import partial

from mlagents.torch_utils import torch


def use_legacy_onnx_export():
    torch.onnx.export = partial(torch.onnx.export, dynamo=False)


if __name__ == "__main__":
    use_legacy_onnx_export()
    from mlagents.trainers import learn

    options = learn.parse_command_line()
    create_factory = learn.create_environment_factory

    def create_editor_factory(env_path, no_graphics, no_graphics_monitor, seed,
                              num_areas, timeout_wait, start_port, env_args, log_dir):
        if env_path is None:
            start_port = options.env_settings.base_port
        return create_factory(env_path, no_graphics, no_graphics_monitor, seed,
                              num_areas, timeout_wait, start_port, env_args, log_dir)

    learn.create_environment_factory = create_editor_factory
    learn.run_cli(options)
