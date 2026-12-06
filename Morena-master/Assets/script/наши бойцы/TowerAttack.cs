using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    [Header("Стрельба")]
    public float fireRate = 1f;        // Выстрелов в секунду
    public float damage = 20f;         // Урон за выстрел

    [Header("Ссылки")]
    public GameObject projectilePrefab; // Префаб снаряда
    public Transform firePoint;         // Точка вылета

    [Header("Радиус")]
    public float attackRange = 5f;      // Радиус поиска врагов

    private float nextFireTime = 0f;    // Время следующего выстрела
    private AnimatsiyaGeroya анимацияГероя;
    private PokazRadiusaGeroya настройкиГероя;

    private void Awake()
    {
        if (firePoint == null) firePoint = transform;
        анимацияГероя = GetComponent(typeof(AnimatsiyaGeroya)) as AnimatsiyaGeroya;
        настройкиГероя = GetComponent(typeof(PokazRadiusaGeroya)) as PokazRadiusaGeroya;
    }

    private void Update()
    {
        if (настройкиГероя != null && настройкиГероя.заморожен) return;

        Transform target = GetNearestEnemy();

        if (target == null)
        {
            if (анимацияГероя != null)
                анимацияГероя.УстановитьСостояниеАтаки(false);
            return;
        }

        if (анимацияГероя != null)
        {
            анимацияГероя.ПовернутьсяКЦели(target.position);
            анимацияГероя.УстановитьСостояниеАтаки(true);
        }

        if (nextFireTime > Time.time) return;

        if (Shoot(target))
        {
            if (анимацияГероя != null)
                анимацияГероя.ЗапуститьАнимациюВыстрела();

            float rate = fireRate > 0.01f ? fireRate : 0.01f;
            nextFireTime = Time.time + 1f / rate;
        }
    }

    private Transform GetNearestEnemy()
    {
        float range = attackRange > 0.01f ? attackRange : GetColliderRadius();

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);

        Transform nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            Transform candidate = hit.transform;
            if (!candidate.CompareTag("vrag")) continue;

            float dist = Vector2.Distance(transform.position, candidate.position);
            if (minDistance > dist)
            {
                minDistance = dist;
                nearest = candidate;
            }
        }

        return nearest;
    }

    private float GetColliderRadius()
    {
        Collider2D col = GetComponent(typeof(Collider2D)) as Collider2D;
        if (col == null) return 5f;

        Vector2 extents = col.bounds.extents;
        return Mathf.Max(extents.x, extents.y);
    }

    private bool Shoot(Transform target)
    {
        if (projectilePrefab == null || firePoint == null) return false;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        snar projectileScript = proj.GetComponent(typeof(snar)) as snar;
        if (projectileScript == null)
            projectileScript = proj.GetComponentInChildren(typeof(snar)) as snar;

        if (projectileScript == null)
        {
            Destroy(proj);
            return false;
        }

        projectileScript.SetTarget(target, damage);
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange > 0.01f ? attackRange : GetColliderRadius());
    }
}
