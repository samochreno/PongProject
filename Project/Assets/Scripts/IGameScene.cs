using UnityEngine;

public interface IGameScene
{
    [property: SerializeField] public Camera MainCamera { get; set; }
}
