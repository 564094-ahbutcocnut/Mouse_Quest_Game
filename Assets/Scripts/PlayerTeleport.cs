using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTeleport : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] KeyPickUp keypickup;
    [SerializeField] AreaTeleporter areateleporter;

    public GameObject currentTeleporter;

    bool hasvisitedlava;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (areateleporter.IsLocked == true)
            {
                if(player.hasKey == true)
                {
                    areateleporter.IsLocked = false;
                    player.hasKey = false;
                }
            }
            if(areateleporter.IsLocked == false)
            {

                if (currentTeleporter != null)
                {
                    transform.position = currentTeleporter.GetComponent<AreaTeleporter>().GetDestination().position;


                }
            }

        }

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Teleporter"))
        {
            currentTeleporter = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Teleporter"))
        {
            currentTeleporter = null;
        }
    }
}
