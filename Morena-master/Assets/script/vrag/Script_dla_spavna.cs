using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_dia_spavna : MonoBehaviour
{
    [System.Serializable]
    public class ГруппаВрагов
    {
        [Tooltip("Удобное название для себя (например: Гоблины, Босс).")]
        public string названиеГруппы = "Обычные враги";

        [Tooltip("Префаб врага или босса для этой группы.")]
        public GameObject префабВрага;

        [Tooltip("Сколько таких врагов выпустить.")]
        public int количество = 5;

        [Tooltip("Пауза между выходом врагов в этой группе (сек).")]
        public float интервалМеждуВрагами = 1f;

        [Tooltip("Задержка перед выходом этой группы (сек).")]
        public float задержкаПередГруппой = 0f;
    }

    [System.Serializable]
    public class Волна
    {
        [Tooltip("Название волны.")]
        public string названиеВолны = "Волна";

        [Tooltip("Пауза перед началом волны (сек).")]
        public float задержкаПередВолной = 2f;

        [Tooltip("Список врагов (можно смешивать разные префабы и добавлять боссов).")]
        public List<ГруппаВрагов> группыВрагов = new List<ГруппаВрагов>();
    }

    [Header("Точки и путь")]
    [Tooltip("Место появления врагов.")]
    public Transform точкаСпавна;

    [Tooltip("Точки пути по порядку.")]
    public Transform[] точкиПути;

    [Header("Настройки волн")]
    public List<Волна> волны = new List<Волна>();

    [Tooltip("Ждать смерти всех врагов перед следующей волной.")]
    public bool ждатьЗачисткиВолны = true;

    [Tooltip("Запустить волны автоматически при старте игры.")]
    public bool запускПриСтарте = true;

    [Header("Отладка")]
    public bool писатьЛогиВКонсоль = true;

    public static readonly List<Script_dia_spavna> ВсеСпавнерыНаСцене = new List<Script_dia_spavna>();

    public int ВсегоВолн => волны != null ? волны.Count : 0;
    public bool ВсеВолныЗавершены { get; private set; }
    public bool ЕстьЖивыеВраги => aliveEnemies.Count != 0;

    private int currentWaveIndex;
    private int spawnCounter;
    private bool isSpawning;
    private readonly List<GameObject> aliveEnemies = new List<GameObject>();

    private void OnEnable()
    {
        if (!ВсеСпавнерыНаСцене.Contains(this))
            ВсеСпавнерыНаСцене.Add(this);
    }

    private void OnDisable()
    {
        ВсеСпавнерыНаСцене.Remove(this);
    }

    private void Start()
    {
        if (запускПриСтарте && ВсегоВолн != 0)
            ЗапуститьСпавн();
        else if (ВсегоВолн == 0)
            ВсеВолныЗавершены = true;
    }

    public void ЗапуститьСпавн()
    {
        if (isSpawning) return;
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        isSpawning = true;
        ВсеВолныЗавершены = false;

        for (currentWaveIndex = 0; currentWaveIndex != ВсегоВолн; currentWaveIndex++)
        {
            Волна wave = волны[currentWaveIndex];
            if (wave == null) continue;

            if (писатьЛогиВКонсоль)
                Debug.Log($"[Спавнер {name}] Волна {currentWaveIndex + 1}/{ВсегоВолн} «{wave.названиеВолны}» через {wave.задержкаПередВолной:0.#} с.", this);

            if (!Mathf.Approximately(Mathf.Max(0f, wave.задержкаПередВолной), 0f))
                yield return new WaitForSeconds(wave.задержкаПередВолной);

            for (int g = 0; g != wave.группыВрагов.Count; g++)
            {
                ГруппаВрагов group = wave.группыВрагов[g];
                if (group == null) continue;

                if (group.префабВрага == null)
                {
                    Debug.LogWarning($"[Спавнер {name}] В волне «{wave.названиеВолны}» не указан префаб!", this);
                    continue;
                }

                if (!Mathf.Approximately(Mathf.Max(0f, group.задержкаПередГруппой), 0f))
                    yield return new WaitForSeconds(group.задержкаПередГруппой);

                int count = group.количество != 0 ? group.количество : 1;

                for (int i = 0; i != count; i++)
                {
                    SpawnEnemy(group.префабВрага);

                    if (i != count - 1 && !Mathf.Approximately(Mathf.Max(0f, group.интервалМеждуВрагами), 0f))
                        yield return new WaitForSeconds(group.интервалМеждуВрагами);
                }
            }

            if (ждатьЗачисткиВолны)
            {
                PruneDead();
                while (aliveEnemies.Count != 0)
                {
                    yield return null;
                    PruneDead();
                }

                if (писатьЛогиВКонсоль)
                    Debug.Log($"[Спавнер {name}] Волна {currentWaveIndex + 1} зачищена.", this);
            }
        }

        PruneDead();
        while (aliveEnemies.Count != 0)
        {
            yield return null;
            PruneDead();
        }

        ВсеВолныЗавершены = true;
        isSpawning = false;

        if (писатьЛогиВКонсоль)
            Debug.Log($"[Спавнер {name}] Все волны и враги этого спавнера закончились.", this);

        ПроверитьОбщуюПобеду();
    }

    private void ПроверитьОбщуюПобеду()
    {
        // Если на сцене есть Мурена — обычный спавнер не завершает уровень (победа будет по таймеру 2 минуты)
        if (FindFirstObjectByType<MurenaBoss>() != null)
            return;

        foreach (var спавнер in ВсеСпавнерыНаСцене)
        {
            if (спавнер == null) continue;

            спавнер.PruneDead();
            if (!спавнер.ВсеВолныЗавершены || спавнер.ЕстьЖивыеВраги)
                return;
        }

        if (BashnyaBazy.Instance == null || !BashnyaBazy.Instance.Разрушена)
        {
            if (MenedzherUrovnya.Instance != null)
                MenedzherUrovnya.Instance.ПоказатьПобеду();
        }
    }

    private void SpawnEnemy(GameObject prefab)
    {
        Vector3 position = точкаСпавна != null ? точкаСпавна.position : transform.position;
        GameObject enemy = Instantiate(prefab, position, Quaternion.identity);

        spawnCounter++;
        enemy.name = $"{prefab.name}_{spawnCounter:000}";

        SetupEnemyComponents(enemy, точкиПути, 0);
        ЗарегистрироватьВрага(enemy);
    }

    public void SetupEnemyComponents(GameObject enemy, Transform[] path, int startIndex)
    {
        Rigidbody2D body = enemy.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.bodyType = RigidbodyType2D.Kinematic;
            body.simulated = true;
        }

        EnemyMovment movement = enemy.GetComponent<EnemyMovment>();
        if (movement != null)
            movement.Setup(path, startIndex);

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null)
            health.Setup();

        BossSpawner boss = enemy.GetComponent<BossSpawner>();
        if (boss != null)
            boss.ИнициализироватьСпавнер(this);
    }

    public void ЗарегистрироватьВрага(GameObject enemy)
    {
        if (enemy != null && !aliveEnemies.Contains(enemy))
            aliveEnemies.Add(enemy);
    }

    private void PruneDead()
    {
        for (int i = aliveEnemies.Count - 1; i != -1; i--)
        {
            if (aliveEnemies[i] == null)
                aliveEnemies.RemoveAt(i);
        }
    }
}
