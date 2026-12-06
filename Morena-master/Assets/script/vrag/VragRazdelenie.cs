using UnityEngine;

public class VragRazdelenie : MonoBehaviour
{
    [Header("Настройки разделения")]
    [Tooltip("Префаб маленького врага, на которого распадается большой.")]
    public GameObject префабМаленькогоВрага;

    [Tooltip("Сколько маленьких врагов появится после смерти.")]
    public int количествоЧастей = 3;

    [Tooltip("Разброс появления вокруг места смерти, чтобы мелкие не слипались.")]
    public float радиусРазброса = 0.45f;

    private EnemyHealth здоровье;
    private EnemyMovment движение;
    private Script_dia_spavna главныйСпавнер;

    private void Awake()
    {
        здоровье = GetComponent<EnemyHealth>();
        движение = GetComponent<EnemyMovment>();
    }

    private void Start()
    {
        главныйСпавнер = FindFirstObjectByType<Script_dia_spavna>();
    }

    // Срабатывает автоматически перед удалением объекта (Destroy)
    private void OnDestroy()
    {
        // Если игра закрывается или уровень перезагружается — не спавним никого
        if (!gameObject.scene.isLoaded) return;

        // Разделяемся ТОЛЬКО если врага убили герои (текущееЗдоровье стало 0 или меньше),
        // а не если он сам дошёл до башни в конце пути!
        if (здоровье != null && здоровье.IsDead && префабМаленькогоВрага != null)
        {
            РазделитьсяНаМелких();
        }
    }

    private void РазделитьсяНаМелких()
    {
        Transform[] путь = движение != null ? движение.ТекущийПуть : null;
        int индексТочки = движение != null ? движение.ИндексТекущейТочки : 0;

        for (int i = 0; i != количествоЧастей; i++)
        {
            Vector2 случайноеСмещение = Random.insideUnitCircle * радиусРазброса;
            Vector3 позицияПоявления = transform.position + new Vector3(случайноеСмещение.x, случайноеСмещение.y, 0f);

            GameObject мелкий = Instantiate(префабМаленькогоВрага, позицияПоявления, Quaternion.identity);
            мелкий.name = $"{префабМаленькогоВрага.name}_Часть";

            if (главныйСпавнер != null)
            {
                главныйСпавнер.SetupEnemyComponents(мелкий, путь, индексТочки);
                главныйСпавнер.ЗарегистрироватьВрага(мелкий);
            }
            else
            {
                EnemyMovment мелкийДвиж = мелкий.GetComponent<EnemyMovment>();
                if (мелкийДвиж != null) мелкийДвиж.Setup(путь, индексТочки);

                EnemyHealth мелкийХп = мелкий.GetComponent<EnemyHealth>();
                if (мелкийХп != null) мелкийХп.Setup();
            }
        }
    }
}
