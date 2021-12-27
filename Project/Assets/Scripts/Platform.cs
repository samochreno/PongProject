using samochreno;
using System;
using UnityEngine;

public class Platform : MonoBehaviour
{
    [field: SerializeField] public float PlatformSize { get; private set; }
    [SerializeField] private float speed;

    private int score = -1;
    public int Score 
    { 
        get => score; 
        set
        {
            score = value;
            OnScoreChanged(this, EventArgs.Empty);
        }
    }

    public EventHandler OnScoreChanged;

    public SpriteRenderer SpriteRenderer { get; private set; }
    public Animator Animator { get; private set; }

    private void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        Animator = GetComponent<Animator>();
    }

    private void Start() => Score = 0;

    public void Move(float t_timeStep, DirectionEnum t_dir)
    {
        var step = speed * t_timeStep;
        var newPos = transform.position;

        var camSize = GameManager.GetCameraSize(Level.Singleton.MainCamera);
        var maxY = camSize.y / 2f;

        var maxPosY = maxY - PlatformSize / 2f;
        var minPosY = maxPosY * -1f;

        if (t_dir == DirectionEnum.Up)
            newPos.y += step;
        else if (t_dir == DirectionEnum.Down)
            newPos.y -= step;
        else
            throw new Exception("Invalid direction.");

        newPos.y = Mathf.Clamp(newPos.y, minPosY, maxPosY);

        transform.position = newPos;
    }

    public void Flash() => Animator.SetTrigger(Const.AnimationPlatformHit);
}
