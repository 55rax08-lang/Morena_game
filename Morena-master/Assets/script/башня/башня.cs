using UnityEngine;
using UnityEngine.UI; // Для работы со Slider и Image (прогресс-баром)
using TMPro;

public class BashnyaBazy : MonoBehaviour
{
    public static BashnyaBazy Instance { get; private set; }

    [Header("Здоровье башни")]
    [Tooltip("Максимальное количество жизней или прочности башни.")]
    public int максимальноеЗдоровье = 20;

    [Tooltip("Текущее здоровье (видно в игре).")]
    public int текущееЗдоровье;

    [Header("Прогресс-бар здоровья")]
    [Tooltip("Перетащи сюда UI-элемент Slider (если используешь слайдер).")]
    public Slider слайдерЗдоровья;

    [Tooltip("Или перетащи сюда Image с типом Filled (если полоска сделана картинкой).")]
    public Image полоскаЗаполнения;

    [Tooltip("Текст поверх или рядом с полоской (необязательно).")]
    public TMP_Text текстЗдоровьяБашни;

    public bool Разрушена => текущееЗдоровье <= 0;

    private void Awake()
    {
        Instance = this;
        текущееЗдоровье = максимальноеЗдоровье;
    }

    private void Start()
    {
        if (слайдерЗдоровья != null)
        {
            слайдерЗдоровья.minValue = 0;
            слайдерЗдоровья.maxValue = максимальноеЗдоровье;
            слайдерЗдоровья.value = текущееЗдоровье;
        }

        ОбновитьUI();
    }

    /// <summary>
    /// Вызывается врагом, когда он доходит до конечной точки пути.
    /// </summary>
    public void ПолучитьУрон(int урон)
    {
        if (Разрушена || урон <= 0) return;

        текущееЗдоровье = Mathf.Max(0, текущееЗдоровье - урон);
        ОбновитьUI();

        if (Разрушена)
        {
            Поражение();
        }
    }

    private void ОбновитьUI()
    {
        // 1. Обновляем Slider, если он назначен
        if (слайдерЗдоровья != null)
            слайдерЗдоровья.value = текущееЗдоровье;

        // 2. Обновляем картинку-прогрессбар, если она назначена
        if (полоскаЗаполнения != null && максимальноеЗдоровье > 0)
            полоскаЗаполнения.fillAmount = (float)текущееЗдоровье / максимальноеЗдоровье;

        // 3. Обновляем цифры текста (например, 20/20)
        if (текстЗдоровьяБашни != null)
            текстЗдоровьяБашни.text = $"{текущееЗдоровье}/{максимальноеЗдоровье}";
    }

    private void Поражение()
    {
        if (MenedzherUrovnya.Instance != null)
            MenedzherUrovnya.Instance.ПоказатьПоражение();
        else
            Time.timeScale = 0f;
    }
}
