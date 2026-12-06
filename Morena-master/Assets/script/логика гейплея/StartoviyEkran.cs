using System;
using UnityEngine;
using UnityEngine.UI;

public class StartoviyEkran : MonoBehaviour
{
    public static event Action OnGromkostIzmenena;

    [Header("ѕанели в Canvas")]
    public GameObject панель“итульногоЁкрана;
    public GameObject панельЌастроек;
    public GameObject панельЌастроек1;

    [Header(" нопки главного меню")]
    public Button кнопка»грать;
    public Button кнопкаЌастройки;
    public Button кнопкаЌастройки1;
    public Button кнопка«акрытьЌастройки;
    public Button кнопка«акрытьЌастройки1;
    public Button кнопка¬ыйти»з»гры;

    [Header(" нопка возврата с карты уровней")]
    public Button кнопка¬ыйти¬√лавноећеню;

    [Header("—лайдеры звука (основное окно)")]
    public Slider слайдерћузыки;
    public Slider слайдерЁффектов;

    [Header("—лайдеры звука (второе окно настроек)")]
    public Slider слайдерћузыки1;
    public Slider слайдерЁффектов1;

    [Header("‘ото-заставки")]
    [Tooltip("—крипт показа фотографий (SplashFoto) на этом объекте.")]
    public SplashFoto сплэш;

    private static bool заставка”жеѕоказана = false;
    private static bool фото«аставка”жеѕоказана = false;

    public void Start()
    {
        Ќастроить нопку(кнопка»грать, Ќажать»грать);
        Ќастроить нопку(кнопкаЌастройки, ќткрытьЌастройки);
        Ќастроить нопку(кнопкаЌастройки1, ќткрытьЌастройки1);
        Ќастроить нопку(кнопка«акрытьЌастройки, «акрытьЌастройки);
        Ќастроить нопку(кнопка«акрытьЌастройки1, «акрытьЌастройки1);
        Ќастроить нопку(кнопка¬ыйти»з»гры, ¬ыйти»з»гры);
        Ќастроить нопку(кнопка¬ыйти¬√лавноећеню, ¬ернутьс€Ќа“итульныйЁкран);

        float громкостьћузыки = PlayerPrefs.GetFloat("GromkostMuzyki", 1f);
        float громкостьЁффектов = PlayerPrefs.GetFloat("GromkostEffektov", 1f);

        ѕрив€зать—лайдер(слайдерћузыки, громкостьћузыки, »зменить√ромкостьћузыки);
        ѕрив€зать—лайдер(слайдерћузыки1, громкостьћузыки, »зменить√ромкостьћузыки);

        ѕрив€зать—лайдер(слайдерЁффектов, громкостьЁффектов, »зменить√ромкостьЁффектов);
        ѕрив€зать—лайдер(слайдерЁффектов1, громкостьЁффектов, »зменить√ромкостьЁффектов);

        // вернулись в меню после победы на 3/6/10 уровне Ч показываем фото
        int номер‘ото = PlayerPrefs.GetInt("SplashFoto", 0);
        if (номер‘ото != 0)
        {
            PlayerPrefs.DeleteKey("SplashFoto");
            PlayerPrefs.Save();
            заставка”жеѕоказана = true;
            фото«аставка”жеѕоказана = true;
            if (сплэш != null) сплэш.ѕоказать(номер‘ото);
        }

        if (панель“итульногоЁкрана != null)
            панель“итульногоЁкрана.SetActive(!заставка”жеѕоказана);

        if (панельЌастроек != null)
            панельЌастроек.SetActive(false);

        if (панельЌастроек1 != null)
            панельЌастроек1.SetActive(false);

        OnGromkostIzmenena?.Invoke();
    }

    private void Ќастроить нопку(Button кнопка, UnityEngine.Events.UnityAction действие)
    {
        if (кнопка == null) return;
        кнопка.onClick.RemoveAllListeners();
        кнопка.onClick.AddListener(действие);
    }

    private void ѕрив€зать—лайдер(Slider слайдер, float начальное«начение, UnityEngine.Events.UnityAction<float> метод)
    {
        if (слайдер == null) return;
        слайдер.minValue = 0f;
        слайдер.maxValue = 1f;
        слайдер.value = начальное«начение;
        слайдер.onValueChanged.RemoveAllListeners();
        слайдер.onValueChanged.AddListener(метод);
    }

    public void »зменить√ромкостьћузыки(float значение)
    {
        PlayerPrefs.SetFloat("GromkostMuzyki", значение);
        PlayerPrefs.Save();

        if (слайдерћузыки != null) слайдерћузыки.SetValueWithoutNotify(значение);
        if (слайдерћузыки1 != null) слайдерћузыки1.SetValueWithoutNotify(значение);

        OnGromkostIzmenena?.Invoke();
    }

    public void »зменить√ромкостьЁффектов(float значение)
    {
        PlayerPrefs.SetFloat("GromkostEffektov", значение);
        PlayerPrefs.Save();

        if (слайдерЁффектов != null) слайдерЁффектов.SetValueWithoutNotify(значение);
        if (слайдерЁффектов1 != null) слайдерЁффектов1.SetValueWithoutNotify(значение);

        OnGromkostIzmenena?.Invoke();
    }

    public void Ќажать»грать()
    {
        заставка”жеѕоказана = true;

        // окна настроек не должны висеть поверх заставки и карты уровней
        if (панельЌастроек != null)
            панельЌастроек.SetActive(false);
        if (панельЌастроек1 != null)
            панельЌастроек1.SetActive(false);

        // ѕоказываем вступительную фото-заставку только ќƒ»Ќ раз за игру
        if (сплэш != null && !фото«аставка”жеѕоказана)
        {
            фото«аставка”жеѕоказана = true;
            сплэш.ѕоказать(1, —крыть“итульник);
        }
        else
        {
            —крыть“итульник();
        }
    }

    private void —крыть“итульник()
    {
        if (панель“итульногоЁкрана != null)
            панель“итульногоЁкрана.SetActive(false);
    }

    public void ¬ернутьс€Ќа“итульныйЁкран()
    {
        заставка”жеѕоказана = false;

        MenuUrovney меню”ровней = GetComponent(typeof(MenuUrovney)) as MenuUrovney;
        if (меню”ровней != null)
            меню”ровней.«акрытьќкно();

        // вышли с карты уровней Ч пр€чем окна настроек, чтобы они не висели поверх меню
        if (панельЌастроек != null)
            панельЌастроек.SetActive(false);
        if (панельЌастроек1 != null)
            панельЌастроек1.SetActive(false);

        if (панель“итульногоЁкрана != null)
            панель“итульногоЁкрана.SetActive(true);
    }

    public void ќткрытьЌастройки()
    {
        if (панельЌастроек != null)
            панельЌастроек.SetActive(true);
    }

    public void «акрытьЌастройки()
    {
        if (панельЌастроек != null)
            панельЌастроек.SetActive(false);
    }

    public void ќткрытьЌастройки1()
    {
        if (панельЌастроек1 != null)
            панельЌастроек1.SetActive(true);
    }

    public void «акрытьЌастройки1()
    {
        if (панельЌастроек1 != null)
            панельЌастроек1.SetActive(false);
    }

    public void ¬ыйти»з»гры()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
