using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleports : MonoBehaviour
{
    public Transform player;
    public Transform startLoc;
    public Transform Loc1;

    
     void Start()
    {
        
    }
    
    public void TeleStart ()
    {
        player.transform.position = startLoc.transform.position;
    }

    public void TeleLoc1 ()
    {
        //player.transform.position = Loc1.transform.position;

        gameObject.transform.position = new Vector3(4659,66,3683);
        //gameObject.transform.rotation = new Vector3()
    }

}

