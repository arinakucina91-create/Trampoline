using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : MonoBehaviour
{   
    
    // Start is called before the first frame update
    void OnTriggerEnter(Collider player)
    {   
        //Увеличивается прыжок
        player.GetComponent<Jump>().jumpStrength = 10;
    }

    // Update is called once per frame
    void OnTriggerExit(Collider player)
    {   
       //Уменьшается сила пржка на батуте
        player.GetComponent<Jump>().jumpStrength = 2;
    }
}
