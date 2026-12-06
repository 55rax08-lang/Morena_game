using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenedzherPauzy : MonoBehaviour
{
    [Header("ќкно паузы")]
    [Tooltip("ѕанель паузы из Canvas (должна быть выключена при старте).")]
    public GameObject панельѕаузы;

    [Header(" нопки")]
    [Tooltip(" нопка открыти€ паузы в углу экрана.")]
    public Button кнопкаќткрытьѕаузу;

    [Tooltip(" нопка Ђѕродолжитьї (крестик или кнопка закрыти€ окна паузы).")]
    public Button кнопкаѕродолжить;

    [Tooltip(" нопка ЂЌачать занової.")]
    public Button кнопка«аново;

    [Tooltip(" нопка Ђ¬ыбор уровн€ї (выход на карту уровней).")]
    public Button кнопка¬ыбор”ровн€;

    private bool играЌаѕаузе = false;

    public void Start()
    {
        играЌаѕаузе = false;
        AudioListener.pause = false;

        if (панельѕаузы != null)
            панельѕаузы.SetActive(false);

        if (кнопкаќткрытьѕаузу != null)
        {
            кнопкаќткрытьѕаузу.onClick.RemoveAllListeners();
            кнопкаќткрытьѕаузу.onClick.AddListener(ѕоставитьЌаѕаузу);
        }

        if (кнопкаѕродолжить != null)
        {
            кнопкаѕродолжить.onClick.RemoveAllListeners();
            кнопкаѕродолжить.onClick.AddListener(—н€ть—ѕаузы);
        }

        if (кнопка«аново != null)
        {
            кнопка«аново.onClick.RemoveAllListeners();
            кнопка«аново.onClick.AddListener(Ќачать«аново);
        }

        if (кнопка¬ыбор”ровн€ != null)
        {
            кнопка¬ыбор”ровн€.onClick.RemoveAllListeners();
            кнопка¬ыбор”ровн€.onClick.AddListener(¬ыйти¬¬ыбор”ровн€);
        }
    }

    public void Update()
    {
        // ƒополнительно открываем/закрываем паузу по клавише Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (играЌаѕаузе)
                —н€ть—ѕаузы();
            else
                ѕоставитьЌаѕаузу();
        }
    }

    public void ѕоставитьЌаѕаузу()
    {
        // Ќе открываем паузу, если уже открыто окно победы или поражени€
        if (Mathf.Approximately(Time.timeScale, 0f) && !играЌаѕаузе) return;

        играЌаѕаузе = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (панельѕаузы != null)
            панельѕаузы.SetActive(true);
    }

    public void —н€ть—ѕаузы()
    {
        играЌаѕаузе = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (панельѕаузы != null)
            панельѕаузы.SetActive(false);
    }

    public void Ќачать«аново()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ¬ыйти¬¬ыбор”ровн€()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(0);
    }
}