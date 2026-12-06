using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class KartochkaGeroya : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Ќастройки геро€")]
    [Tooltip("ѕрефаб геро€, который по€витс€ на карте.")]
    public GameObject префаб√еро€;

    [Tooltip("»м€ геро€, которое напишетс€ на карточке (если пусто Ч возьмЄтс€ им€ префаба).")]
    public string им€√еро€;

    [Tooltip("ƒальность атаки этого геро€ (будет показана кругом вокруг зоны при наведении).")]
    public float радиусјтаки = 3f;

    [Header("Ёлементы карточки")]
    [Tooltip("“екстовое поле (TextMeshPro) внутри карточки, куда запишетс€ им€.")]
    public TMP_Text текст»мениЌа арточке;

    [Header("¬ид призрака при перетаскивании")]
    [Tooltip("ѕрозрачность следа под курсором (от 0.1 до 1).")]
    [Range(0.1f, 1f)]
    public float прозрачностьѕризрака = 0.6f;

    [Tooltip("—лой, на котором лежат оранжевые зоны размещени€.")]
    public LayerMask слой«он–азмещени€ = ~0;

    private GameObject призрак√еро€;
    private Camera основна€ амера;
    private CanvasGroup canvasGroup;
    private ZonaRazmesheniya зонаѕод урсором;

    private void Awake()
    {
        основна€ амера = Camera.main;
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void Start()
    {
        ќбновить¬ид арточки();
    }

    private void OnValidate()
    {
        ќбновить¬ид арточки();
    }

    public void ќбновить¬ид арточки()
    {
        if (текст»мениЌа арточке == null) return;

        if (!string.IsNullOrEmpty(им€√еро€))
            текст»мениЌа арточке.text = им€√еро€;
        else if (префаб√еро€ != null)
            текст»мениЌа арточке.text = префаб√еро€.name;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (MenedzherRazmesheniya.Instance != null && !MenedzherRazmesheniya.Instance.ћожно–азмещать)
            return;

        if (префаб√еро€ == null)
        {
            Debug.LogWarning("[ арточка] Ќе назначен префаб геро€!");
            return;
        }

        canvasGroup.alpha = 0.6f;
        if (MenedzherRazmesheniya.Instance != null)
            MenedzherRazmesheniya.Instance.ѕодсветить—вободные«оны(true);

        —оздатьѕризрак»зѕрефаба();
        ќбновитьѕозициюѕризрака(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (призрак√еро€ == null) return;

        ќбновитьѕозициюѕризрака(eventData.position);

        // ѕровер€ем, навели ли мы карточку на свободную оранжевую зону
        ZonaRazmesheniya найденна€«она = Ќайти—вободную«онуѕодћышью(eventData.position);

        if (найденна€«она != зонаѕод урсором)
        {
            // ”бираем круг со старой зоны
            if (зонаѕод урсором != null)
                зонаѕод урсором.—крыть–адиусјтаки();

            зонаѕод урсором = найденна€«она;

            // –исуем круг на новой зоне
            if (зонаѕод урсором != null)
                зонаѕод урсором.ѕоказать–адиусјтаки(радиусјтаки);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;

        if (зонаѕод урсором != null)
        {
            зонаѕод урсором.—крыть–адиусјтаки();
            зонаѕод урсором = null;
        }

        if (MenedzherRazmesheniya.Instance != null)
            MenedzherRazmesheniya.Instance.ѕодсветить—вободные«оны(false);

        if (призрак√еро€ == null) return;

        ZonaRazmesheniya целева€«она = Ќайти—вободную«онуѕодћышью(eventData.position);
        if (целева€«она != null)
        {
            if (целева€«она.ѕоставить√еро€(префаб√еро€))
            {
                if (MenedzherRazmesheniya.Instance != null)
                    MenedzherRazmesheniya.Instance.«афиксироватьѕостановку();
            }
        }

        Destroy(призрак√еро€);
        призрак√еро€ = null;
    }

    private ZonaRazmesheniya Ќайти—вободную«онуѕодћышью(Vector2 экранна€ѕозици€)
    {
        Vector2 мирова€ѕозици€ћыши = основна€ амера.ScreenToWorldPoint(экранна€ѕозици€);
        Collider2D[] попавшие оллайдеры = Physics2D.OverlapPointAll(мирова€ѕозици€ћыши, слой«он–азмещени€);

        foreach (var коллайдер in попавшие оллайдеры)
        {
            ZonaRazmesheniya зона = коллайдер.GetComponent<ZonaRazmesheniya>();
            if (зона != null && !зона.«ан€та)
                return зона;
        }

        return null;
    }

    private void —оздатьѕризрак»зѕрефаба()
    {
        призрак√еро€ = new GameObject("ѕризрак√еро€");
        SpriteRenderer префабSR = префаб√еро€.GetComponentInChildren<SpriteRenderer>();

        if (префабSR != null)
        {
            SpriteRenderer sr = призрак√еро€.AddComponent<SpriteRenderer>();
            sr.sprite = префабSR.sprite;
            sr.flipX = префабSR.flipX;
            sr.flipY = префабSR.flipY;

            Color цвет = префабSR.color;
            цвет.a = прозрачностьѕризрака;
            sr.color = цвет;

            призрак√еро€.transform.localScale = префабSR.transform.lossyScale;
            sr.sortingLayerID = префабSR.sortingLayerID;
            sr.sortingOrder = 100;
        }
    }

    private void ќбновитьѕозициюѕризрака(Vector2 экранна€ѕозици€)
    {
        Vector3 worldPos = основна€ амера.ScreenToWorldPoint(экранна€ѕозици€);
        worldPos.z = 0f;
        призрак√еро€.transform.position = worldPos;
    }
}
