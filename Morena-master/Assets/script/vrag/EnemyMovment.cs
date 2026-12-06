using System.Collections.Generic;
using UnityEngine;

public class EnemyMovment : MonoBehaviour
{
    [Header("Движение")]
    [Tooltip("Скорость в юнитах в секунду.")]
    public float скорость = 2f;

    [Tooltip("На каком расстоянии точка считается достигнутой.")]
    public float дистанцияДостиженияТочки = 0.05f;

    [Header("Вид")]
    [Tooltip("Отзеркаливать спрайт по направлению движения.")]
    public bool отражатьСпрайтПоНаправлению = true;

    [Tooltip("Спрайт нарисован «лицом вправо»?")]
    public bool спрайтСмотритВправо = true;

    [Header("Конец пути и урон базе")]
    [Tooltip("Сколько жизней/урона этот враг отнимет у башни, если дойдёт до конца.")]
    public int уронПоБашне = 1;

    [Tooltip("Уничтожить врага, дошедшего до последней точки.")]
    public bool уничтожатьВКонцеПути = true;

    [Header("Путь (заполняется автоматически)")]
    public Transform[] точкиПути;

    // Свойства для передачи маршрута призванным миньонам
    public Transform[] ТекущийПуть => точкиПути;
    public int ИндексТекущейТочки => currentIndex;

    private int currentIndex;
    private bool isFinished;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        точкиПути = CleanPath(точкиПути);
    }

    /// <summary>
    /// Настраивает путь врага (при спавне из волны или призыве боссом).
    /// </summary>
    public void Setup(Transform[] новыйПуть, int стартовыйИндексТочки = 0)
    {
        точкиПути = CleanPath(новыйПуть);
        currentIndex = Mathf.Clamp(стартовыйИндексТочки, 0, Mathf.Max(0, точкиПути.Length - 1));
        isFinished = false;
    }

    private void Update()
    {
        if (isFinished || точкиПути == null || точкиПути.Length == 0) return;

        Vector3 targetPosition = точкиПути[currentIndex].position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            скорость * Time.deltaTime
        );

        if (отражатьСпрайтПоНаправлению && spriteRenderer != null)
        {
            float dx = targetPosition.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.01f)
                spriteRenderer.flipX = dx > 0f ? !спрайтСмотритВправо : спрайтСмотритВправо;
        }

        if (Vector3.Distance(transform.position, targetPosition) <= Mathf.Max(0.01f, дистанцияДостиженияТочки))
        {
            currentIndex++;

            if (currentIndex >= точкиПути.Length)
                FinishPath();
        }
    }

    private void FinishPath()
    {
        isFinished = true;

        // Наносим урон защищаемой башне в конечной точке
        if (BashnyaBazy.Instance != null)
            BashnyaBazy.Instance.ПолучитьУрон(уронПоБашне);

        if (уничтожатьВКонцеПути)
            Destroy(gameObject);
    }

    private static Transform[] CleanPath(Transform[] source)
    {
        if (source == null || source.Length == 0)
            return new Transform[0];

        List<Transform> clean = new List<Transform>(source.Length);
        foreach (Transform point in source)
        {
            if (point != null) clean.Add(point);
        }

        return clean.ToArray();
    }

    private void OnDrawGizmosSelected()
    {
        if (точкиПути == null || точкиПути.Length == 0) return;

        Gizmos.color = Color.cyan;
        Vector3 previous = transform.position;

        foreach (Transform point in точкиПути)
        {
            if (point == null) continue;
            Gizmos.DrawLine(previous, point.position);
            Gizmos.DrawWireSphere(point.position, 0.15f);
            previous = point.position;
        }
    }
}
