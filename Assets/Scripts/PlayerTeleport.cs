using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTeleport : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] KeyPickUp keypickup;
    [SerializeField] AreaTeleporter areateleporter;

    public GameObject currentTeleporter;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (currentTeleporter.GetComponent<AreaTeleporter>().IsLocked == true)
            {

                Debug.Log("thoe door is locked");
                if (player.hasKey == true)
                {
                    currentTeleporter.GetComponent<AreaTeleporter>().IsLocked = false;
                    player.hasKey = false;
                }
                else if(player.hasKey == false)
                {
                    currentTeleporter.GetComponent<AreaTeleporter>().IsLocked = true;
                    Debug.Log("thoe door is locked");
                }
            }

            if (currentTeleporter.GetComponent<AreaTeleporter>().IsLocked == false)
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
