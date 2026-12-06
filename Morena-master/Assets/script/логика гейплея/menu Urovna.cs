using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuUrovney : MonoBehaviour
{
    [System.Serializable]
    public class ƒанные”ровн€
    {
        [Tooltip(" нопка этого уровн€ на карте.")]
        public Button кнопкаЌа арте;

        [Tooltip("«аголовок окна (например: ”–ќ¬≈Ќ№ 1).")]
        public string заголовок = "”–ќ¬≈Ќ№ 1";

        [Tooltip("ќписание уровн€.")]
        [TextArea(2, 4)]
        public string описание = "«ащитите башню от первой волны врагов.";

        [Header("„то нового на уровне (оставь пустым, если новинок нет)")]
        [Tooltip(" артинка нового врага, геро€ или механики.")]
        public Sprite картинкаЌовинки;

        [Tooltip("ѕодпись к новинке (например: Ќовый враг: ћорозильщик).")]
        public string текстЌовинки;
    }

    [Header("—писок уровней по пор€дку (1, 2, 3...)")]
    public ƒанные”ровн€[] уровни;

    [Header("¬ид пройденных уровней")]
    [Tooltip(" артинка (Sprite), котора€ по€витс€ на месте каждого пройденного уровн€ (например, флажок).")]
    public Sprite картинкаѕройденного”ровн€;

    [Tooltip("–азмер картинки пройденного уровн€ (если 0 Ч оставит размер самой кнопки).")]
    public Vector2 размер артинкиѕройденного = Vector2.zero;

    [Header("¬сплывающа€ плашка предпросмотра (по макету)")]
    public GameObject окноѕредпросмотра;
    public TMP_Text текст«аголовка;
    public TMP_Text текстќписани€;
    public GameObject блокЌовинки;
    public Image картинкаЌовинкиUI;
    public TMP_Text текстЌовинкиUI;
    public Button кнопка»грать;
    public Button кнопка«акрыть;

    private int выбранный»ндекс—цены = -1;

    private void Start()
    {
        Time.timeScale = 1f;

        if (окноѕредпросмотра != null)
            окноѕредпросмотра.SetActive(false);

        if (кнопка«акрыть != null)
        {
            кнопка«акрыть.onClick.RemoveAllListeners();
            кнопка«акрыть.onClick.AddListener(«акрытьќкно);
        }

        if (кнопка»грать != null)
        {
            кнопка»грать.onClick.RemoveAllListeners();
            кнопка»грать.onClick.AddListener(«апустить¬ыбранный”ровень);
        }

        ќбновить арту”ровней();
    }

    public void ќбновить арту”ровней()
    {
        int доступный”ровень = PlayerPrefs.GetInt(MenedzherUrovnya. Ћё„_ѕ–ќ√–≈——ј, 1);

        for (int i = 0; i < уровни.Length; i++)
        {
            ƒанные”ровн€ данные = уровни[i];
            if (данные == null || данные.кнопкаЌа арте == null) continue;

            int индекс—цены”ровн€ = i + 1;
            Button кнопка = данные.кнопкаЌа арте;

            кнопка.onClick.RemoveAllListeners();

            if (индекс—цены”ровн€ < доступный”ровень)
            {
                // 1. ”ровень ѕ–ќ…ƒ≈Ќ: включаем объект, ставим твою картинку и убираем цифру/нажатие
                кнопка.gameObject.SetActive(true);
                кнопка.interactable = false;

                // —крываем цифру/текст внутри кнопки, чтобы осталась только тво€ картинка
                TMP_Text текст нопки = кнопка.GetComponentInChildren<TMP_Text>(true);
                if (текст нопки != null)
                    текст нопки.gameObject.SetActive(false);

                Image картинка нопки = кнопка.GetComponent<Image>();
                if (картинка нопки != null && картинкаѕройденного”ровн€ != null)
                {
                    картинка нопки.sprite = картинкаѕройденного”ровн€;
                    картинка нопки.color = Color.white;
                    картинка нопки.preserveAspect = true;

                    if (размер артинкиѕройденного != Vector2.zero)
                        кнопка.GetComponent<RectTransform>().sizeDelta = размер артинкиѕройденного;
                }
            }
            else if (индекс—цены”ровн€ == доступный”ровень)
            {
                // 2. “≈ ”ў»… уровень: виден на карте и открывает плашку при клике
                кнопка.gameObject.SetActive(true);
                кнопка.interactable = true;

                TMP_Text текст нопки = кнопка.GetComponentInChildren<TMP_Text>(true);
                if (текст нопки != null)
                    текст нопки.gameObject.SetActive(true);

                int индекс = i;
                int сцена = индекс—цены”ровн€;
                кнопка.onClick.AddListener(() => ќткрытьќкно”ровн€(индекс, сцена));
            }
            else
            {
                // 3. Ѕ”ƒ”ў»… уровень: полностью скрыт с карты до прохождени€ предыдущего
                кнопка.gameObject.SetActive(false);
            }
        }
    }

    private void ќткрытьќкно”ровн€(int индекс¬ћассиве, int индекс—цены)
    {
        ƒанные”ровн€ данные = уровни[индекс¬ћассиве];
        выбранный»ндекс—цены = индекс—цены;

        if (текст«аголовка != null)
            текст«аголовка.text = данные.заголовок;

        if (текстќписани€ != null)
            текстќписани€.text = данные.описание;

        bool естьЌовинка = данные.картинкаЌовинки != null || !string.IsNullOrEmpty(данные.текстЌовинки);
        if (блокЌовинки != null)
            блокЌовинки.SetActive(естьЌовинка);

        if (естьЌовинка)
        {
            if (картинкаЌовинкиUI != null)
            {
                картинкаЌовинкиUI.gameObject.SetActive(данные.картинкаЌовинки != null);
                картинкаЌовинкиUI.sprite = данные.картинкаЌовинки;
                картинкаЌовинкиUI.preserveAspect = true;
            }

            if (текстЌовинкиUI != null)
                текстЌовинкиUI.text = данные.текстЌовинки;
        }

        if (окноѕредпросмотра != null)
            окноѕредпросмотра.SetActive(true);
    }

    public void «акрытьќкно()
    {
        if (окноѕредпросмотра != null)
            окноѕредпросмотра.SetActive(false);
    }

    private void «апустить¬ыбранный”ровень()
    {
        if (выбранный»ндекс—цены > 0 && выбранный»ндекс—цены < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(выбранный»ндекс—цены);
        else
            Debug.LogWarning($"[ћеню] —цена с индексом {выбранный»ндекс—цены} не добавлена в Build Settings!");
    }

    public void —броситьѕрогрессƒл€“еста()
    {
        PlayerPrefs.DeleteKey(MenedzherUrovnya. Ћё„_ѕ–ќ√–≈——ј);
        PlayerPrefs.Save();
        // ѕерезагружаем сцену меню, чтобы вернуть исходные спрайты и размеры кнопок
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
