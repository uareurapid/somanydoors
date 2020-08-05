using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    //when player respawns reset the position plus delay
    public void ResetGhost()
    {
        Debug.Log("####### RESET GHOST CALLED ######");
        MoveTowardsScript move = GetComponent<MoveTowardsScript>();
        if(move!=null)
        {
            move.CancelMovement();
            //restart it again, but only after the delay
            move.RestartMovement();
        }
    }
}
