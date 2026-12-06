using UnityEngine;

public class GeroyProbivatel : MonoBehaviour
{
    [Header("Характеристики героя")]
    public float радиусАтаки = 4.5f;
    public float перезарядка = 2.0f;
    public int урон = 30;
    public string тегВрага = "vrag";

    [Header("Префаб пробивающего снаряда")]
    [Tooltip("Перетащи сюда префаб копья/стрелы со скриптом ProbivnoySnaryad.")]
    public GameObject префабКопья;

    private float таймер;
    private PokazRadiusaGeroya данныеГероя;
    private AnimatsiyaGeroya анимация;

    private void Awake()
    {
        данныеГероя = GetComponent<PokazRadiusaGeroya>();
        анимация = GetComponent<AnimatsiyaGeroya>();
        if (данныеГероя != null)
            радиусАтаки = данныеГероя.радиусАтаки;
    }

    private void Update()
    {
        if (данныеГероя != null && данныеГероя.заморожен) return;

        таймер -= Time.deltaTime;
        if (Mathf.Approximately(Mathf.Max(0f, таймер), 0f))
        {
            ВыстрелитьНасквозь();
        }
    }

    private void ВыстрелитьНасквозь()
    {
        Collider2D[] врагиВРадиусе = Physics2D.OverlapCircleAll(transform.position, радиусАтаки);
        Transform ближайшийВраг = null;
        float минДистанция = Mathf.Infinity;

        foreach (var коллайдер in врагиВРадиусе)
        {
            if (коллайдер.CompareTag(тегВрага))
            {
                float дистанция = Vector2.Distance(transform.position, коллайдер.transform.position);
                if (Mathf.Approximately(Mathf.Min(дистанция, минДистанция), дистанция))
                {
                    минДистанция = дистанция;
                    ближайшийВраг = коллайдер.transform;
                }
            }
        }

        if (ближайшийВраг != null)
        {
            таймер = перезарядка;

            if (анимация != null)
            {
                анимация.ПовернутьК(ближайшийВраг.position);
                анимация.ЗапуститьАтаку();
            }

            if (префабКопья != null)
            {
                GameObject снаряд = Instantiate(префабКопья, transform.position, Quaternion.identity);
                ProbivnoySnaryad скрипт = снаряд.GetComponent<ProbivnoySnaryad>();

                if (скрипт != null)
                {
                    Vector3 направление = ближайшийВраг.position - transform.position;
                    // Снаряд летит чуть дальше радиуса атаки, чтобы задеть врагов за спиной цели
                    скрипт.Запустить(направление, урон, радиусАтаки + 1.5f);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, радиусАтаки);
    }
}
