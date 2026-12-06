using System.Collections;
using System.Reflection;
using UnityEngine;

public class GeroyBayan : MonoBehaviour
{
    [Header("Настройки ауры Барда (Баяна)")]
    [Tooltip("Радиус песни (берётся из PokazRadiusaGeroya, если он есть).")]
    public float радиусПесни = 3.5f;

    [Tooltip("Множитель перезарядки (0.7 = герои атакуют на 30% быстрее).")]
    [UnityEngine.Range(0.3f, 0.95f)]
    public float множительПерезарядки = 0.7f;

    [Tooltip("Множитель урона (1.25 = +25% к урону союзников в радиусе).")]
    [UnityEngine.Range(1.0f, 2.5f)]
    public float множительУрона = 1.25f;

    [Header("Визуал постоянной ауры")]
    public Color цветАуры = new Color(0.3f, 1f, 0.5f, 0.18f);

    private PokazRadiusaGeroya данныеГероя;
    private SpriteRenderer мойРендер;
    private GameObject визуалАуры;

    private static GeroyBayan[] ВсеБарды = new GeroyBayan[32];
    private static int количествоБардов = 0;

    private class КэшГероя
    {
        public PokazRadiusaGeroya герой;
        public bool сейчасУсилен;
        public float активныйКоэфПерезарядки = 1f;
        public float активныйКоэфУрона = 1f;

        public ПолеFloat[] поляПерезарядки;
        public ПолеFloat[] поляСкорострельности;
        public ПолеFloat[] поляУронаFloat;
        public ПолеInt[] поляУронаInt;
    }

    private struct ПолеFloat
    {
        public MonoBehaviour скрипт;
        public FieldInfo поле;
        public float база;
    }

    private struct ПолеInt
    {
        public MonoBehaviour скрипт;
        public FieldInfo поле;
        public int база;
    }

    private static КэшГероя[] КэшВсехГероев = new КэшГероя[64];
    private static int количествоВКэше = 0;

    private static readonly string[] ИменаПерезарядки =
    {
        "перезарядка", "задержка", "интервал", "cooldown", "firecooldown", "attackcooldown", "interval", "delay", "reloadtime"
    };

    private static readonly string[] ИменаСкорострельности =
    {
        "скорострельность", "скоростьатаки", "firerate", "attackspeed", "attackspersecond"
    };

    private static readonly string[] ИменаУрона =
    {
        "урон", "damage", "dmg", "силаудара"
    };

    private static Sprite сгенерированныйКругАуры;

    private void Awake()
    {
        данныеГероя = GetComponent(typeof(PokazRadiusaGeroya)) as PokazRadiusaGeroya;
        мойРендер = GetComponentInChildren(typeof(SpriteRenderer)) as SpriteRenderer;
        if (данныеГероя != null)
            радиусПесни = данныеГероя.радиусАтаки;

        СоздатьПостояннуюАуру();
    }

    private void OnEnable()
    {
        for (int i = 0; i != количествоБардов; i++)
        {
            if (ВсеБарды[i] == this) return;
        }

        if (количествоБардов != ВсеБарды.Length)
        {
            ВсеБарды[количествоБардов] = this;
            количествоБардов++;
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i != количествоБардов; i++)
        {
            if (ВсеБарды[i] == this)
            {
                ВсеБарды[i] = ВсеБарды[количествоБардов - 1];
                ВсеБарды[количествоБардов - 1] = null;
                количествоБардов--;
                break;
            }
        }
        ОбновитьБаффыДляВсехГероев();
    }

    private void Update()
    {
        bool бардАктивен = (данныеГероя == null || !данныеГероя.заморожен);

        if (визуалАуры != null && визуалАуры.activeSelf != бардАктивен)
            визуалАуры.SetActive(бардАктивен);

        if (количествоБардов != 0 && ВсеБарды[0] == this)
        {
            ОбновитьБаффыДляВсехГероев();
        }
    }

