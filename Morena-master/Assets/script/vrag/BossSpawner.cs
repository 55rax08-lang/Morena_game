using System.Collections;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    [Header("Настройки призыва")]
    [Tooltip("Список префабов, которых может призывать босс (выбирается случайный).")]
    public GameObject[] префабыМиньонов;

    [Tooltip("Раз в сколько секунд босс призывает подмогу.")]
    public float перезарядкаПризыва = 5f;

    [Tooltip("Сколько врагов появляется за один призыв.")]
    public int количествоЗаРаз = 2;

    [Tooltip("Пауза между появлением миньонов в одной пачке (сек).")]
    public float задержкаМеждуМиньонами = 0.3f;

    [Tooltip("Небольшой разброс позиции при появлении, чтобы мобы не слипались в одну точку.")]
    public float радиусРазброса = 0.4f;

    private EnemyMovment bossMovement;
    private EnemyHealth bossHealth;
    private Script_dia_spavna mainSpawner;

    private void Awake()
    {
        bossMovement = GetComponent<EnemyMovment>();
        bossHealth = GetComponent<EnemyHealth>();
    }

    public void ИнициализироватьСпавнер(Script_dia_spavna spawner)
    {
        mainSpawner = spawner;
    }

    private void Start()
    {
        // На случай, если босса поставили на сцену вручную без спавнера
        if (mainSpawner == null)
            mainSpawner = FindFirstObjectByType<Script_dia_spavna>();

        StartCoroutine(SummonRoutine());
    }

    private IEnumerator SummonRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(перезарядкаПризыва);

            // Если босс мёртв — прекращаем призыв
            if (bossHealth != null && bossHealth.IsDead) yield break;
            if (префабыМиньонов == null || префабыМиньонов.Length == 0) continue;

            for (int i = 0; i < количествоЗаРаз; i++)
            {
                SummonOneMinion();

                if (i < количествоЗаРаз - 1 && задержкаМеждуМиньонами > 0f)
                    yield return new WaitForSeconds(задержкаМеждуМиньонами);
            }
        }
    }

    private void SummonOneMinion()
    {
        // Выбираем случайный префаб из списка босса
        GameObject prefab = префабыМиньонов[Random.Range(0, префабыМиньонов.Length)];
        if (prefab == null) return;

        // Считаем позицию вокруг босса
        Vector2 randomOffset = Random.insideUnitCircle * радиусРазброса;
        Vector3 spawnPos = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

        // Создаём миньона в корне сцены (без контейнеров)
        GameObject minion = Instantiate(prefab, spawnPos, Quaternion.identity);
        minion.name = $"{prefab.name}_Призванный";

        // Передаём миньону текущий путь босса и точку, к которой босс сейчас идёт
        Transform[] path = bossMovement != null ? bossMovement.ТекущийПуть : null;
        int currentPointIndex = bossMovement != null ? bossMovement.ИндексТекущейТочки : 0;

        if (mainSpawner != null)
        {
            mainSpawner.SetupEnemyComponents(minion, path, currentPointIndex);
            mainSpawner.ЗарегистрироватьВрага(minion);
        }
        else
        {
            EnemyMovment minionMove = minion.GetComponent<EnemyMovment>();
            if (minionMove != null) minionMove.Setup(path, currentPointIndex);

            EnemyHealth minionHealth = minion.GetComponent<EnemyHealth>();
            if (minionHealth != null) minionHealth.Setup();
        }
    }
}
