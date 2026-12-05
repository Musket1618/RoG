using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Sequences : MonoBehaviour
{
    public DayIndicatorMover DayIndicatorMover;
    [SerializeField] private CanvasGroup DaysUI;

    public void CalenderShow()
    {
        StartCoroutine(co_CalenderShow());
    }

    public IEnumerator co_CalenderShow()
    {
        if (DaysUI == null) yield break;     
        DaysUI.gameObject.SetActive(true);
        DaysUI.DOKill();
        //DaysUI.alpha = 0f;
        DaysUI.interactable = true;
        DaysUI.blocksRaycasts = true;

        Sequence seq = DOTween.Sequence();
        seq
            .AppendCallback(() =>
            {
                GameMgr.I.CheckingFinish = false;
                GameMgr.I.EatFinish = false;
            })
            .Append(DaysUI.DOFade(1f, 0.5f).SetEase(Ease.InOutSine))
            .AppendCallback(() =>
            {
                GameMgr.I.ChangeState(GameMgr.State.DayStart);
                if (DayIndicatorMover != null)
                {
                    DayIndicatorMover.TargetIndicatorMove();
                }
            })
            .AppendInterval(2f)
            .Append(DaysUI.DOFade(0f, 0.5f).SetEase(Ease.InOutSine))
            .AppendCallback(() =>
            {
                DaysUI.interactable = false;
                DaysUI.blocksRaycasts = false;
                DaysUI.gameObject.SetActive(false);
            });

        yield return seq.WaitForCompletion();
    }
}