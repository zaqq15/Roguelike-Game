using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// BASE SCRIPT FOR ALL MELEE WEAPONS 


public class Melee_Weapon_Behaviour : MonoBehaviour
{
    public Weapon_Scriptable_Object weaponData;

    public float destroyAfterSeconds;

    // current stats

    protected float currentDamage;
    protected float currentSpeed;
    protected float currentCooldownDuration;
    protected int currentPierce;

    void Awake()
    {
        currentDamage = weaponData.Damage;
        currentSpeed = weaponData.Speed;
        currentCooldownDuration = weaponData.CooldownDuration;
        currentPierce = weaponData.Pierce;
    }

    public float GetCurrentDamage()
    {
        return currentDamage *= FindObjectOfType<Player_Stats>().currentMight;
    }

    protected virtual void Start()
    {
        Destroy(gameObject, destroyAfterSeconds);
    }

    protected virtual void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            Enemy_Stats enemy = col.GetComponent<Enemy_Stats>();
            enemy.TakeDamage(GetCurrentDamage());
        }
        else if (col.CompareTag("Prop"))
        {
            if (col.gameObject.TryGetComponent(out Breakable_Props breakable))
            {
                breakable.TakeDamage(GetCurrentDamage());
            }
        }
    }
    
}
