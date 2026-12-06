using System.Collections;
using UnityEngine;

public class VragMorozilshik : MonoBehaviour
{
    [Header("Ќастройки заморозки")]
    [Tooltip("Ќа каком рассто€нии враг может дот€нутьс€ и заморозить геро€.")]
    public float радиус«аморозки = 3.5f;

    [Tooltip("ѕерезар€дка способности заморозки в секундах.")]
    public float перезар€дка = 6f;

    [Tooltip("—колько героев враг может заморозить за всю свою жизнь (0 = без ограничений, только по таймеру).")]
    public int максимум«аморозок = 1;

    private EnemyHealth здоровье¬рага;
    private int сделано«аморозок = 0;

    private void Awake()
    {
        здоровье¬рага = GetComponent<EnemyHealth>();
    }

    private void Start()
    {
        StartCoroutine(÷икл«аморозки());
    }

    private IEnumerator ÷икл«аморозки()
    {
        while (true)
        {
            yield return new WaitForSeconds(перезар€дка);

            if (здоровье¬рага != null && здоровье¬рага.IsDead) yield break;
            if (максимум«аморозок > 0 && сделано«аморозок >= максимум«аморозок) yield break;

            PokazRadiusaGeroya цель = ЌайтиЅлижайшего—вободного√еро€();
            if (цель != null)
            {
                AnimatsiyaVraga анимаци€ = GetComponent<AnimatsiyaVraga>();
                if (анимаци€ != null)
                {
                    анимаци€.ѕовернуть (цель.transform.position);
                    анимаци€.«апуститьјтаку();
                }

                цель.«аморозитьЌавсегда();
                сделано«аморозок++;
                Debug.Log($"[ћорозильщик] √ерой Ђ{цель.name}ї заморожен! ”далите его, чтобы освободить место.");
            }
        }
    }

    private PokazRadiusaGeroya ЌайтиЅлижайшего—вободного√еро€()
    {
        PokazRadiusaGeroya ближайший = null;
        float минимальна€ƒистанци€ = радиус«аморозки;

        foreach (var герой in PokazRadiusaGeroya.¬се√ероиЌа арте)
        {
            if (герой == null || герой.заморожен) continue;

            float дистанци€ = Vector2.Distance(transform.position, герой.transform.position);
            if (дистанци€ <= минимальна€ƒистанци€)
            {
                минимальна€ƒистанци€ = дистанци€;
                ближайший = герой;
            }
        }

        return ближайший;
    }

    // –исует в окне Scene голубой круг дальности заморозки при выделении префаба врага
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, радиус«аморозки);
    }
}
