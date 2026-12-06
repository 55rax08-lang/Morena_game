using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RegulyatorZvuka : MonoBehaviour
{
    public enum “ип«вука { ћузыка, Ёффект }

    [Tooltip("  какому слайдеру прив€зать этот звук.")]
    public “ип«вука тип«вука = “ип«вука.Ёффект;

    [Tooltip("Ѕазова€ громкость этого конкретного клипа (обычно 1).")]
    [Range(0f, 1f)]
    public float базова€√ромкость = 1f;

    private AudioSource источник«вука;

    private void Awake()
    {
        источник«вука = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        StartoviyEkran.OnGromkostIzmenena += ќбновить√ромкость;
        ќбновить√ромкость();
    }

    private void OnDisable()
    {
        StartoviyEkran.OnGromkostIzmenena -= ќбновить√ромкость;
    }

    public void ќбновить√ромкость()
    {
        if (источник«вука == null) return;

        // ≈сли игрок ещЄ не заходил в меню, читаем из пам€ти напр€мую
        float множитель = тип«вука == “ип«вука.ћузыка
            ? PlayerPrefs.GetFloat("GromkostMuzyki", 1f)
            : PlayerPrefs.GetFloat("GromkostEffektov", 1f);

        источник«вука.volume = базова€√ромкость * множитель;
    }
}

