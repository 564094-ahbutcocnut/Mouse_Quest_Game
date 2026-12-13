using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaTeleporter : MonoBehaviour
{

    public bool IsLocked;
    [SerializeField] private Transform destination;


    public Transform GetDestination()
    {
        return destination;
    }

}