using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//BASE SCRIPT FOR ALL WEAPONS


public class Weapon_Controller : MonoBehaviour
{

    [Header("Weapons Stats")]
    public Weapon_Scriptable_Object weaponData;
    
 
    float currentCooldown;
  

    protected Player_Movement pm;

    protected virtual void Start()
    {
        pm = FindObjectOfType<Player_Movement>();
        currentCooldown = weaponData.CooldownDuration;
    }


    protected virtual void Update()
    {
        currentCooldown -= Time.deltaTime;
        if(currentCooldown <= 0f)
        {
            Attack();
        }
    }

    protected virtual void Attack()
    {
        currentCooldown = weaponData.CooldownDuration;
    }
}
