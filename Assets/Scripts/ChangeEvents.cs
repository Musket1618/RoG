using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeEvents : MonoBehaviour
{
    [SerializeField] public bool isportraitRed;
    [SerializeField] public bool isportraitGrey;
    public GameObject redPortrait;
    public GameObject greyPortrait;
    public GameObject redSoldier;
    public GameObject greySoldier;
    public GameObject Outside;
    public GameObject Inside;
    // Start is called before the first frame update
    void Update()
    {
        
    }


    public void SwitchPortrait()
    {
        if(isportraitRed)
        {
            redPortrait.SetActive(false);
            greyPortrait.SetActive(true);
            isportraitRed = false;
            isportraitGrey = true;
        }
        else
        {
            redPortrait.SetActive(true);
            greyPortrait.SetActive(false);
            isportraitRed = true;
            isportraitGrey = false;
        }
    }
    public void DoorOpen()
    {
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
        Inside.SetActive(false);
        Outside.SetActive(true);
        Debug.Log("Checked");
        if (GameMgr.I.isRed)
        {
            redSoldier.SetActive(true);
            greySoldier.SetActive(false);            
        }
        else
        {
            redSoldier.SetActive(false);
            greySoldier.SetActive(true);
        }
    }
}
