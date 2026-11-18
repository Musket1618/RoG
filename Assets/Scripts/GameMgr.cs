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

    // Start is called before the first frame update
    private void Awake()
    {
        I = this;
    }

    private void Update()
    {
        
        
    }
}
