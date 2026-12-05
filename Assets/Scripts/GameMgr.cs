using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameMgr : MonoBehaviour
{
    public static GameMgr I;
    public float moneyAmount;
    public float randomVal;
    public bool isRed;
    public bool isGreen;
    public bool isPass;
    public bool BackButtonPressed;
    public bool isInside;
    public bool isOutside;
    public bool EatFinish;
    public bool CheckingFinish;
    public TextMeshProUGUI moneyText;
    public ChangeEvents ChangeEvents;
    public Sequences Sequences;
    private State _state;


    public enum State
    {
        Inside,
        Outside,
        DayStart,
        Lunch,
        Event,
        Sleep,
    }

    // Start is called before the first frame update
    private void Awake()
    {
        I = this;
        DOTween.SetTweensCapacity(10000, 1000);
    }

    private void Start()
    {
        Sequences.CalenderShow();
    }

    private void Update()
    {
        if (ChangeEvents.isportraitRed && isRed || ChangeEvents.isPortraitGreen && isGreen)
        {
            isPass = true;
        }
        else
        {
            isPass = false;
        }
        moneyAmount = Mathf.Clamp(moneyAmount, 0, 100);
        moneyText.text = moneyAmount.ToString("F0");        
        if (randomVal == 0)
        {
            isRed = true;
            isGreen = false;
        }
        else
        {
            isRed = false;
            isGreen = true;
        }
    }

    public void ResetDay()
    {
        Sequences.CalenderShow();
    }

    public void ChangePositionState(State state)
    {
        _state = state;
        switch (_state)
        {
            case State.Inside:
                isInside = true;
                isOutside = false;
                break;
            case State.Outside:
                isInside = false;
                isOutside = true;
                break;
        }
    }

    public void ChangeState(State state)
    {
        _state = state;
        switch (_state)
        {
            case State.DayStart:
                randomVal = Random.Range(0, 2);
                break;
            case State.Lunch:
                
                break;
            case State.Event:
                
                break;
            case State.Sleep:
                
                break;
        }
    }
}
