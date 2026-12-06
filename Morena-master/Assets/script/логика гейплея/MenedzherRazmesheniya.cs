using System.Collections.Generic;
using UnityEngine;
using TMPro; // ѕодключена библиотека TextMeshPro

public class MenedzherRazmesheniya : MonoBehaviour
{
    public static MenedzherRazmesheniya Instance { get; private set; }

    [Header("Ћимит и перезар€дка")]
    [Tooltip("ћаксимум героев на карте одновременно (цифра 5 в макете).")]
    public int максимум√ероев = 5;

    [Tooltip("¬рем€ ожидани€ перед следующей постановкой геро€ в секундах (10с в макете).")]
    public float перезар€дка–азмещени€ = 10f;

    [Header("—сылки на UI (TextMeshPro)")]
    [Tooltip("“екст лимита (например, 1/5).")]
    public TMP_Text текстЋимита;

    [Tooltip("“екст таймера перезар€дки (например, 10с).")]
    public TMP_Text текст“аймера;

    [Header("—осто€ние (видно в игре)")]
    public int текущее оличество√ероев = 0;
    public float оставшеес€¬рем€ѕерезар€дки = 0f;

    private readonly List<ZonaRazmesheniya> все«оны = new List<ZonaRazmesheniya>();

    public bool ћожно–азмещать =>
        текущее оличество√ероев < максимум√ероев && оставшеес€¬рем€ѕерезар€дки <= 0f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ќбновитьUI();
    }

    private void Update()
    {
        if (оставшеес€¬рем€ѕерезар€дки > 0f)
        {
            оставшеес€¬рем€ѕерезар€дки -= Time.deltaTime;
            if (оставшеес€¬рем€ѕерезар€дки < 0f)
                оставшеес€¬рем€ѕерезар€дки = 0f;

            ќбновитьUI();
        }
    }

    public void «арегистрировать«ону(ZonaRazmesheniya зона)
    {
        if (!все«оны.Contains(зона))
            все«оны.Add(зона);
    }

    /// <summary>
    /// ¬ызываетс€, когда игрок успешно поставил геро€ на зону.
    /// </summary>
    public void «афиксироватьѕостановку()
    {
        текущее оличество√ероев++;
        оставшеес€¬рем€ѕерезар€дки = перезар€дка–азмещени€;
        ќбновитьUI();
    }

    /// <summary>
    /// ¬ызываетс€, если геро€ удалили или продали.
    /// </summary>
    public void ќсвободитьћесто√еро€()
    {
        текущее оличество√ероев = Mathf.Max(0, текущее оличество√ероев - 1);
        ќбновитьUI();
    }

    /// <summary>
    /// ѕодсвечивает все свободные оранжевые зоны, пока игрок т€нет карточку.
    /// </summary>
    public void ѕодсветить—вободные«оны(bool включить)
    {
        foreach (var зона in все«оны)
        {
            if (зона != null)
                зона.”становитьѕодсветку(включить && !зона.«ан€та);
        }
    }

    private void ќбновитьUI()
    {
        if (текстЋимита != null)
            текстЋимита.text = $"{текущее оличество√ероев}/{максимум√ероев}";

        if (текст“аймера != null)
        {
            текст“аймера.text = оставшеес€¬рем€ѕерезар€дки > 0f
                ? $"{Mathf.CeilToInt(оставшеес€¬рем€ѕерезар€дки)}с"
                : "√отово";
        }
    }
}
