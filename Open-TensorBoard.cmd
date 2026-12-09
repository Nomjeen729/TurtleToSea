@echo off
setlocal
cd /d "%~dp0Assets\ML-Agents\Training"
set "TB=%USERPROFILE%\miniconda3\envs\turtle-rl\Scripts\tensorboard.exe"
echo Open http://localhost:6006 in your browser when TensorBoard is ready.
"%TB%" --logdir_spec "PPO 0.0003:results/turtle-baseline-parallel,PPO 0.0001:results/turtle-low-lr" --host 127.0.0.1 --port 6006
pause