    private static void ОбновитьБаффыДляВсехГероев()
    {
        var всеГерои = PokazRadiusaGeroya.ВсеГероиНаКарте;

        for (int i = 0; i != всеГерои.Count; i++)
        {
            PokazRadiusaGeroya герой = всеГерои[i];
            if (герой == null) continue;

            if (герой.GetComponent(typeof(GeroyBayan)) != null) continue;

            float лучшийКоэфПерезарядки = 1f;
            float лучшийКоэфУрона = 1f;
            bool попалПодПесню = false;

            if (!герой.заморожен)
            {
                for (int b = 0; b != количествоБардов; b++)
                {
                    GeroyBayan бард = ВсеБарды[b];
                    if (бард == null) continue;
                    if (бард.данныеГероя != null && бард.данныеГероя.заморожен) continue;

                    float дист = Vector2.Distance(бард.transform.position, герой.transform.position);
                    if (Mathf.Approximately(Mathf.Min(дист, бард.радиусПесни), дист))
                    {
                        попалПодПесню = true;
                        лучшийКоэфПерезарядки = Mathf.Min(лучшийКоэфПерезарядки, бард.множительПерезарядки);
                        лучшийКоэфУрона = Mathf.Max(лучшийКоэфУрона, бард.множительУрона);
                    }
                }
            }

            ПрименитьКГерою(герой, попалПодПесню, лучшийКоэфПерезарядки, лучшийКоэфУрона);
        }
    }

    private static void ПрименитьКГерою(PokazRadiusaGeroya герой, bool включить, float коэфПерезарядки, float коэфУрона)
    {
        КэшГероя кэш = НайтиИлиСоздатьКэш(герой);
        if (кэш == null) return;

        if (кэш.сейчасУсилен == включить &&
            Mathf.Approximately(кэш.активныйКоэфПерезарядки, коэфПерезарядки) &&
            Mathf.Approximately(кэш.активныйКоэфУрона, коэфУрона))
        {
            return;
        }

        кэш.сейчасУсилен = включить;
        кэш.активныйКоэфПерезарядки = включить ? коэфПерезарядки : 1f;
        кэш.активныйКоэфУрона = включить ? коэфУрона : 1f;

        float множительЧастоты = !Mathf.Approximately(кэш.активныйКоэфПерезарядки, 0f)
            ? (1f / кэш.активныйКоэфПерезарядки)
            : 1f;

        for (int i = 0; i != кэш.поляПерезарядки.Length; i++)
        {
            var запись = кэш.поляПерезарядки[i];
            if (запись.скрипт != null)
                запись.поле.SetValue(запись.скрипт, запись.база * кэш.активныйКоэфПерезарядки);
        }

        for (int i = 0; i != кэш.поляСкорострельности.Length; i++)
        {
            var запись = кэш.поляСкорострельности[i];
            if (запись.скрипт != null)
                запись.поле.SetValue(запись.скрипт, запись.база * множительЧастоты);
        }

        for (int i = 0; i != кэш.поляУронаFloat.Length; i++)
        {
            var запись = кэш.поляУронаFloat[i];
            if (запись.скрипт != null)
                запись.поле.SetValue(запись.скрипт, запись.база * кэш.активныйКоэфУрона);
        }

        for (int i = 0; i != кэш.поляУронаInt.Length; i++)
        {
            var запись = кэш.поляУронаInt[i];
            if (запись.скрипт != null)
                запись.поле.SetValue(запись.скрипт, Mathf.RoundToInt(запись.база * кэш.активныйКоэфУрона));
        }
    }

    private static КэшГероя НайтиИлиСоздатьКэш(PokazRadiusaGeroya герой)
    {
        for (int i = 0; i != количествоВКэше; i++)
        {
            if (КэшВсехГероев[i] != null && КэшВсехГероев[i].герой == герой)
                return КэшВсехГероев[i];
        }

        КэшГероя новыйКэш = СобратьКэшГероя(герой);
        if (количествоВКэше != КэшВсехГероев.Length)
        {
            КэшВсехГероев[количествоВКэше] = новыйКэш;
            количествоВКэше++;
        }
        return новыйКэш;
    }

