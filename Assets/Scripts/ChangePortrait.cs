using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangePortrait : MonoBehaviour
{
    // Start is called before the first frame update
    void Update()
    {
        
    }


    public void SwitchPortrait()
    {
        if(GameMgr.I.isRed)
        {
            GameMgr.I.isRed = false;
            GameMgr.I.isGrey = true;
        }
        else
        {
            GameMgr.I.isGrey = false;
            GameMgr.I.isRed = true;
        }
    }
}
