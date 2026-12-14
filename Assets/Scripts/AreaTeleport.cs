using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaTeleporter : MonoBehaviour
{
    [SerializeField] GameObject Showdoorislocked;

    public bool IsLocked;
    [SerializeField] private Transform destination;

    private void Update()
    {
        if (IsLocked == true)
        {
            Showdoorislocked.SetActive(true);
        }
        else if (IsLocked == false)
        {
            Showdoorislocked.SetActive(false);
        }
    }



    public Transform GetDestination()
    {
        return destination;
    }

}