using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Eating : MonoBehaviour
{
    // Start is called before the first frame update
  public void Eat()
    {
        if(GameMgr.I.moneyAmount >= 20 && GameMgr.I.CheckingFinish && !GameMgr.I.EatFinish)
        {
            GameMgr.I.moneyAmount = GameMgr.I.moneyAmount - 20;
            GameMgr.I.EatFinish = true;
        }       
    }
}
