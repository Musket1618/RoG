using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameMgr : MonoBehaviour
{
    public static GameMgr I;
    public bool isRed;
    public bool isGrey;
    public bool isPass;
    public bool BackButtonPressed;
    public bool isInside;
    public bool isOutside;
    private State _state;


    public enum State
    {
        Inside,
        Outside,
    }

    // Start is called before the first frame update
    private void Awake()
    {
        I = this;
    }

    private void Update()
    {

    }
    public void ChangeState(State state)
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
}
