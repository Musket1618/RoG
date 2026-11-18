using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameMgr : MonoBehaviour
{
    public static GameMgr I;
    public bool isRed;
    public bool isGrey;
    public GameObject redPortrait;
    public GameObject greyPortrait;
    // Start is called before the first frame update
    private void Awake()
    {
        I = this;
    }

    private void Update()
    {
        if (isRed)
        {
            redPortrait.SetActive(true);
            greyPortrait.SetActive(false);
        }
        else if (isGrey)
        {
            redPortrait.SetActive(false);
            greyPortrait.SetActive(true);
        }
    }
}
