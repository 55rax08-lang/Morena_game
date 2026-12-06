using UnityEngine;

public class Vedunya : MonoBehaviour
{
    [Header("Характеристики Ведуньи")]
    public float радиусАтаки = 3.5f;
    public float перезарядка = 1.8f;
    public int урон = 25;
    public float радиусВзрываМагии = 1.5f;

    [Header("Снаряд с радиусом")]
    public GameObject префабСнаряда;

    private float таймерАтаки;
    private AnimatsiyaGeroya анимация;

    private void Awake()
    {
        анимация = GetComponent<AnimatsiyaGeroya>();
    }

    private void Update()
    {
        таймерАтаки -= Time.deltaTime;
        if (Mathf.Approximately(Mathf.Max(0f, таймерАтаки), 0f))
        {
            АтаковатьПоПлощади();
        }
    }

    private void АтаковатьПоПлощади()
    {
        Collider2D[] врагиВРадиусе = Physics2D.OverlapCircleAll(transform.position, радиусАтаки);
        Transform ближайшийВраг = null;
        float минДистанция = Mathf.Infinity;

        foreach (var коллайдер in врагиВРадиусе)
        {
            if (коллайдер.CompareTag("vrag"))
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
            таймерАтаки = перезарядка;

            if (анимация != null)
            {
                анимация.ПовернутьК(ближайшийВраг.position);
                анимация.ЗапуститьАтаку();
            }

            if (префабСнаряда != null)
            {
                GameObject пуля = Instantiate(префабСнаряда, transform.position, Quaternion.identity);
                Snaryad скриптСнаряда = пуля.GetComponent<Snaryad>();

                if (скриптСнаряда != null)
                {
                    скриптСнаряда.ЗадатьЦель(ближайшийВраг, урон, радиусВзрываМагии);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, радиусАтаки);
    }
}