    private static КэшГероя СобратьКэшГероя(PokazRadiusaGeroya герой)
    {
        КэшГероя кэш = new КэшГероя();
        кэш.герой = герой;

        ArrayList списокПерезарядки = new ArrayList();
        ArrayList списокСкорострельности = new ArrayList();
        ArrayList списокУронаFloat = new ArrayList();
        ArrayList списокУронаInt = new ArrayList();

        MonoBehaviour[] скрипты = герой.GetComponentsInChildren<MonoBehaviour>();

        for (int s = 0; s != скрипты.Length; s++)
        {
            MonoBehaviour скрипт = скрипты[s];
            if (скрипт == null || скрипт is PokazRadiusaGeroya || скрипт is GeroyBayan) continue;

            FieldInfo[] поля = скрипт.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            for (int f = 0; f != поля.Length; f++)
            {
                FieldInfo поле = поля[f];
                string имяНижний = поле.Name.ToLower();

                if (поле.FieldType == typeof(float))
                {
                    float значение = (float)поле.GetValue(скрипт);
                    if (СовпадаетСписку(имяНижний, ИменаПерезарядки))
                        списокПерезарядки.Add(new ПолеFloat { скрипт = скрипт, поле = поле, база = значение });
                    else if (СовпадаетСписку(имяНижний, ИменаСкорострельности))
                        списокСкорострельности.Add(new ПолеFloat { скрипт = скрипт, поле = поле, база = значение });
                    else if (СовпадаетСписку(имяНижний, ИменаУрона))
                        списокУронаFloat.Add(new ПолеFloat { скрипт = скрипт, поле = поле, база = значение });
                }
                else if (поле.FieldType == typeof(int))
                {
                    int значение = (int)поле.GetValue(скрипт);
                    if (СовпадаетСписку(имяНижний, ИменаУрона))
                        списокУронаInt.Add(new ПолеInt { скрипт = скрипт, поле = поле, база = значение });
                }
            }
        }

        кэш.поляПерезарядки = (ПолеFloat[])списокПерезарядки.ToArray(typeof(ПолеFloat));
        кэш.поляСкорострельности = (ПолеFloat[])списокСкорострельности.ToArray(typeof(ПолеFloat));
        кэш.поляУронаFloat = (ПолеFloat[])списокУронаFloat.ToArray(typeof(ПолеFloat));
        кэш.поляУронаInt = (ПолеInt[])списокУронаInt.ToArray(typeof(ПолеInt));

        return кэш;
    }

    private static bool СовпадаетСписку(string имяПоля, string[] список)
    {
        for (int i = 0; i != список.Length; i++)
        {
            if (имяПоля.Contains(список[i]))
                return true;
        }
        return false;
    }

private void СоздатьПостояннуюАуру()
    {
        if (сгенерированныйКругАуры == null)
        {
            int размер = 128;
            Texture2D tex = new Texture2D(размер, размер, TextureFormat.RGBA32, false);
            float середина = размер * 0.5f;
            float максДист = середина - 2f;
            for (int y = 0; y != размер; y++)
            {
                for (int x = 0; x != размер; x++)
                {
                    float дист = Vector2.Distance(new Vector2(x, y), new Vector2(середина, середина));
                    float альфа = Mathf.Approximately(Mathf.Min(дист, максДист), дист) ? 1f : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, альфа));
                }
            }
            tex.Apply();
            сгенерированныйКругАуры = Sprite.Create(tex, new Rect(0, 0, размер, размер), new Vector2(0.5f, 0.5f), размер);
        }
        визуалАуры = new GameObject("AuraBarda");
        визуалАуры.transform.SetParent(transform);
        визуалАуры.transform.localPosition = new Vector3(0f, 0f, 0.1f);
        Vector3 s = transform.lossyScale;
        float диаметр = радиусПесни * 2f;
        визуалАуры.transform.localScale = new Vector3(
        !Mathf.Approximately(s.x, 0f) ? диаметр / s.x : диаметр,
        !Mathf.Approximately(s.y, 0f) ? диаметр / s.y : диаметр,
        1f
        );
        SpriteRenderer sr = визуалАуры.AddComponent(typeof(SpriteRenderer)) as SpriteRenderer;
        sr.sprite = сгенерированныйКругАуры;
        sr.color = цветАуры;
        if (мойРендер != null)
        {
            sr.sortingLayerID = мойРендер.sortingLayerID;
            sr.sortingOrder = мойРендер.sortingOrder - 1;
        }
        else
        {
            sr.sortingOrder = 15;
        }
    }
    private void OnDestroy()
    {
        for (int i = количествоВКэше - 1; i != -1; i--)
        {
            if (КэшВсехГероев[i] == null || КэшВсехГероев[i].герой == null)
            {
                КэшВсехГероев[i] = КэшВсехГероев[количествоВКэше - 1];
                КэшВсехГероев[количествоВКэше - 1] = null;
                количествоВКэше--;
            }
        }
    }
}