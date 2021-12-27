using UnityEngine;
using UnityEngine.SceneManagement;

public class Boot : MonoBehaviour
{
    public static bool IsBooted { get; private set; }

    private void Awake()
    {
        IsBooted = true;
        SceneManager.LoadScene(Const.SceneLevel);
        Application.targetFrameRate = 0;
        QualitySettings.vSyncCount = 0;
    }
}
