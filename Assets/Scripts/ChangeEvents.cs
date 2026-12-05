using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeEvents : MonoBehaviour
{
    public bool isportraitRed;
    public bool isPortraitGreen;
    public GameObject redPortrait;
    public GameObject greenPortrait;
    public GameObject redSoldier;
    public GameObject greenSoldier;
    public GameObject Outside;
    public GameObject Inside;
    public GameObject OutsideUI;
    public GameObject InsideUI;
    // Start is called before the first frame update

    void Update()
    {
        if(GameMgr.I.isInside)
        {
            InsideUI.SetActive(true);
            OutsideUI.SetActive(false);
            Inside.SetActive(true);
            Outside.SetActive(false);
        }  
        else if(GameMgr.I.isOutside)
        {
            InsideUI.SetActive(false);
            OutsideUI.SetActive(true);
            Inside.SetActive(false);
            Outside.SetActive(true);
        }
    }


    public void SwitchPortrait()
    {
        if(isportraitRed)
        {
            redPortrait.SetActive(false);
            greenPortrait.SetActive(true);
            isportraitRed = false;
            isPortraitGreen = true;
        }
        else
        {
            redPortrait.SetActive(true);
            greenPortrait.SetActive(false);
            isportraitRed = true;
            isPortraitGreen = false;
        }
    }
    public void DoorOpen()
    {
        GameMgr.I.CheckingFinish = true;
        if (GameMgr.I.isPass)
        {
            Debug.Log("Survive");
        }
        else
        {
            Debug.Log("Game Over");
        }
    }
    public void DoorCheck()
    {
        GameMgr.I.ChangePositionState(GameMgr.State.Outside);
        if (GameMgr.I.isRed)
        {
            redSoldier.SetActive(true);
            greenSoldier.SetActive(false);            
        }
        else
        {
            redSoldier.SetActive(false);
            greenSoldier.SetActive(true);
        }
    }
    public void Back()
    {
        GameMgr.I.ChangePositionState(GameMgr.State.Inside);
    }
}
