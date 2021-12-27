using UnityEngine;
using samochreno;
using System.Collections;

public class Ball : MonoBehaviour
{
    [SerializeField] private float ballSize;

    [SerializeField] private float startSpeed;
    [SerializeField] private float normalSpeed;

    [SerializeField] private float shakeStrength;
    [SerializeField] private float shakeLength;
    [SerializeField] private float shakeFrequency;

    private float speed;
    private Vector2 direction;
    private Vector2 velocity;

    private Animator anim;

    private Coroutine lastTrailOpacityLerpCo;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Start() => Reset();

    private void Update()
    {
        UpdateRotation();

        void UpdateRotation() // Convert velocity to rotation and apply.
        {
            var rotation = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            transform.eulerAngles = new Vector3(0f, 0f, rotation);
        }
    }

    public void UpdatePosition(float t_timeStep)
    {
        var camSize = GameManager.GetCameraSize(Level.Singleton.MainCamera);

        var maxY = camSize.y / 2f;
        var minY = maxY * -1f;

        var maxX = camSize.y / 3f * 4f / 2f;
        var minX = maxX * -1;

        var maxBallY = maxY - (ballSize / 2f);
        var minBallY = minY + (ballSize / 2f);

        var maxBallX = maxX - (ballSize / 2f);
        var minBallX = minX + (ballSize / 2f);

        var step = t_timeStep * speed * direction;
        var newPos = (Vector2)transform.position + step;

        velocity = step / t_timeStep;

        CheckCollision();

        void CheckCollision()
        {
            if (direction.x > 0)
            {
                if (newPos.x > maxBallX)
                {
                    Level.Singleton.LeftPlatform.Score += 1;
                    Reset();
                    return;
                }
            }
            else if (direction.x < 0)
            {
                if (newPos.x < minBallX)
                {
                    Level.Singleton.RightPlatform.Score += 1;
                    Reset();
                    return;
                }
            }

            if (direction.y > 0)
            {
                if (newPos.y > maxBallY)
                {
                    var overLimitBy = SMath.Distance(newPos.y, maxBallY);
                    newPos.y = maxBallY - overLimitBy;

                    OnHitTopOrBot();
                }
            }
            else if (direction.y < 0)
            {
                if (newPos.y < minBallY)
                {
                    var overLimitBy = SMath.Distance(newPos.y, minBallY);
                    newPos.y = minBallY + overLimitBy;

                    OnHitTopOrBot();
                }
            }

            void OnHitTopOrBot()
            {
                direction.y *= -1f;
                SpawnBallParticles();
                PlaySquashAndStretchAnim();
                ShakeScreen();
            }

            transform.position = newPos;
        }
    }

    private Vector2 GetRandomDirection() => new Vector2(
        x: (Random.Range(0, 2) == 0) ? 0.5f : -0.5f,
        y: (Random.Range(0, 2) == 0) ? 0.5f : -0.5f
        );

    private void Reset()
    {
        ShakeScreen();
        InitDirectionAndPos();
        InitSpeed();
        Level.Singleton.MiddleLineFadeOut();

        void InitDirectionAndPos()
        {
            direction = GetRandomDirection();

            var newPos = Vector2.zero;
            var camSize = GameManager.GetCameraSize(Level.Singleton.MainCamera);

            var maxY = camSize.y / 2f;
            var minY = maxY * -1f;

            var maxBallY = maxY - (ballSize / 2f);
            var minBallY = minY + (ballSize / 2f);

            newPos.y = Random.Range(minBallY, maxBallY);
            transform.position = newPos;
        }
    
        void InitSpeed() => speed = startSpeed;
    }

    public void OnHitPlatform(Platform t_platform)
    {
        speed = normalSpeed;

        Vector2 newDirection;
        var middleY = t_platform.transform.position.y;
        var topY = middleY + (t_platform.PlatformSize / 2f) + ballSize / 2f;
        var botY = middleY - (t_platform.PlatformSize / 2f) - ballSize / 2f;

        var directionX = direction.x > 0 ? -1f : 1f;

        // (Value - Min) / (Max - Min).
        var directionY = (transform.position.y - botY) / (topY - botY);
        directionY = directionY * 2f - 1f;

        newDirection = new Vector2(directionX, directionY);
        newDirection.Normalize();

        direction = newDirection;

        SpawnBallParticles();
        SpawnPlatformParticles();
        PlaySquashAndStretchAnim();
        ShakeScreen();
        t_platform.Flash();

        void SpawnPlatformParticles()
        {
            var platformParticle = ObjectPooler.Get(Const.PlatformParticle, t_platform.transform);
            platformParticle.transform.position = new Vector2(
                x: t_platform.transform.position.x,
                y: transform.position.y
                );

            var platformParticleSystem = platformParticle.GetComponent<ParticleSystem>();

            var main = platformParticleSystem.main;
            main.startColor = t_platform.SpriteRenderer.color;

            platformParticleSystem.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D t_other)
    {
        if (t_other.CompareTag(Const.TagPlatform))
            OnHitPlatform(t_other.GetComponent<Platform>());
    }

    private void SpawnBallParticles()
    {
        var ballParticle = ObjectPooler.Get(Const.BallParticle, transform);
            ballParticle.transform.position = transform.position;
            ballParticle.GetComponent<ParticleSystem>().Play();
    }

    private void PlaySquashAndStretchAnim()
    {
        anim.SetTrigger(Const.AnimationBallSquashAndStretch);
    }

    private void ShakeScreen() => MainCameraController.Shake(
        t_strength: shakeStrength,
        t_length: shakeStrength,
        t_frequency: shakeFrequency
        );
}
