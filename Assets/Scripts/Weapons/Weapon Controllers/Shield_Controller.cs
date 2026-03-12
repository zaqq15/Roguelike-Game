using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield_Controller : Weapon_Controller
{
    
   protected override void Start()
    {
        
    }

    protected override void Attack()
    {
        base.Attack();
        GameObject spawnedShield = Instantiate(weaponData.Prefab);
        spawnedShield.transform.position = transform.position; // follow player when spawned
        spawnedShield.transform.parent = transform;
    }

}
