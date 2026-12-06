using UnityEngine;

public class VragGorynych : MonoBehaviour
{
    [Header("Способности Горыныча")]
    [Tooltip("Сколько ХП восстанавливает каждую секунду.")]
    public float регенерацияВСекунду = 8f;

    [Tooltip("Во сколько раз ускоряется, когда остаётся меньше половины ХП.")]
    public float множительЯрости = 1.6f;

    private EnemyHealth здоровье;
    private EnemyMovment движение;
    private SpriteRenderer рендер;
    private bool вЯрости = false;

    private void Awake()
    {
        здоровье = GetComponent<EnemyHealth>();
        движение = GetComponent<EnemyMovment>();
        рендер = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (здоровье == null || здоровье.IsDead) return;

        // 1. Постоянная регенерация здоровья
        if (!Mathf.Approximately(здоровье.текущееЗдоровье, здоровье.максимальноеЗдоровье))
        {
            здоровье.текущееЗдоровье = Mathf.Min(
                здоровье.максимальноеЗдоровье,
                здоровье.текущееЗдоровье + регенерацияВСекунду * Time.deltaTime
            );
        }

        // 2. Впадаем в ярость при падении ХП ниже 50%
        if (!вЯрости && Mathf.Approximately(Mathf.Min(здоровье.HealthPercent, 0.5f), здоровье.HealthPercent))
        {
            вЯрости = true;
            if (движение != null)
                движение.скорость *= множительЯрости;

            if (рендер != null)
                рендер.color = new Color(1f, 0.3f, 0.3f, 1f); // Краснеет от ярости
        }
    }
}
