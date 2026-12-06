using UnityEngine;

/// <summary>
/// Анимация героя: сам поворачивается к ближайшему врагу (анимация поворота)
/// и проигрывает позу атаки/выстрела, когда герой стреляет (анимация выстрела).
/// </summary>
public class AnimatsiyaGeroya : AnimatsiyaSpraysta
{
    [Header("Поворот к врагу")]
    [Tooltip("Герой сам поворачивается к ближайшему врагу.")]
    public bool следитьЗаВрагами = true;

    [Tooltip("Радиус поиска врага (0 — взять радиус атаки героя).")]
    public float радиусОбзора = 0f;

    [Tooltip("Слой(и), на которых ищем врагов.")]
    public LayerMask слойВрагов = ~0;

    [Tooltip("Как часто пересчитывать цель (сек).")]
    public float частотаПоиска = 0.2f;

    [Tooltip("Тег врагов.")]
    public string тегВрага = "vrag";

    [Header("Атака по таймеру (например музыка Баяна)")]
    public bool атакаПоТаймеру = false;
    public float интервалАтакиПоТаймеру = 2.4f;

    private PokazRadiusaGeroya настройкиГероя;
    private Transform цель;
    private float таймерПоиска;
    private float таймерАтаки;

    protected override void Awake()
    {
        base.Awake();
        настройкиГероя = GetComponent<PokazRadiusaGeroya>();
        таймерАтаки = интервалАтакиПоТаймеру;
    }

    protected override void Update()
    {
        if (настройкиГероя != null && настройкиГероя.заморожен) return;

        if (следитьЗаВрагами)
        {
            таймерПоиска -= Time.deltaTime;
            if (таймерПоиска <= 0f)
            {
                таймерПоиска = Mathf.Max(0.05f, частотаПоиска);
                цель = НайтиБлижайшегоВрага();
            }

            if (цель != null) ПовернутьК(цель.position);
        }

        if (атакаПоТаймеру)
        {
            таймерАтаки -= Time.deltaTime;
            if (таймерАтаки <= 0f)
            {
                таймерАтаки = Mathf.Max(0.5f, интервалАтакиПоТаймеру);
                ЗапуститьАтаку();
            }
        }

        base.Update();
    }

    private Transform НайтиБлижайшегоВрага()
    {
        float радиус = радиусОбзора;
        if (радиус <= 0.01f)
            радиус = настройкиГероя != null ? настройкиГероя.радиусАтаки : 3f;

        Collider2D[] попадания = Physics2D.OverlapCircleAll(transform.position, радиус, слойВрагов);

        Transform ближайший = null;
        float минимальнаяДистанция = float.MaxValue;

        for (int i = 0; i < попадания.Length; i++)
        {
            Collider2D коллайдер = попадания[i];
            if (коллайдер == null) continue;
            if (!коллайдер.CompareTag(тегВрага)) continue;

            EnemyHealth враг = коллайдер.GetComponentInParent<EnemyHealth>();
            if (враг != null && враг.IsDead) continue;

            float дистанция = Vector2.Distance(transform.position, коллайдер.transform.position);
            if (дистанция < минимальнаяДистанция)
            {
                минимальнаяДистанция = дистанция;
                ближайший = коллайдер.transform;
            }
        }

        return ближайший;
    }
}
