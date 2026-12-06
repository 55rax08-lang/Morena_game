using UnityEngine;

public class PoloskaZdorovyaVraga : MonoBehaviour
{
    [Header("Настройки полоски")]
    [Tooltip("Высота полоски над центром врага.")]
    public float смещениеПоВысоте = 0.65f;

    [Tooltip("Ширина полоски в юнитах.")]
    public float ширина = 0.9f;

    [Tooltip("Высота (толщина) полоски в юнитах.")]
    public float высота = 0.14f;

    [Tooltip("Прятать полоску, пока у врага 100% здоровья.")]
    public bool скрыватьПриПолномХП = true;

    [Header("Цвета")]
    public Color цветФона = new Color(0.1f, 0.1f, 0.1f, 0.8f);
    public Color цветЗдоровья = new Color(0.9f, 0.15f, 0.15f, 1f);

    private EnemyHealth здоровьеВрага;
    private GameObject контейнерПолоски;
    private Transform полоскаЗаполнения;
    private SpriteRenderer этоРендер;
    private SpriteRenderer фонРендер;
    private SpriteRenderer заполнениеРендер;
    private static Sprite белыйПиксель;

    private void Awake()
    {
        здоровьеВрага = GetComponent<EnemyHealth>();
        СоздатьПолоску();
    }

    private void LateUpdate()
    {
        if (здоровьеВрага == null || контейнерПолоски == null) return;

        // Полоска всегда рисуется поверх своего врага (врагов сортируем по высоте)
        if (этоРендер != null)
        {
            int порядокПолоски = этоРендер.sortingOrder + 10;
            if (фонРендер != null) фонРендер.sortingOrder = порядокПолоски;
            if (заполнениеРендер != null) заполнениеРендер.sortingOrder = порядокПолоски + 1;
        }

        // Считаем процент оставшегося здоровья (от 0 до 1)
        float процент = здоровьеВрага.HealthPercent;

        // Показываем полоску только если враг ранен (или всегда, если галочка снята)
        bool должнаБытьВидна = !скрыватьПриПолномХП || !Mathf.Approximately(процент, 1f);
        if (контейнерПолоски.activeSelf != должнаБытьВидна)
            контейнерПолоски.SetActive(должнаБытьВидна);

        if (должнаБытьВидна)
        {
            полоскаЗаполнения.localScale = new Vector3(процент, 1f, 1f);
        }
    }

    private void СоздатьПолоску()
    {
        if (белыйПиксель == null)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            белыйПиксель = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
        }

        // 1. Главный контейнер полоски над головой
        контейнерПолоски = new GameObject("PoloskaHP");
        контейнерПолоски.transform.SetParent(transform);

        // Компенсируем масштаб самого врага, чтобы полоска всегда была ровного размера
        Vector3 s = transform.lossyScale;
        контейнерПолоски.transform.localScale = new Vector3(
            s.x != 0f ? 1f / s.x : 1f,
            s.y != 0f ? 1f / s.y : 1f,
            1f
        );
        контейнерПолоски.transform.localPosition = new Vector3(-ширина * 0.5f, смещениеПоВысоте, -0.2f);

        // Определяем слой отрисовки (поверх врага и дороги)
        этоРендер = GetComponentInChildren<SpriteRenderer>();
        int слойID = этоРендер != null ? этоРендер.sortingLayerID : 0;
        int порядок = этоРендер != null ? этоРендер.sortingOrder + 10 : 40;

        // 2. Тёмный фон полоски
        GameObject фонObj = new GameObject("Fon");
        фонObj.transform.SetParent(контейнерПолоски.transform, false);
        фонObj.transform.localScale = new Vector3(ширина, высота, 1f);
        SpriteRenderer srФон = фонObj.AddComponent<SpriteRenderer>();
        фонРендер = srФон;
        srФон.sprite = белыйПиксель;
        srФон.color = цветФона;
        srФон.sortingLayerID = слойID;
        srФон.sortingOrder = порядок;

        // 3. Красная заполняющая полоска (растёт слева направо)
        GameObject заполнениеObj = new GameObject("Zapolnenie");
        заполнениеObj.transform.SetParent(контейнерПолоски.transform, false);
        заполнениеObj.transform.localScale = new Vector3(ширина, высота, 1f);

        // Делаем обёртку для масштабирования по оси X
        GameObject пивот = new GameObject("Pivot");
        пивот.transform.SetParent(контейнерПолоски.transform, false);
        заполнениеObj.transform.SetParent(пивот.transform, false);
        полоскаЗаполнения = пивот.transform;

        SpriteRenderer srЗаполнение = заполнениеObj.AddComponent<SpriteRenderer>();
        заполнениеРендер = srЗаполнение;
        srЗаполнение.sprite = белыйПиксель;
        srЗаполнение.color = цветЗдоровья;
        srЗаполнение.sortingLayerID = слойID;
        srЗаполнение.sortingOrder = порядок + 1;
    }
}
