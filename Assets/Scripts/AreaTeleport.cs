using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaTeleporter : MonoBehaviour
{

    [SerializeField] PlayerTeleport playerTeleport;
    [SerializeField] GameObject Showdoorislocked;
    [SerializeField] public string RoomTeleportTo;



    public bool IsLocked;
    [SerializeField] private Transform destination;

    private void Start()
    {
        RoomTeleportTo = "Area1";
    }


    private void Update()
    {
        if (IsLocked == true)
        {
            Showdoorislocked.SetActive(true);
        }
        else if (IsLocked == false)
        {
            playerTeleport.currentRoom = RoomTeleportTo;
            Showdoorislocked.SetActive(false);
        }







    }



    public Transform GetDestination()
    {
        
        return destination;
    }

}