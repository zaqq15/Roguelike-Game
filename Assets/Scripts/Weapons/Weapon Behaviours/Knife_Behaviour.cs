using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knife_Behaviour : Projectile_Weapon_Behaviour
{
    

    protected override void Start()
    {
        base.Start();
    }

    
    void Update()
    {
        transform.position += direction * currentSpeed * Time.deltaTime; // set movement of knife
    }
}
