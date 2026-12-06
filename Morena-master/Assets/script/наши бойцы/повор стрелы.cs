using UnityEngine;

public class PovorotStrely : MonoBehaviour
{
    [Header("Настройка картинки стрелы")]
    [Tooltip("Куда изначально смотрит остриё на самой картинке (спрайте): 0 = вправо, 90 = вверх, -90 = вниз, 180 = влево.")]
    public float уголКартинки = 0f;

    private Vector3 прошлаяПозиция;

    private void Start()
    {
        прошлаяПозиция = transform.position;
    }

    private void LateUpdate()
    {
        // Считаем вектор, куда сдвинулась стрела за этот кадр
        Vector2 направление = (Vector2)(transform.position - прошлаяПозиция);

        // Если стрела движется — поворачиваем её по направлению полёта
        if (направление.sqrMagnitude > 0.000001f)
        {
            float угол = Mathf.Atan2(направление.y, направление.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, угол - уголКартинки);
        }

        прошлаяПозиция = transform.position;
    }
}
