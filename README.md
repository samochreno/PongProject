# Pong

A neon two-player Pong for one keyboard. Glowing paddles, a ball that squashes on impact, particle bursts, screen shake and an animated score.

![A rally with paddle flashes, particles and screen shake](docs/media/rally.webp)

**Unity 2021.2.7f1 · C# · December 2021** · [Download for Windows](../../releases/tag/windows-build)

## About

Pong is a small game, so this one is about how a hit *feels*. A single paddle return sets off a white flash, a burst in the player's colour, a burst from the ball, a squash animation and a camera shake. Scoring flashes the counter, fades the centre line and serves again without stopping the game.

| | |
|---|---|
| ![Paddle hit](docs/media/paddle-hit.jpg) | ![Scoring a point](docs/media/score.webp) |
| A paddle return flashes and throws two sets of particles | A point flashes the score and serves again |

## Controls

| | Up | Down |
|---|---|---|
| Left player | <kbd>W</kbd> | <kbd>S</kbd> |
| Right player | <kbd>↑</kbd> | <kbd>↓</kbd> |

## Videos

GitHub can't play larger videos in the browser. Open one and choose **View raw** to download it.

| Video | Length | What it shows |
|---|---|---|
| [Gameplay](docs/videos/02-gameplay-rally.mp4) | 0:33 | A full rally, wall bounces and a point |
| [Unity editor tour](docs/videos/01-editor-tour.mp4) | 1:29 | The scene, animations, particle prefabs and post-processing |
| [Code tour](docs/videos/03-code-tour.mp4) | 1:01 | Startup, controls, the paddle return and the object pool |

The game has no audio, so the videos are silent.

## Inside Unity

| | |
|---|---|
| ![Level scene](docs/media/unity-level.jpg) | ![Ball animation](docs/media/unity-animation.jpg) |
| The court, paddles and score in the `Level` scene | The ball's squash-and-stretch clip |

## Code worth a look

- [`Ball.cs`](Project/Assets/Scripts/Ball.cs#L151-L175): where the ball touches the paddle decides the return angle.
- [`Level.cs`](Project/Assets/Scripts/Level.cs#L45-L66): the whole court loop fits in one fixed update.
- [`ObjectPooler.cs`](Project/Assets/Scripts/samochreno/ObjectPooler.cs): particles are reused instead of created on every hit.
- [`GhostTrail.cs`](Project/Assets/Scripts/GhostTrail.cs#L44-L69): a finished afterimage effect that never made it into the game.

<details>
<summary><b>How it fits together</b></summary>

```mermaid
flowchart TB
    subgraph startup[Startup]
        Boot[["Boot.unity / Boot.Awake"]]
        Manager[Persistent GameManager prefab]
        Pool[ObjectPooler]
        Boot -->|contains| Manager
        Manager -->|keeps alive| Pool
    end

    subgraph court[Level.unity]
        Level[Level controller]
        Ball[Ball script]
        Paddles[Two Platform instances]
        Score[(Score on each Platform)]
        Keys[/"W/S or Up/Down"/]
        Level -->|fixed step| Ball
        Keys -->|held keys| Level
        Level -->|Move| Paddles
        Paddles -->|2D trigger contact| Ball
        Ball -->|passes an end line| Score
        Score -->|OnScoreChanged| Level
    end

    subgraph presentation[On-screen feedback]
        Anim[Ball squash and paddle flash]
        Particles[BallParticle and PlatformParticle]
        Shake[MainCameraController]
        Camera[Orthographic URP camera]
        Volume[PostProcessing volume]
        TMP[TextMeshPro counters and Flash]
        Line[MiddleLine animator]
    end

    Boot -->|loads court| Level
    Camera -->|orthographic height sets bounds| Ball
    Camera -->|orthographic height clamps Y| Paddles
    Ball -->|wall or paddle impact| Anim
    Ball -->|requests each burst| Pool
    Pool -->|lends an instance| Particles
    Particles -->|ReturnToPool after 2 s| Pool
    Ball -->|impact or serve| Shake
    Manager -->|runs coroutine| Shake
    Shake -->|moves transform| Camera
    Volume -->|post-processing profile| Camera
    Level -->|writes and flashes changed side| TMP
    TMP -->|camera-space canvas| Camera
    Ball -->|serve asks Level to fade line| Line
```

</details>

## Open the project

1. Clone with [Git LFS](https://git-lfs.com) installed.
2. Open the `Project` folder in Unity **2021.2.7f1**.
3. Open `Assets/Scenes/Boot.unity` and press Play.

<sub>Restored from a dated 2021 backup. See [project history](docs/HISTORY.md).</sub>
