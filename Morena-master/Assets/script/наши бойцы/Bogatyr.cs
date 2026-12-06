using UnityEngine;

public class Bogatyr : MonoBehaviour
{
    [Header("Характеристики Богатыря")]
    public float радиусМеча = 1.8f;
    public float перезарядка = 1.2f;
    public int урон = 35;
    public string тегВрага = "vrag";

    [Header("Визуал взмаха меча")]
    public Sprite спрайтКруга;
    public Color цветВзмаха = new Color(1f, 0.85f, 0.2f, 0.55f);

    private float таймерУдара;
    private SpriteRenderer мойРендер;
    private PokazRadiusaGeroya данныеГероя;
    private AnimatsiyaGeroya анимация;
    private static Sprite сгенерированныйКруг;

    private void Awake()
    {
        мойРендер = GetComponentInChildren<SpriteRenderer>();
        данныеГероя = GetComponent<PokazRadiusaGeroya>();
        анимация = GetComponent<AnimatsiyaGeroya>();
        if (данныеГероя != null)
            радиусМеча = данныеГероя.радиусАтаки;
    }

    private void Update()
    {
        if (данныеГероя != null && данныеГероя.заморожен) return;

        таймерУдара -= Time.deltaTime;
        if (Mathf.Approximately(Mathf.Max(0f, таймерУдара), 0f))
        {
            ВзмахМечом();
        }
    }

    private void ВзмахМечом()
    {
        Collider2D[] врагиРядом = Physics2D.OverlapCircleAll(transform.position, радиусМеча);
        bool ударилКогоТо = false;

        foreach (var коллайдер in врагиРядом)
        {
            if (коллайдер.CompareTag(тегВрага))
            {
                коллайдер.SendMessage("РазрешитьУронКощею", SendMessageOptions.DontRequireReceiver);
                коллайдер.SendMessage("TakeDamage", урон, SendMessageOptions.DontRequireReceiver);
                ударилКогоТо = true;
            }
        }

        if (ударилКогоТо)
        {
            таймерУдара = перезарядка;
            if (анимация != null)
            {
                Transform ближайший = null;
                float минимальнаяДистанция = float.MaxValue;
                foreach (var коллайдер in врагиРядом)
                {
                    if (коллайдер == null || !коллайдер.CompareTag(тегВрага)) continue;
                    float дистанция = Vector2.Distance(transform.position, коллайдер.transform.position);
                    if (дистанция < минимальнаяДистанция)
                    {
                        минимальнаяДистанция = дистанция;
                        ближайший = коллайдер.transform;
                    }
                }
                if (ближайший != null) анимация.ПовернутьК(ближайший.position);
                анимация.ЗапуститьАтаку();
            }
            ПоказатьКругУдара(transform.position, радиусМеча, цветВзмаха, 0.25f, мойРендер, спрайтКруга);
        }
    }

    public static void ПоказатьКругУдара(Vector3 центр, float радиус, Color цвет, float времяЖизни, SpriteRenderer эталонСлоя, Sprite картинка)
    {
        GameObject эффект = new GameObject("ЭффектУдара");
        эффект.transform.position = new Vector3(центр.x, центр.y, -2f);

        SpriteRenderer sr = эффект.AddComponent<SpriteRenderer>();

        if (картинка != null)
        {
            sr.sprite = картинка;
        }
        else
        {
            if (сгенерированныйКруг == null)
            {
                int размер = 128;
                Texture2D текстура = new Texture2D(размер, размер, TextureFormat.RGBA32, false);
                текстура.wrapMode = TextureWrapMode.Clamp;
                текстура.filterMode = FilterMode.Bilinear;
                float середина = размер * 0.5f;
                float максДист = середина - 2f;

                for (int y = 0; y != размер; y++)
                {
                    for (int x = 0; x != размер; x++)
                    {
                        float дист = Vector2.Distance(new Vector2(x, y), new Vector2(середина, середина)) / максДист;
                        float альфа = Mathf.Clamp01(1f - дист);
                        альфа = альфа * альфа * (3f - 2f * альфа); // мягкий край вместо жёсткого диска
                        текстура.SetPixel(x, y, new Color(1f, 1f, 1f, альфа));
                    }
                }
                текстура.Apply();
                сгенерированныйКруг = Sprite.Create(текстура, new Rect(0, 0, размер, размер), new Vector2(0.5f, 0.5f), размер);
            }
            sr.sprite = сгенерированныйКруг;
        }

        sr.color = цвет;

        if (эталонСлоя != null)
        {
            sr.sortingLayerID = эталонСлоя.sortingLayerID;
            sr.sortingOrder = эталонСлоя.sortingOrder + 20;
        }
        else
        {
            sr.sortingOrder = 100;
        }

        if (sr.sprite != null)
        {
            float размерСпрайта = sr.sprite.bounds.size.x;
            float нужныйДиаметр = радиус * 2f;
            float масштаб = !Mathf.Approximately(размерСпрайта, 0f) ? (нужныйДиаметр / размерСпрайта) : нужныйДиаметр;
            эффект.transform.localScale = Vector3.one * масштаб;
        }

        Destroy(эффект, времяЖизни);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, радиусМеча);
    }
}
