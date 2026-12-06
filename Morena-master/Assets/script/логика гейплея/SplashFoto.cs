using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Показывает «фото-заставку» поверх всего экрана: затемнение, плавное появление,
/// медленное приближение и плавное исчезновение. Всё строится в рантайме,
/// поэтому в сцене нужен только объект с этим скриптом и картинками.
/// </summary>
public class SplashFoto : MonoBehaviour
{
    [Header("Фотографии 1..4 (по порядку)")]
    public Sprite[] фотографии = new Sprite[4];

    [Header("Параметры показа")]
    [Tooltip("Сколько всего секунд держится заставка.")]
    public float длительность = 3.6f;

    [Tooltip("До какого масштаба приближается фото (1 — без приближения).")]
    public float приближение = 1.18f;

    [Tooltip("Секунд на проявление.")]
    public float проявление = 0.35f;

    [Tooltip("Секунд на исчезновение.")]
    public float исчезновение = 0.55f;

    private bool идёт;

    public bool Идёт => идёт;

    /// <summary>Показать фото с номером 1..4. По окончании вызовется «после».</summary>
    public void Показать(int номер, Action после = null)
    {
        if (идёт) return;
        StartCoroutine(Показ(номер, после));
    }

    private IEnumerator Показ(int номер, Action после)
    {
        Sprite фото = null;
        if (фотографии != null && номер >= 1 && номер <= фотографии.Length)
            фото = фотографии[номер - 1];

        if (фото == null)
        {
            после?.Invoke();
            yield break;
        }

        идёт = true;

        // ---------------------------------------------------------- оверлей
        GameObject канвасОбъект = new GameObject("SplashCanvas");
        Canvas канвас = канвасОбъект.AddComponent<Canvas>();
        канвас.renderMode = RenderMode.ScreenSpaceOverlay;
        канвас.sortingOrder = 5000;

        CanvasScaler масштаб = канвасОбъект.AddComponent<CanvasScaler>();
        масштаб.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        масштаб.referenceResolution = new Vector2(1920f, 1080f);
        масштаб.matchWidthOrHeight = 0.5f;

        канвасОбъект.AddComponent<GraphicRaycaster>();

        // чёрная подложка
        GameObject фонОбъект = new GameObject("Фон");
        фонОбъект.transform.SetParent(канвасОбъект.transform, false);
        Image фон = фонОбъект.AddComponent<Image>();
        фон.color = new Color(0f, 0f, 0f, 0f);
        фон.raycastTarget = true;
        RectTransform фонРт = фон.rectTransform;
        фонРт.anchorMin = Vector2.zero;
        фонРт.anchorMax = Vector2.one;
        фонРт.offsetMin = Vector2.zero;
        фонРт.offsetMax = Vector2.zero;

        // само фото
        GameObject фотоОбъект = new GameObject("Фото");
        фотоОбъект.transform.SetParent(канвасОбъект.transform, false);
        Image картинка = фотоОбъект.AddComponent<Image>();
        картинка.sprite = фото;
        картинка.preserveAspect = true;
        картинка.raycastTarget = true;
        RectTransform фотоРт = картинка.rectTransform;
        фотоРт.anchorMin = Vector2.zero;
        фотоРт.anchorMax = Vector2.one;
        фотоРт.offsetMin = Vector2.zero;
        фотоРт.offsetMax = Vector2.zero;
        фотоРт.localScale = Vector3.one;

        Color цветФото = картинка.color;
        цветФото.a = 0f;
        картинка.color = цветФото;

        // ---------------------------------------------------------- анимация
        float прошло = 0f;
        while (прошло < длительность)
        {
            прошло += Time.unscaledDeltaTime;
            float доля = Mathf.Clamp01(прошло / Mathf.Max(0.01f, длительность));

            float альфа = 1f;
            if (прошло < проявление)
                альфа = Mathf.Clamp01(прошло / Mathf.Max(0.01f, проявление));
            float осталось = длительность - прошло;
            if (осталось < исчезновение)
                альфа = Mathf.Min(альфа, Mathf.Clamp01(осталось / Mathf.Max(0.01f, исчезновение)));

            // приближение с плавным торможением
            float зум = Mathf.Lerp(1f, Mathf.Max(1f, приближение), 1f - Mathf.Pow(1f - доля, 2.4f));
            фотоРт.localScale = new Vector3(зум, зум, 1f);

            цветФото.a = альфа;
            картинка.color = цветФото;

            Color цветФона = фон.color;
            цветФона.a = Mathf.Clamp01(альфа * 1.2f);
            фон.color = цветФона;

            yield return null;
        }

        UnityEngine.Object.Destroy(канвасОбъект);
        идёт = false;
        после?.Invoke();
    }
}
