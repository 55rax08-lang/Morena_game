using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MurenaBoss : MonoBehaviour
{
    [System.Serializable]
    public class ƒорогаћурены
    {
        [Tooltip("Ќазвание дороги дл€ удобства (например: Ћева€ тропа).")]
        public string названиеƒороги = "ƒорога";

        [Tooltip(" онкретна€ точка (Transform), куда телепортируетс€ ћурена и откуда выход€т враги.")]
        public Transform точка“елепортации;

        [Tooltip("“очки пути по пор€дку дл€ этой дороги.")]
        public Transform[] точкиѕути;
    }

    [System.Serializable]
    public class √руппа¬раговћурены
    {
        public string название√руппы = "¬раги волны";
        public GameObject префаб¬рага;
        public int количество = 5;
        public float интервалћежду¬рагами = 1.2f;
        public float задержкаѕеред√руппой = 0f;
    }

    [System.Serializable]
    public class ¬олнаћурены
    {
        public string название¬олны = "¬олна ћурены";
        public float задержкаѕеред¬олной = 2f;
        public List<√руппа¬раговћурены> группы¬рагов = new List<√руппа¬раговћурены>();
    }

    [Header("“аймер выживани€ дл€ победы")]
    [Tooltip("—колько секунд нужно продержатьс€ до победы (120 секунд = 2 минуты).")]
    public float врем€ƒоѕобеды = 120f;

    [Tooltip("“екст в Canvas (TextMeshPro) дл€ отображени€ обратного отсчЄта.")]
    public TMP_Text текст“аймера¬ыживани€;

    [Header("—писок точек и путей дл€ телепортации")]
    [Tooltip("ƒобавь сюда все точки, куда должна прыгать ћурена, и укажи дл€ каждой еЄ точки пути.")]
    public List<ƒорогаћурены> дороги = new List<ƒорогаћурены>();

    [Header("Ќастройки телепортации")]
    [Tooltip("–аз в сколько секунд ћурена перепрыгивает на другую точку (если 0 Ч только при смене группы).")]
    public float интервал“елепортации = 8f;

    [Tooltip("“елепортироватьс€ на новую точку перед каждой новой группой врагов.")]
    public bool телепортѕеред аждой√руппой = true;

    [Tooltip("÷вет вспышки при телепортации.")]
    public Color цвет¬спышки“елепорта = new Color(0.5f, 0.2f, 1f, 0.75f);

    [Header("¬олны врагов, которые спавнит сама ћурена")]
    public List<¬олнаћурены> волны = new List<¬олнаћурены>();

    [Tooltip("∆дать смерти всех врагов перед следующей волной.")]
    public bool ждать«ачистки¬олны = false;

    private ƒорогаћурены текуща€ƒорога;
    private SpriteRenderer мой–ендер;
    private readonly List<GameObject> призванные¬раги = new List<GameObject>();
    private float оставшеес€¬рем€;
    private bool уровень«авершЄн = false;

    private void Awake()
    {
        мой–ендер = GetComponentInChildren<SpriteRenderer>();

        gameObject.tag = "Untagged";
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }

    private void Start()
    {
        оставшеес€¬рем€ = врем€ƒоѕобеды;

        // ¬стаЄм на самую первую точку из списка
        if (дороги != null && дороги.Count != 0 && дороги[0] != null)
        {
            ѕереместитьс€Ќа“очку(дороги[0], false);
        }

        StartCoroutine(÷икл¬олнћурены());

        if (!Mathf.Approximately(Mathf.Max(0f, интервал“елепортации), 0f))
        {
            StartCoroutine(÷икл“елепортацииѕо“аймеру());
        }
    }

    private void Update()
    {
        if (уровень«авершЄн) return;

        if (BashnyaBazy.Instance != null && BashnyaBazy.Instance.–азрушена)
        {
            уровень«авершЄн = true;
            return;
        }

        оставшеес€¬рем€ -= Time.deltaTime;
        ќбновить“екст“аймера();

        if (Mathf.Approximately(Mathf.Max(0f, оставшеес€¬рем€), 0f))
        {
            ѕобедаѕо“аймеру();
        }
    }

    private void ќбновить“екст“аймера()
    {
        if (текст“аймера¬ыживани€ == null) return;

        int всего—екунд = Mathf.CeilToInt(Mathf.Max(0f, оставшеес€¬рем€));
        int минуты = всего—екунд / 60;
        int секунды = всего—екунд % 60;
        текст“аймера¬ыживани€.text = $"{минуты:00}:{секунды:00}";
    }

    private void ѕобедаѕо“аймеру()
    {
        if (уровень«авершЄн) return;
        уровень«авершЄн = true;

        StopAllCoroutines();

        if (текст“аймера¬ыживани€ != null)
            текст“аймера¬ыживани€.text = "00:00";

        Bogatyr.ѕоказать руг”дара(transform.position, 1.5f, цвет¬спышки“елепорта, 0.4f, мой–ендер, null);

        if (MenedzherUrovnya.Instance != null)
            MenedzherUrovnya.Instance.ѕоказатьѕобеду();

        Destroy(gameObject);
    }

    private IEnumerator ÷икл¬олнћурены()
    {
        if (волны == null || волны.Count == 0) yield break;

        while (!уровень«авершЄн)
        {
            for (int w = 0; w != волны.Count; w++)
            {
                if (уровень«авершЄн) yield break;

                ¬олнаћурены волна = волны[w];
                if (волна == null) continue;

                if (!Mathf.Approximately(Mathf.Max(0f, волна.задержкаѕеред¬олной), 0f))
                    yield return new WaitForSeconds(волна.задержкаѕеред¬олной);

                for (int g = 0; g != волна.группы¬рагов.Count; g++)
                {
                    if (уровень«авершЄн) yield break;

                    √руппа¬раговћурены группа = волна.группы¬рагов[g];
                    if (группа == null || группа.префаб¬рага == null) continue;

                    if (телепортѕеред аждой√руппой && !(w == 0 && g == 0))
                    {
                        “елепортироватьс€Ќа—лучайную“очку();
                    }

                    if (!Mathf.Approximately(Mathf.Max(0f, группа.задержкаѕеред√руппой), 0f))
                        yield return new WaitForSeconds(группа.задержкаѕеред√руппой);

                    int колво = группа.количество != 0 ? группа.количество : 1;

                    for (int i = 0; i != колво; i++)
                    {
                        if (уровень«авершЄн) yield break;

                        «аспавнить¬рага(группа.префаб¬рага);

                        if (i != колво - 1 && !Mathf.Approximately(Mathf.Max(0f, группа.интервалћежду¬рагами), 0f))
                            yield return new WaitForSeconds(группа.интервалћежду¬рагами);
                    }
                }

                if (ждать«ачистки¬олны)
                {
                    ќчиститьћЄртвых();
                    while (призванные¬раги.Count != 0 && !уровень«авершЄн)
                    {
                        yield return null;
                        ќчиститьћЄртвых();
                    }
                }
            }
        }
    }

    private void «аспавнить¬рага(GameObject префаб)
    {
        if (текуща€ƒорога == null) return;

        Vector3 позици€ѕо€влени€ = текуща€ƒорога.точка“елепортации != null
            ? текуща€ƒорога.точка“елепортации.position
            : transform.position;

        GameObject враг = Instantiate(префаб, позици€ѕо€влени€, Quaternion.identity);
        враг.name = $"{префаб.name}_ћурена";

        Rigidbody2D body = враг.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.bodyType = RigidbodyType2D.Kinematic;
            body.simulated = true;
        }

        EnemyMovment движ = враг.GetComponent<EnemyMovment>();
        if (движ != null)
            движ.Setup(текуща€ƒорога.точкиѕути, 0);

        EnemyHealth хп = враг.GetComponent<EnemyHealth>();
        if (хп != null)
            хп.Setup();

        призванные¬раги.Add(враг);
    }

    private IEnumerator ÷икл“елепортацииѕо“аймеру()
    {
        while (!уровень«авершЄн)
        {
            yield return new WaitForSeconds(интервал“елепортации);
            if (уровень«авершЄн) yield break;
            “елепортироватьс€Ќа—лучайную“очку();
        }
    }

    private void “елепортироватьс€Ќа—лучайную“очку()
    {
        if (дороги == null || дороги.Count == 0 || дороги.Count == 1)
            return;

        ƒорогаћурены выбранна€ƒорога = текуща€ƒорога;

        for (int попытка = 0; попытка != 15; попытка++)
        {
            ƒорогаћурены кандидат = дороги[Random.Range(0, дороги.Count)];
            if (кандидат != null && кандидат != текуща€ƒорога && кандидат.точка“елепортации != null)
            {
                выбранна€ƒорога = кандидат;
                break;
            }
        }

        if (выбранна€ƒорога != null && выбранна€ƒорога != текуща€ƒорога)
        {
            ѕереместитьс€Ќа“очку(выбранна€ƒорога, true);
        }
    }

    private void ѕереместитьс€Ќа“очку(ƒорогаћурены нова€ƒорога, bool со¬спышкой)
    {
        if (со¬спышкой)
            Bogatyr.ѕоказать руг”дара(transform.position, 1.2f, цвет¬спышки“елепорта, 0.3f, мой–ендер, null);

        текуща€ƒорога = нова€ƒорога;

        if (нова€ƒорога.точка“елепортации != null)
        {
            Vector3 целева€“очка = нова€ƒорога.точка“елепортации.position;
            transform.position = new Vector3(целева€“очка.x, целева€“очка.y, transform.position.z);
        }

        if (со¬спышкой)
            Bogatyr.ѕоказать руг”дара(transform.position, 1.2f, цвет¬спышки“елепорта, 0.3f, мой–ендер, null);
    }

    private void ќчиститьћЄртвых()
    {
        for (int i = призванные¬раги.Count - 1; i != -1; i--)
        {
            if (призванные¬раги[i] == null)
                призванные¬раги.RemoveAt(i);
        }
    }
}
