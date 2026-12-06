using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class VsplyvayusheeOkno : MonoBehaviour
{
    [Header("Ќастройки про€влени€")]
    [Tooltip("ƒлительность плавного по€влени€ окна в секундах.")]
    public float врем€ѕо€влени€ = 0.35f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(јнимаци€ѕро€влени€());
    }

    private IEnumerator јнимаци€ѕро€влени€()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false; // Ѕлокируем случайные клики, пока окно про€вл€етс€
        float прошло¬ремени = 0f;

        while (прошло¬ремени < врем€ѕо€влени€)
        {
            // »спользуем unscaledDeltaTime, чтобы работало при паузе игры (timeScale = 0)
            прошло¬ремени += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(прошло¬ремени / врем€ѕо€влени€);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true; // ¬ключаем кнопки, когда окно полностью про€вилось
    }
}