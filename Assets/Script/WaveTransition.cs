
using System.Collections;
using UnityEngine;
using TMPro;

public class WaveTransition : MonoBehaviour
{
    [Header("Wave Info")]
    public RectTransform waveInfoTransform;
    public TMP_Text waveInfoText;

    [Header("Countdown")]
    public TMP_Text countdownText;

    [Header("Animation")]
    public Vector2 hiddenPosition;
    public Vector2 centerPosition;

    public float slideDuration = 0.15f;
    public int countdownDuration = 3;

    void Start()
    {
        waveInfoTransform.anchoredPosition = hiddenPosition;

        waveInfoText.gameObject.SetActive(false);
        countdownText.gameObject.SetActive(false);
    }

    public IEnumerator PlayTransition(int nextWave)
    {
        waveInfoText.text = "Wave " + nextWave + " in...";

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayWaveComplete();
        }

        waveInfoText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(true);

        yield return StartCoroutine(
            MoveText(hiddenPosition, centerPosition)
        );

        for (int i = countdownDuration; i >= 0; i--)
        {
            countdownText.text = i.ToString();

            if (i > 0)
            {
                yield return new WaitForSecondsRealtime(1f);
            }
        }

        yield return StartCoroutine(
            MoveText(centerPosition, hiddenPosition)
        );

        waveInfoText.gameObject.SetActive(false);
        countdownText.gameObject.SetActive(false);
    }

    IEnumerator MoveText(Vector2 start, Vector2 end)
    {
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / slideDuration
            );

            waveInfoTransform.anchoredPosition =
                Vector2.Lerp(start, end, progress);

            yield return null;
        }

        waveInfoTransform.anchoredPosition = end;
    }
}
