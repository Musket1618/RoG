using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DateManager : MonoBehaviour
{
    public static DateManager Instance { get; private set; }

    [Header("누적 시간 값 (인스펙터 확인용)")]
    [SerializeField] private int totalDays = 0;   // 누적 일수 (0일차부터 시작 시 0, 1일차부터 시작 시 1로 조정)
    [SerializeField] private int months = 0;       // 누적 주차 (0주차 또는 1주차 기준)
    [SerializeField] private Button nextDayButton;
    [SerializeField] private TMP_Text calendarText;

    // 외부에서 읽기 쉬운 프로퍼티
    public int Days => totalDays;
    public int Months => months;

    // 1주차부터 시작하고 싶다면 (totalDays / 7) + 1 로 사용 가능
    public int WeeksFromOne => (totalDays / 7) + 1;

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

    private void Start()
    {        
        RefreshUI();
    }

    /// <summary>
    /// 다음 날 버튼 클릭 시 호출: 날짜를 누적하고 현재 레벨(씬)을 재시작
    /// </summary>
    public void SkipToNextDayAndRestartLevel()
    {
        if (GameMgr.I.CheckingFinish)
        {                   
            totalDays += 1;
            RefreshUI();
            RecalculateCalendar();

            GameMgr.I.ResetDay();
        }
    }
 
    private void RefreshUI()
    {           
        calendarText.text = $"1919.{Months}.{Days}";
    }

    private void RecalculateCalendar()
    {
        // 7일마다 주가 증가 (예: 0~6일 -> 0주, 7~13일 -> 1주)
        months = 7 + (totalDays / 31);       
    }
}
