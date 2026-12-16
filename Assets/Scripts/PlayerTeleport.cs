using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTeleport : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] AreaTeleporter areateleporter;
    [SerializeField] public string currentRoom;

    [Header("Rooms")]
    [SerializeField] GameObject RoomA;
    [SerializeField] GameObject RoomB;
    [SerializeField] GameObject RoomC;
    [SerializeField] GameObject RoomD;
    [SerializeField] GameObject RoomE;
    [SerializeField] GameObject RoomF;
    [SerializeField] GameObject RoomG;
    [SerializeField] GameObject RoomH;
    [SerializeField] GameObject RoomI;
    [SerializeField] GameObject RoomJ;
    [SerializeField] GameObject RoomK;
    [SerializeField] GameObject RoomL;
    [SerializeField] GameObject RoomM;
    [SerializeField] GameObject RoomN;
    [SerializeField] GameObject RoomO;
    [SerializeField] GameObject RoomP;
    [SerializeField] GameObject RoomQ;
    [SerializeField] GameObject RoomR;

    public GameObject currentTeleporter;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if(currentTeleporter != null)
            {
                if (currentTeleporter.GetComponent<AreaTeleporter>().IsLocked == true)
                {

                    Debug.Log("thoe door is locked");
                    if (player.hasKey == true)
                    {
                        currentTeleporter.GetComponent<AreaTeleporter>().IsLocked = false;
                        player.hasKey = false;
                    }
                    else if (player.hasKey == false)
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


        if (currentRoom == "RoomA")
        {
            RoomA.SetActive(true);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomB")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(true);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomC")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(true);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomD")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(true);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomE")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(true);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomF")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(true);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomG")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(true);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomH")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(true);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomI")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(true);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomJ")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(true);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomK")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(true);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomL")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(true);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomM")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(true);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomN")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(true);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomO")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(true);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomP")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(true);
            RoomQ.SetActive(false);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomQ")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(true);
            RoomR.SetActive(false);
        }
        if (currentRoom == "RoomR")
        {
            RoomA.SetActive(false);
            RoomB.SetActive(false);
            RoomC.SetActive(false);
            RoomD.SetActive(false);
            RoomE.SetActive(false);
            RoomF.SetActive(false);
            RoomG.SetActive(false);
            RoomH.SetActive(false);
            RoomI.SetActive(false);
            RoomJ.SetActive(false);
            RoomK.SetActive(false);
            RoomL.SetActive(false);
            RoomM.SetActive(false);
            RoomN.SetActive(false);
            RoomO.SetActive(false);
            RoomP.SetActive(false);
            RoomQ.SetActive(false);
            RoomR.SetActive(true);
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
