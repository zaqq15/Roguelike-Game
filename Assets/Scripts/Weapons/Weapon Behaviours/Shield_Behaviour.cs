using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield_Behaviour : Melee_Weapon_Behaviour
{
    List<GameObject> markedEnemies;


    protected override void Start()
    {
        base.Start();
        markedEnemies = new List<GameObject>();
    }


    protected override void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy") && !markedEnemies.Contains(col.gameObject))
        {
            Enemy_Stats enemy = col.GetComponent<Enemy_Stats>();
            enemy.TakeDamage(GetCurrentDamage());

            markedEnemies.Add(col.gameObject); // mark enemy => can't be damaged again
        }
        else if (col.CompareTag("Prop"))
        {
            if (col.gameObject.TryGetComponent(out Breakable_Props breakable) && !markedEnemies.Contains(col.gameObject))
            {
                breakable.TakeDamage(GetCurrentDamage());

                markedEnemies.Add(col.gameObject);
            }
        }
    }


}
