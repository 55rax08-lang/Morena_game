using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class PokazRadiusaGeroya : MonoBehaviour
{
    [Header("Ќастройки радиуса")]
    [Tooltip("ƒальность атаки этого геро€.")]
    public float радиусјтаки = 3f;

    [Header("¬изуал круга")]
    public Color цвет руга = new Color(0.2f, 0.8f, 1f, 0.85f);
    public float толщинаЋинии = 0.08f;

    [Header("Ќастройка кнопки Ђ”братьї")]
    [Tooltip("»м€ UI-кнопки в Canvas.")]
    public string им€ нопки”брать = "KnopkaUbrat";

    [Tooltip("—мещение кнопки на экране относительно геро€ (в пиксел€х).")]
    public Vector2 смещение нопки = new Vector2(0f, -65f);

    [Header("«аморозка")]
    [Tooltip("÷вет геро€, когда его заморозил враг.")]
    public Color цвет«аморозки = new Color(0.4f, 0.85f, 1f, 1f);

    [Tooltip("«аморожен ли сейчас этот герой (видно в инспекторе).")]
    public bool заморожен = false;

    // ќбщий список всех живых героев на карте (чтобы враг-морозильщик легко находил ближайшего)
    public static readonly List<PokazRadiusaGeroya> ¬се√ероиЌа арте = new List<PokazRadiusaGeroya>();

    private LineRenderer лини€–адиуса;
    private bool кругѕоказан;
    private SpriteRenderer spriteRenderer;
    private Color исходный÷вет;

    private static PokazRadiusaGeroya текущий¬ыбранный√ерой;
    private static Button обща€ нопка”брать;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
            исходный÷вет = spriteRenderer.color;

        —оздатьЋинию–адиуса();
    }

    private void OnEnable()
    {
        if (!¬се√ероиЌа арте.Contains(this))
            ¬се√ероиЌа арте.Add(this);
    }

    private void OnDisable()
    {
        ¬се√ероиЌа арте.Remove(this);
    }

    private void Start()
    {
        if (обща€ нопка”брать == null)
        {
            Button[] все нопки = Resources.FindObjectsOfTypeAll<Button>();
            foreach (var btn in все нопки)
            {
                if (btn.gameObject.name == им€ нопки”брать && btn.gameObject.scene.IsValid())
                {
                    обща€ нопка”брать = btn;
                    обща€ нопка”брать.gameObject.SetActive(false);
                    break;
                }
            }
        }
    }

    private void Update()
    {
        // ќбновл€ем позицию кнопки Ђ”братьї на экране
        if (кругѕоказан && обща€ нопка”брать != null && обща€ нопка”брать.gameObject.activeSelf)
        {
            Vector3 экранна€ѕозици€ = Camera.main.WorldToScreenPoint(transform.position);
            обща€ нопка”брать.transform.position = экранна€ѕозици€ + (Vector3)смещение нопки;
        }

        // ЌадЄжна€ проверка клика левой кнопкой мыши (работает даже поверх других триггеров)
        if (Input.GetMouseButtonDown(0))
        {
            // »гнорируем клики по UI (карточкам, кнопке Ђ”братьї и т.д.)
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Vector3 screenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Mathf.Abs(Camera.main.transform.position.z));
            Vector2 точкаћыши = Camera.main.ScreenToWorldPoint(screenPoint);

            Collider2D[] попадани€ = Physics2D.OverlapPointAll(точкаћыши);
            PokazRadiusaGeroya нажатый√ерой = null;

            foreach (var коллайдер in попадани€)
            {
                PokazRadiusaGeroya герой = коллайдер.GetComponentInParent<PokazRadiusaGeroya>();
                if (герой != null)
                {
                    нажатый√ерой = герой;
                    break;
                }
            }

            if (нажатый√ерой == this)
            {
                //  ликнули именно по этому герою
                if (кругѕоказан)
                {
                    —крыть¬ыделение();
                }
                else
                {
                    if (текущий¬ыбранный√ерой != null && текущий¬ыбранный√ерой != this)
                        текущий¬ыбранный√ерой.—крыть¬ыделение();

                    ѕоказать¬ыделение();
                }
            }
            else if (нажатый√ерой == null && кругѕоказан)
            {
                //  ликнули в пустое место Ч закрываем выделение
                —крыть¬ыделение();
            }
        }
    }

    /// <summary>
    /// Ќамертво замораживает геро€: отключает все его скрипты атаки/поведени€ и красит в лед€ной цвет.
    /// –азморозить нельз€ Ч игрок должен удалить его кнопкой Ђ”братьї.
    /// </summary>
    public void «аморозитьЌавсегда()
    {
        if (заморожен) return;
        заморожен = true;

        //  расим геро€ в цвет льда
        if (spriteRenderer != null)
            spriteRenderer.color = цвет«аморозки;

        // ќтключаем все остальные скрипты на герое (стрельбу, поворот, поиск врагов и т.д.),
        // оставл€€ включЄнным только этот скрипт, чтобы игрок мог нажать на него и убрать
        MonoBehaviour[] все—крипты = GetComponentsInChildren<MonoBehaviour>();
        foreach (var скрипт in все—крипты)
        {
            if (скрипт != this)
                скрипт.enabled = false;
        }

        // ≈сли этот герой пр€мо сейчас был выделен Ч обновим вид
        if (кругѕоказан)
            ѕоказать¬ыделение();
    }

    public void ѕоказать¬ыделение()
    {
        if (лини€–адиуса == null) return;

        // ≈сли герой заморожен Ч круг радиуса не рисуем (или можно рисовать серым), показываем только кнопку Ђ”братьї
        if (!заморожен && радиусјтаки > 0f)
        {
            лини€–адиуса.startColor = цвет руга;
            лини€–адиуса.endColor = цвет руга;
            лини€–адиуса.startWidth = толщинаЋинии;
            лини€–адиуса.endWidth = толщинаЋинии;
            лини€–адиуса.enabled = true;

            int сегменты = лини€–адиуса.positionCount;
            for (int i = 0; i < сегменты; i++)
            {
                float угол = i * Mathf.PI * 2f / сегменты;
                float x = Mathf.Cos(угол) * радиусјтаки;
                float y = Mathf.Sin(угол) * радиусјтаки;
                лини€–адиуса.SetPosition(i, transform.position + new Vector3(x, y, -0.1f));
            }
        }
        else
        {
            лини€–адиуса.enabled = false;
        }

        if (обща€ нопка”брать != null)
        {
            обща€ нопка”брать.onClick.RemoveAllListeners();
            обща€ нопка”брать.onClick.AddListener(”братьЁтого√еро€);

            Vector3 экранна€ѕозици€ = Camera.main.WorldToScreenPoint(transform.position);
            обща€ нопка”брать.transform.position = экранна€ѕозици€ + (Vector3)смещение нопки;
            обща€ нопка”брать.gameObject.SetActive(true);
        }

        кругѕоказан = true;
        текущий¬ыбранный√ерой = this;
    }

    public void —крыть¬ыделение()
    {
        if (лини€–адиуса != null)
            лини€–адиуса.enabled = false;

        if (обща€ нопка”брать != null && текущий¬ыбранный√ерой == this)
            обща€ нопка”брать.gameObject.SetActive(false);

        кругѕоказан = false;
        if (текущий¬ыбранный√ерой == this)
            текущий¬ыбранный√ерой = null;
    }

    public void ”братьЁтого√еро€()
    {
        —крыть¬ыделение();

        if (MenedzherRazmesheniya.Instance != null)
            MenedzherRazmesheniya.Instance.ќсвободитьћесто√еро€();

        Destroy(gameObject);
    }

    private void —оздатьЋинию–адиуса()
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

    private void OnDestroy()
    {
        ¬се√ероиЌа арте.Remove(this);

        if (текущий¬ыбранный√ерой == this)
        {
            if (обща€ нопка”брать != null)
                обща€ нопка”брать.gameObject.SetActive(false);

            текущий¬ыбранный√ерой = null;
        }
    }
}
