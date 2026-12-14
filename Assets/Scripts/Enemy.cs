using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{


    public int Maxhealthenemy;
    int currenthealthenemy;


    // Start is called before the first frame update
    void Start()
    {
        currenthealthenemy = Maxhealthenemy;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Hit(int damage)
    {
        currenthealthenemy -= damage;
        if (currenthealthenemy <= 0)
        {
            Destroy(gameObject);


        }
    }

}
