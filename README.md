# Karting ML-Agents

A Unity karting game in which AI drivers are trained with reinforcement learning using Unity ML-Agents. It was built as an academic project on top of Unity's Karting Microgame template.

## Features

- Karting game with a menu, a main race scene, laps and timed game modes, and win and lose scenes.
- AI kart driver (`KartAgent`) that follows a series of checkpoints around the track. It runs in either a training mode or an inference mode.
- The agent is rewarded for passing checkpoints, moving towards the next checkpoint, accelerating and driving fast.
- Training scenes in `Assets/Karting/Scenes/MLTraining/` and a trained neural network (`KartClassic_NeuralNetwork.nn`) in `Assets/Karting/Prefabs/AI/`.
- A race controller that ranks the karts by checkpoints passed and shows the positions on screen.
- Keyboard input for the player kart.

## Tech stack

- Unity 2021.3.24f1 (`ProjectSettings/ProjectVersion.txt`)
- Universal Render Pipeline
- Unity ML-Agents package `com.unity.ml-agents` 2.0.1 and Barracuda 2.0.0
- Python `mlagents` package for training (not included; use a release compatible with the Unity package)

## Project layout

```text
Assets/
  Karting/Scenes/              menu, race, laps, time, win and lose scenes
  Karting/Scenes/MLTraining/   training and demo scenes
  Karting/Scripts/AI/          KartAgent, the ML-Agents driver
  Karting/Scripts/custom/      race controller and kart helpers
  Karting/Prefabs/AI/          trainer config and trained network
  ML-Agents/Timers/            timing logs written by ML-Agents
Packages/                      package manifest
ProjectSettings/               Unity project settings
```

## Run the game

1. Install Unity 2021.3.24f1 (Unity Hub).
2. Open this folder as a project in Unity Hub and let it import the packages.
3. Open `Assets/Karting/Scenes/IntroMenu.unity` and press Play.

## Train the drivers

The trainer configuration is `Assets/Karting/Prefabs/AI/kart_mg_trainer_config.yaml`. It uses the PPO trainer with default hyperparameters and small overrides for the `ArcadeDriver`, `4x4Driver`, `MuscleDriver` and `RoadsterDriver` behaviours.

```bash
python -m venv venv
source venv/bin/activate        # on Windows: venv\Scripts\activate
pip install mlagents            # pin a release compatible with com.unity.ml-agents 2.0.1
mlagents-learn Assets/Karting/Prefabs/AI/kart_mg_trainer_config.yaml --run-id=karting_run
```

Then press Play in the Unity editor with a training scene open (for example `Assets/Karting/Scenes/MLTraining/KartClassic_Training.unity`). Results are written to the `results/` folder.

## Credits

Based on the Unity Karting Microgame template; see `Assets/Karting/ThirdPartyNotice.txt` for third-party notices.

## Authors

- Gil Silva
- Nuno Moutinho
- Daniel Moreira
