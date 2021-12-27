using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class GameScene : MonoBehaviour, IGameScene
{
    [field: SerializeField] public Camera MainCamera { get; set; }
    [SerializeField] private GameState state;

    public Scene _;

    protected void Awake()
    {
        if (!GameManager.BootCheck())
            return;

        GameManager.GameState = state;
        OnAwake();
    }

    protected virtual void OnAwake() { }
}
