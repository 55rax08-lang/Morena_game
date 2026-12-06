using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ZonaRazmesheniya : MonoBehaviour
{
    [Header("¬изуал зоны")]
    [Tooltip("ќбычный цвет оранжевой точки.")]
    public Color обычный÷вет = new Color(1f, 0.5f, 0f, 0.7f);

    [Tooltip("÷вет, когда игрок т€нет карточку и зона свободна.")]
    public Color цветѕодсветки = new Color(0.2f, 1f, 0.2f, 0.9f);

    [Tooltip("÷вет, когда на зоне уже стоит герой.")]
    public Color цвет«ан€той«оны = new Color(0.5f, 0.5f, 0.5f, 0.3f);

    [Header("¬изуал радиуса атаки")]
    [Tooltip("÷вет линии круга радиуса атаки при наведении.")]
    public Color цвет–адиусајтаки = new Color(0.2f, 0.8f, 1f, 0.85f);

    [Tooltip("“олщина линии круга.")]
    public float толщинаЋинии = 0.08f;

    [Header("Ќастройки")]
    [Tooltip("—лой, на котором наход€тс€ зоны.")]
    public string им€—ло€ = "Default";

    private SpriteRenderer spriteRenderer;
    private GameObject установленный√ерой;
    private LineRenderer лини€–адиуса;

    public bool «ан€та => установленный√ерой != null;
    private bool была«ан€та¬ѕрошлом адре;

    private void LateUpdate()
    {
        // ≈сли герой был удалЄн кнопкой Ђ”братьї Ч возвращаем зоне свободный цвет
        if (была«ан€та¬ѕрошлом адре && !«ан€та)
        {
            ќбновить÷вет(обычный÷вет);
        }
        была«ан€та¬ѕрошлом адре = «ан€та;
    }
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        »нициализироватьЋинию–адиуса();
    }

    private void Start()
    {
        if (MenedzherRazmesheniya.Instance != null)
            MenedzherRazmesheniya.Instance.«арегистрировать«ону(this);

        ќбновить÷вет(обычный÷вет);
        —крыть–адиусјтаки();
    }

    public void ”становитьѕодсветку(bool активна)
    {
        if («ан€та)
        {
            ќбновить÷вет(цвет«ан€той«оны);
            —крыть–адиусјтаки();
            return;
        }

        ќбновить÷вет(активна ? цветѕодсветки : обычный÷вет);

        if (!активна)
            —крыть–адиусјтаки();
    }

    public void ѕоказать–адиусјтаки(float радиус)
    {
        if («ан€та || лини€–адиуса == null || радиус <= 0f) return;

        лини€–адиуса.startColor = цвет–адиусајтаки;
        лини€–адиуса.endColor = цвет–адиусајтаки;
        лини€–адиуса.startWidth = толщинаЋинии;
        лини€–адиуса.endWidth = толщинаЋинии;
        лини€–адиуса.enabled = true;

        int количество“очек = лини€–адиуса.positionCount;
        for (int i = 0; i < количество“очек; i++)
        {
            float угол = i * Mathf.PI * 2f / количество“очек;
            float x = Mathf.Cos(угол) * радиус;
            float y = Mathf.Sin(угол) * радиус;
            лини€–адиуса.SetPosition(i, transform.position + new Vector3(x, y, -0.1f));
        }
    }

    public void —крыть–адиусјтаки()
    {
        if (лини€–адиуса != null)
            лини€–адиуса.enabled = false;
    }

    /// <summary>
    /// —тавит префаб геро€ в центр этой зоны.
    /// </summary>
    public bool ѕоставить√еро€(GameObject префаб√еро€)
    {
        if («ан€та || префаб√еро€ == null) return false;

        установленный√ерой = Instantiate(префаб√еро€, transform.position, Quaternion.identity);
        ќбновить÷вет(цвет«ан€той«оны);
        —крыть–адиусјтаки();
        return true;
    }

    private void »нициализироватьЋинию–адиуса()
    {
        лини€–адиуса = gameObject.GetComponent<LineRenderer>();
        if (лини€–адиуса == null)
            лини€–адиуса = gameObject.AddComponent<LineRenderer>();

        лини€–адиуса.useWorldSpace = true;
        лини€–адиуса.loop = true;
        лини€–адиуса.positionCount = 64;
        лини€–адиуса.material = new Material(Shader.Find("Sprites/Default"));
        лини€–адиуса.sortingOrder = 50;
        лини€–адиуса.enabled = false;
    }

    private void ќбновить÷вет(Color цвет)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = цвет;
    }
}
