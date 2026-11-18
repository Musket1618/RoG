using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangePortrait : MonoBehaviour
{
    [SerializeField] public bool isportraitRed;
    [SerializeField] public bool isportraitGrey;
    public GameObject redPortrait;
    public GameObject greyPortrait;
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
}
