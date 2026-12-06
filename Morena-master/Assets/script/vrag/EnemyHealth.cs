
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Здоровье")]
    [Tooltip("Максимальное здоровье врага (настраивается в префабе).")]
    public float максимальноеЗдоровье = 100f;

    [Tooltip("Текущее здоровье. Видно в инспекторе во время игры.")]
    public float текущееЗдоровье;

    [HideInInspector]
    public bool неУмиратьПриНуле = false;

    [Header("Награда")]
    [Tooltip("Сколько золота/монет получит игрок за убийство этого врага или босса.")]
    public int наградаЗаУбийство = 10;

    public static event Action<int> OnEnemyKilled;

    private bool isSetUp;

    public bool IsDead => Mathf.Approximately(Mathf.Max(0f, текущееЗдоровье), 0f) && !неУмиратьПриНуле;

    public float HealthPercent => !Mathf.Approximately(максимальноеЗдоровье, 0f)
        ? Mathf.Clamp01(текущееЗдоровье / максимальноеЗдоровье)
        : 0f;

    private void Start()
    {
        if (!isSetUp) Setup();
    }

    public void Setup()
    {
        текущееЗдоровье = максимальноеЗдоровье;
        isSetUp = true;
    }

    public void TakeDamage(float урон)
    {
        if (Mathf.Approximately(Mathf.Max(0f, урон), 0f)) return;
        if (Mathf.Approximately(Mathf.Max(0f, текущееЗдоровье), 0f) && !неУмиратьПриНуле) return;

        текущееЗдоровье -= урон;

        if (Mathf.Approximately(Mathf.Max(0f, текущееЗдоровье), 0f))
        {
            текущееЗдоровье = 0f;
            if (!неУмиратьПриНуле)
            {
                Die();
            }
        }
    }

    public void Kill()
    {
        if (Mathf.Approximately(Mathf.Max(0f, текущееЗдоровье), 0f)) return;
        текущееЗдоровье = 0f;
        неУмиратьПриНуле = false;
        Destroy(gameObject);
    }

    private void Die()
    {
        if (наградаЗаУбийство != 0)
            OnEnemyKilled?.Invoke(наградаЗаУбийство);

        Destroy(gameObject);
    }
}

