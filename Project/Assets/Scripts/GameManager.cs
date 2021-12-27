using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;

public enum GameState
{
    Level,
}

public class GameManager : MonoBehaviour
{
    public static GameManager Singleton { get; private set; }

    public static GameState GameState { get; set; }

    private Vector2Int lastCheckedRes;
    public static EventHandler OnResolutionChanged;

    [SerializeField] private TextMeshProUGUI d_text;

    private void Awake()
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

        DontDestroyOnLoad(gameObject);
        InvokeRepeating(nameof(d_UpdateDebugText), 0f, 0.3f);
    }

    public static bool BootCheck()
    {
        if ((!Boot.IsBooted) && (SceneManager.GetActiveScene().name != Const.SceneBoot))
        {
            SceneManager.LoadScene(Const.SceneBoot);
            return false;
        }

        return true;
    }

    private void Update()
    {
        CheckRes();

        void CheckRes()
        {
            if (lastCheckedRes.x != Screen.width || lastCheckedRes.y != Screen.height)
            {
                lastCheckedRes = new Vector2Int(Screen.width, Screen.height);
                OnResolutionChanged?.Invoke(Singleton, EventArgs.Empty);
            }

            if (Input.GetKeyDown(KeyCode.F11))
            {
                var isFullscreen = Screen.fullScreen;

                if (!isFullscreen)
                {
                    Screen.SetResolution(
                        width: Screen.currentResolution.width,
                        height: Screen.currentResolution.height,
                        fullscreen: Screen.fullScreen = !isFullscreen
                        );
                }
            }
        }
    }

    private void d_UpdateDebugText()
    {
        //d_text.SetText( "FPS: " + (int)((1f / (Time.deltaTime) * Time.timeScale)));
    }

    private void OnApplicationFocus(bool t_isFocused) { }

    public static void QuitGame() => Application.Quit();

    public static Camera GetMainCamera() => GameState switch
    {
        GameState.Level => Level.Singleton.MainCamera,
        _ => throw new Exception()
    };

    /// <summary>
    /// Returns a world distance that would be needed to draw input amount of pixels on the screen.
    /// <para/>
    /// Useful for drawing 1 pixel lines etc.
    /// </summary>
    public static float GetWorldPixelDistance(int t_distanceInPixels) => Vector2.Distance(
        a: GetMainCamera().ScreenToWorldPoint(Vector2.zero),
        b: GetMainCamera().ScreenToWorldPoint(new Vector2(t_distanceInPixels, 0f))
        );

    public static Vector2 GetMainCameraSize()
    {
        var cam = GetMainCamera();
        var camSize = new Vector2(2f * cam.orthographicSize * cam.aspect, 2f * cam.orthographicSize);
        return camSize;
    }

    public static Vector2 GetCameraSize(Camera t_cam) => new(
        x: 2f * t_cam.orthographicSize * t_cam.aspect,
        y: 2f * t_cam.orthographicSize
        );

    public static Vector3 CursorToWorldPoint() => GetMainCamera().ScreenToWorldPoint(Input.mousePosition);

    public static Vector3 MainCameraToWorldPoint(Vector2 t_inputPos) => GetMainCamera().ScreenToWorldPoint(t_inputPos);

    public static bool IsPointerOverUIObject()
    {
        PointerEventData eventDataCurrentPosition = new(EventSystem.current);
        eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        List<RaycastResult> results = new();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }

    public static void DebugDrawPoint(Vector3 t_point, Color t_color, float t_duration)
    {
        var small1 = new Vector3(0.05f, 0.05f, 0.05f);
        var small2 = new Vector3(0.05f, -0.05f, 0.05f);

        Debug.DrawLine(t_point + small1, t_point - small1, t_color, t_duration);
        Debug.DrawLine(t_point + small2, t_point - small2, t_color, t_duration);
    }
}
