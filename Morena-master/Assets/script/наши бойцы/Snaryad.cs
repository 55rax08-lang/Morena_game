using UnityEngine;

public class Snaryad : MonoBehaviour
{
    [Header("Параметры полёта и урона")]
    public float скорость = 10f;
    public int урон = 20;
    public float радиусВзрыва = 1.5f;
    public string тегВрага = "vrag";

    [Header("Визуал взрыва")]
    public Sprite спрайтКругаВзрыва;
    public Color цветВзрыва = new Color(0.2f, 0.85f, 1f, 0.65f);

    private Transform цель;
    private SpriteRenderer мойРендер;

    private void Awake()
    {
        мойРендер = GetComponentInChildren<SpriteRenderer>();
        transform.position = new Vector3(transform.position.x, transform.position.y, -2f);
        if (мойРендер != null)
            мойРендер.sortingOrder = 50;
    }

    public void ЗадатьЦель(Transform новаяЦель, int уронСнаряда, float радиус)
    {
        цель = новаяЦель;
        урон = уронСнаряда;
        радиусВзрыва = радиус;
    }

    private void Update()
    {
        if (цель == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 новаяПозиция2D = Vector2.MoveTowards(transform.position, цель.position, скорость * Time.deltaTime);
        transform.position = new Vector3(новаяПозиция2D.x, новаяПозиция2D.y, -2f);

        float дист = Vector2.Distance(transform.position, цель.position);
        if (Mathf.Approximately(Mathf.Min(дист, 0.15f), дист))
        {
            Попадание();
        }
    }

    private void Попадание()
    {
        if (!Mathf.Approximately(радиусВзрыва, 0f))
        {
            Bogatyr.ПоказатьКругУдара(transform.position, радиусВзрыва, цветВзрыва, 0.25f, мойРендер, спрайтКругаВзрыва);

            Collider2D[] задетыеВраги = Physics2D.OverlapCircleAll(transform.position, радиусВзрыва);
            foreach (var враг in задетыеВраги)
            {
                if (враг.CompareTag(тегВрага))
                {
                    враг.SendMessage("РазрешитьУронКощею", SendMessageOptions.DontRequireReceiver);
                    враг.SendMessage("TakeDamage", урон, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
        else
        {
            цель.SendMessage("РазрешитьУронКощею", SendMessageOptions.DontRequireReceiver);
            цель.SendMessage("TakeDamage", урон, SendMessageOptions.DontRequireReceiver);
        }

        Destroy(gameObject);
    }
}
