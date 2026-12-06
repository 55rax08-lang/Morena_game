using UnityEngine;
using UnityEngine.SceneManagement;

public class MenedzherUrovnya : MonoBehaviour
{
    public static MenedzherUrovnya Instance { get; private set; }

    [Header("Всплывающие окна конца игры")]
    [Tooltip("Окно победы (кнопки: «Следующий уровень» и «В меню»).")]
    public GameObject панельПобеды;

    [Tooltip("Окно поражения (кнопки: «Заново» и «В меню»).")]
    public GameObject панельПоражения;

    public const string КЛЮЧ_ПРОГРЕССА = "TekushiyDostupniyUroven";
    private bool играЗакончена = false;
    private bool победа = false;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (панельПобеды != null) панельПобеды.SetActive(false);
        if (панельПоражения != null) панельПоражения.SetActive(false);
    }

    public void ПоказатьПобеду()
    {
        if (играЗакончена) return;
        играЗакончена = true;
        победа = true;

        int текущийИндекс = SceneManager.GetActiveScene().buildIndex;
        int сохраненныйУровень = PlayerPrefs.GetInt(КЛЮЧ_ПРОГРЕССА, 1);

        if (текущийИндекс + 1 > сохраненныйУровень)
        {
            PlayerPrefs.SetInt(КЛЮЧ_ПРОГРЕССА, текущийИндекс + 1);
            PlayerPrefs.Save();
        }

        Time.timeScale = 0f;

        if (панельПобеды != null)
            панельПобеды.SetActive(true);
    }

    public void ПоказатьПоражение()
    {
        if (играЗакончена) return;
        играЗакончена = true;

        Time.timeScale = 0f;
        if (панельПоражения != null)
            панельПоражения.SetActive(true);
    }

    public void ПерезапуститьУровень()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void СледующийУровень()
    {
        Time.timeScale = 1f;
        int следующийИндекс = SceneManager.GetActiveScene().buildIndex + 1;

        // Если это был последний уровень — просто возвращаемся в меню
        if (следующийИндекс >= SceneManager.sceneCountInBuildSettings)
        {
            ВыйтиВМеню();
            return;
        }

        SceneManager.LoadScene(следующийИндекс);
    }

    public void ВыйтиВМеню()
    {
        Time.timeScale = 1f;

        // после победы на 3 / 6 / 10 уровнях в меню покажется фото-заставка
        if (победа)
        {
            int индекс = SceneManager.GetActiveScene().buildIndex;
            int фото = 0;
            if (индекс == 3) фото = 2;
            else if (индекс == 6) фото = 3;
            else if (индекс == 10) фото = 4;

            if (фото > 0)
            {
                PlayerPrefs.SetInt("SplashFoto", фото);
                PlayerPrefs.Save();
            }
        }

        SceneManager.LoadScene(0);
    }
}
