using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CalendarManager : MonoBehaviour
{
    public static CalendarManager Instance { get; private set; }

    [Header("누적 시간 값 (인스펙터 확인용)")]
    [SerializeField] private int totalDays = 0;   // 누적 일수 (0일차부터 시작 시 0, 1일차부터 시작 시 1로 조정)
    [SerializeField] private int dayOfWeek = 0;   // 0: 월, 1: 화, 2: 수, 3: 목, 4: 금, 5: 토, 6: 일
    [SerializeField] private int weeks = 1;       // 누적 주차 (0주차 또는 1주차 기준)
    [SerializeField] private Button nextDayButton;
    [SerializeField] private TMP_Text calendarText;

    // 외부에서 읽기 쉬운 프로퍼티
    public int Days => totalDays;
    public int DayOfWeekIndex => dayOfWeek;
    public int Weeks => weeks;

    // 1주차부터 시작하고 싶다면 (totalDays / 7) + 1 로 사용 가능
    public int WeeksFromOne => (totalDays / 7) + 1;

    private static readonly string[] TextDays = { "Mon", "Tue", "Wen", "Thu", "Fri", "Sat", "Sun" };
    public string DayOfWeek => TextDays[dayOfWeek];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        RecalculateCalendar();
    }

    /// <summary>
    /// 다음 날 버튼 클릭 시 호출: 날짜를 누적하고 현재 레벨(씬)을 재시작
    /// </summary>
    public void SkipToNextDayAndRestartLevel()
    {
        if (GameMgr.I.CheckingFinish)
        {        
            RefreshUI();
            totalDays += 1;
            RecalculateCalendar();

            GameMgr.I.ResetDay();
        }
    }
 
    private void RefreshUI()
    {
        if (CalendarManager.Instance == null || calendarText == null) return;

        var cal = CalendarManager.Instance;
        calendarText.text = $"Week {cal.Weeks}";
    }

    private void RecalculateCalendar()
    {
        // 7일마다 주가 증가 (예: 0~6일 -> 0주, 7~13일 -> 1주)
        weeks = 1 + (totalDays / 7);

        // 0~6 범위로 요일 순환
        dayOfWeek = totalDays % 7;
    }
}
