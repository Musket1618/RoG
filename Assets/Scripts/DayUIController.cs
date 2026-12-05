using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayUIController : MonoBehaviour
{
    [SerializeField] private Button nextDayButton;
    [SerializeField] private TMP_Text calendarText;

    private void Start()
    {
        if (nextDayButton != null)
        {
            nextDayButton.onClick.AddListener(OnClickNextDay);
        }

        RefreshUI();
    }

    private void OnClickNextDay()
    {
        if (CalendarManager.Instance != null)
        {
            CalendarManager.Instance.SkipToNextDayAndRestartLevel();
        }
    }

    private void RefreshUI()
    {
        if (CalendarManager.Instance == null || calendarText == null) return;

        var cal = CalendarManager.Instance;
        calendarText.text = $"Week{cal.Weeks}";
    }
}
