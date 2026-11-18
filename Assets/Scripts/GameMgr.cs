using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameMgr : MonoBehaviour
{
    public static GameMgr I;
    public bool isRed;
    public bool isGrey;
    // Start is called before the first frame update
    private void Awake()
    {
        I = this;
    }
}
