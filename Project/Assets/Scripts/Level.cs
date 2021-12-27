using samochreno;
using System;
using TMPro;
using UnityEngine;

public class Level : GameScene
{
    public static Level Singleton { get; private set; }
    
    [field: SerializeField] public Ball Ball { get; private set; }

    [field: SerializeField] public Platform LeftPlatform { get; private set; }
    [field: SerializeField] public Platform RightPlatform { get; private set; }

    [SerializeField] private TextMeshProUGUI leftScoreText;
    [SerializeField] private TextMeshProUGUI rightScoreText;

    [SerializeField] private Animator leftScoreAnim;
    [SerializeField] private Animator rightScoreAnim;

    [SerializeField] private Animator middleLineAnim;

    protected override void OnAwake()
    {
        if (Singleton == null)
        {
            Singleton = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LeftPlatform.OnScoreChanged += OnLeftScoreChanged;
        RightPlatform.OnScoreChanged += OnRightScoreChanged;
    }

    private void OnDestroy()
    {
        LeftPlatform.OnScoreChanged -= OnLeftScoreChanged;
        RightPlatform.OnScoreChanged -= OnRightScoreChanged;
    }

    private void FixedUpdate()
    {
        var timeStep = Time.fixedDeltaTime;

        Ball.UpdatePosition(timeStep);

        UpdateInput(KeyCode.W, KeyCode.S, LeftPlatform);
        UpdateInput(KeyCode.UpArrow, KeyCode.DownArrow, RightPlatform);

        void UpdateInput(KeyCode t_up, KeyCode t_down, Platform platform)
        {
            var move = 0f;

            if (Input.GetKey(t_up))
                move += 1f;

            if (Input.GetKey(t_down))
                move -= 1f;

            if (move != 0f)
                platform.Move(timeStep, move > 0f ? DirectionEnum.Up : DirectionEnum.Down);
        }
    }

    private void OnLeftScoreChanged(object t_sender, EventArgs t_e)
    {
        leftScoreText.SetText(LeftPlatform.Score.ToString());
        leftScoreAnim.SetTrigger(Const.AnimationScoreFlash);
    }

    private void OnRightScoreChanged(object t_sender, EventArgs t_e)
    {
        rightScoreText.SetText(RightPlatform.Score.ToString());
        rightScoreAnim.SetTrigger(Const.AnimationScoreFlash);
    }

    public void MiddleLineFadeOut() => middleLineAnim.SetTrigger(Const.AnimationMiddleLineFadeOut);
}
