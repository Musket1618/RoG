using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class Sequences : MonoBehaviour
{
    public GameObject Calender;
    public DayIndicatorMover DayIndicatorMover;
    // Start is called before the first frame update
    public void CalenderShow()
    {
        StartCoroutine(co_CalenderShow());
    }
    public IEnumerator co_CalenderShow()
    {
        Sequence CalenderShow = DOTween.Sequence();
        CalenderShow
            .AppendCallback(() =>
            {
                GameMgr.I.CheckingFinish = false;
                GameMgr.I.EatFinish = false;
            })
            .Append(Calender.transform.DOLocalMoveY(0, 1f))
            .SetEase(Ease.InOutBack)           
            .AppendCallback(() =>
            {
                GameMgr.I.ChangeState(GameMgr.State.DayStart);
                DayIndicatorMover.TargetIndicatorMove();
            })
            .AppendInterval(2f)
            .Append(Calender.transform.DOLocalMoveY(-1200f, 0.5f))
            .SetEase(Ease.InOutCubic);
        yield return CalenderShow.WaitForCompletion();

        
    }
}
