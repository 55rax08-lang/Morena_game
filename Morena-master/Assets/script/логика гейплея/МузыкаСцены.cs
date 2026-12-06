using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Фоновая музыка сцены: в меню — своя тема, на уровнях — боевая,
/// на последнем уровне — «финальная битва».
/// Громкость идёт через RegulyatorZvuka (тип «Музыка») и ползунок в настройках.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class МузыкаСцены : MonoBehaviour
{
    [Header("Треки")]
    public AudioClip музыкаМеню;
    public AudioClip музыкаБоя;
    public AudioClip финальнаяБитва;

    [Header("Настройки")]
    [Range(0f, 1f)]
    public float громкость = 0.55f;

    [Tooltip("Индекс сцены финального уровня (если -1 — берётся последняя сцена из Build Settings).")]
    public int индексФинальногоУровня = 10;

    private void Start()
    {
        AudioSource источник = GetComponent<AudioSource>();
        if (источник == null) return;

        int индекс = SceneManager.GetActiveScene().buildIndex;
        string имя = SceneManager.GetActiveScene().name;

        bool меню = индекс == 0 || имя == "MainMenu";
        int финал = индексФинальногоУровня;
        if (финал < 0) финал = SceneManager.sceneCountInBuildSettings - 1;

        AudioClip клип = меню ? музыкаМеню : (индекс == финал ? финальнаяБитва : музыкаБоя);
        if (клип == null) return;

        источник.clip = клип;
        источник.loop = true;
        источник.playOnAwake = false;
        источник.spatialBlend = 0f;
        источник.mute = false;

        RegulyatorZvuka регулятор = GetComponent<RegulyatorZvuka>();
        if (регулятор != null)
        {
            регулятор.типЗвука = RegulyatorZvuka.ТипЗвука.Музыка;
            регулятор.базоваяГромкость = громкость;
            регулятор.ОбновитьГромкость();
        }
        else
        {
            источник.volume = Mathf.Clamp01(громкость);
        }

        if (!источник.isPlaying) источник.Play();
    }
}
