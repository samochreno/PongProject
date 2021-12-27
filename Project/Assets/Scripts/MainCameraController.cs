using System.Collections;
using UnityEngine;

public static class MainCameraController
{
    private static Coroutine lastShakeCo;

    public static void Shake(float t_strength, float t_length, float t_frequency)
    {
        if (lastShakeCo != null)
            GameManager.Singleton.StopCoroutine(lastShakeCo);

        if (t_length < float.Epsilon)
            return;

        lastShakeCo = GameManager.Singleton.StartCoroutine(CoShake());

        IEnumerator CoShake()
        {
            var timer = 0f;

            while (timer < t_length)
            {
                var currentStrength = Mathf.Lerp(t_strength, 0f, timer / t_length);

                var newPos = Vector3.zero;

                newPos.x = Random.Range(-1f, 1f) * currentStrength;
                newPos.y = Random.Range(-1f, 1f) * currentStrength;
                newPos.z = Const.CameraPosZ;

                GameManager.GetMainCamera().transform.position = newPos;

                yield return new WaitForSeconds(t_frequency);
                timer += t_frequency;
            }
        }
    }    
}
