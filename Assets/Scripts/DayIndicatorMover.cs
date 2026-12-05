using DG.Tweening;
using UnityEngine;

public class DayIndicatorMover : MonoBehaviour
{
    [Header("이동시킬 UI 이미지의 RectTransform")]
    [SerializeField] private RectTransform targetIndicator;

    [Header("요일별 목표 위치 (0: 월 ~ 6: 일)")]
    [SerializeField] private RectTransform[] dayAnchors = new RectTransform[7];

    [Header("DOTween 설정")]
    [SerializeField] private float moveDuration = 0.4f;
    [SerializeField] private Ease moveEase = Ease.OutSine;

    private Tween moveTween;

    private void Start()
    {
        
    }
    public void TargetIndicatorMove()
    {
        if (CalendarManager.Instance == null) return;

        int currentDay = CalendarManager.Instance.DayOfWeekIndex;
        int prevDay = (currentDay + 6) % 7; // 하루 전 요일 인덱스

        // 어제 위치에 먼저 둔 뒤 오늘 요일 위치로 슬라이드 연출
        SetPositionImmediate(prevDay);
        MoveToDay(currentDay);
    }

    /// <summary>
    /// 특정 요일(0~6)의 위치로 DOTween 이동
    /// </summary>
    public void MoveToDay(int dayIndex)
    {
        if (!IsValidIndex(dayIndex) || targetIndicator == null) return;

        // 중복 트윈 방지
        moveTween?.Kill();

        Vector2 targetPos = dayAnchors[dayIndex].anchoredPosition;
        moveTween = targetIndicator
            .DOAnchorPos(targetPos, moveDuration)
            .SetEase(moveEase)
            .SetLink(gameObject); // 오브젝트 파괴 시 트윈 자동 정리
    }

    /// <summary>
    /// 애니메이션 없이 즉시 위치 맞춤
    /// </summary>
    public void SetPositionImmediate(int dayIndex)
    {
        if (!IsValidIndex(dayIndex) || targetIndicator == null) return;

        moveTween?.Kill();
        targetIndicator.anchoredPosition = dayAnchors[dayIndex].anchoredPosition;
    }

    private bool IsValidIndex(int index)
    {
        return dayAnchors != null
               && index >= 0
               && index < dayAnchors.Length
               && dayAnchors[index] != null;
    }
}
