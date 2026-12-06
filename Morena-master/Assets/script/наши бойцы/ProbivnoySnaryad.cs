using System.Collections.Generic;
using UnityEngine;

public class ProbivnoySnaryad : MonoBehaviour
{
    [Header("Параметры полёта")]
    public float скорость = 12f;
    public float дальностьПолёта = 6f;
    public int урон = 30;
    public string тегВрага = "vrag";

    [Tooltip("Сколько врагов максимум может пробить насквозь (0 = пробивает бесконечно).")]
    public int максимумЦелей = 0;

    private Vector3 направление;
    private float пройденноеРасстояние;
    private readonly List<GameObject> ужеЗадетыеВраги = new List<GameObject>();

    private void Awake()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, -2f);
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = 50;
    }

    public void Запустить(Vector3 направлениеПолёта, int уронСнаряда, float максДальность)
    {
        направление = направлениеПолёта.normalized;
        урон = уронСнаряда;
        дальностьПолёта = максДальность;

        float угол = Mathf.Atan2(направление.y, направление.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, угол);
    }

    private void Update()
    {
        float шаг = скорость * Time.deltaTime;
        transform.position += направление * шаг;
        пройденноеРасстояние += шаг;

        if (Mathf.Approximately(Mathf.Max(пройденноеРасстояние, дальностьПолёта), пройденноеРасстояние))
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D другой)
    {
        if (!другой.CompareTag(тегВрага)) return;

        GameObject объектВрага = другой.gameObject;
        if (ужеЗадетыеВраги.Contains(объектВрага)) return;

        ужеЗадетыеВраги.Add(объектВрага);
        объектВрага.SendMessage("РазрешитьУронКощею", SendMessageOptions.DontRequireReceiver);
        объектВрага.SendMessage("TakeDamage", урон, SendMessageOptions.DontRequireReceiver);

        if (максимумЦелей != 0 && ужеЗадетыеВраги.Count == максимумЦелей)
        {
            Destroy(gameObject);
        }
    }
}
