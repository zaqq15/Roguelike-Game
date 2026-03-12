using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knife_Controller : Weapon_Controller
{

    protected override void Start()
    {
        base.Start();
    }

    protected override void Attack()
    {
        base.Attack();
        GameObject spawnedKnife = Instantiate(weaponData.Prefab);
        spawnedKnife.transform.position = transform.position; // pos will be the same as this object which is parented to player
        spawnedKnife.GetComponent<Knife_Behaviour>().DirectionChecker(pm.lastMovedVector); // reference and set direction
    }
    
}
