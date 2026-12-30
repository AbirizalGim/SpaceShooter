using System.Collections;
using UnityEngine;

public class GameShake : MonoBehaviour
{
    public float shakeDuration = 0.15f;
    public float shakeMagnitude = 0.08f;

    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake()
    {
        if (ScoreManager.instance != null && Time.timeScale == 0f)
            return;

        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        transform.localPosition = originalPosition;
        shakeCoroutine = StartCoroutine(ShakeEffect());
    }

    IEnumerator ShakeEffect()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            if (ScoreManager.instance != null && Time.timeScale == 0f)
                break;

            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            transform.localPosition = originalPosition +
                                      new Vector3(x, y, 0f);

            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }
}