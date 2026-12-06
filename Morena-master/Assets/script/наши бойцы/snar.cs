using UnityEngine;

public class snar : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;   // Скорость полёта снаряда

    [Header("Поворот стрелы")]
    [Tooltip("Куда изначально смотрит остриё на картинке (спрайте): 0 = вправо, 90 = вверх, -90 = вниз, 180 = влево.")]
    public float уголКартинки = 0f;

    private Transform target;       // Текущая цель (враг)
    private float damage;           // Урон, который снаряд нанесёт
    private bool hasTarget = false; // Флаг: задана ли цель

    // Вызывается башней сразу после создания снаряда.
    public void SetTarget(Transform newTarget, float newDamage)
    {
        target = newTarget;
        damage = newDamage;
        hasTarget = true;

        // Мгновенно поворачиваем стрелу носом к врагу прямо при появлении
        ПовернутьсяКЦели();
    }

    void Update()
    {
        if (!hasTarget || target == null)
        {
            Destroy(gameObject);
            return;
        }

        // Постоянно доворачиваем стрелу, если враг движется
        ПовернутьсяКЦели();

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            HitTarget();
        }
    }

    private void ПовернутьсяКЦели()
    {
        if (target == null) return;

        Vector2 направление = target.position - transform.position;
        if (направление.sqrMagnitude > 0.0001f)
        {
            float угол = Mathf.Atan2(направление.y, направление.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, угол - уголКартинки);
        }
    }

    private void HitTarget()
    {
        EnemyHealth health = target.GetComponent(typeof(EnemyHealth)) as EnemyHealth;

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
